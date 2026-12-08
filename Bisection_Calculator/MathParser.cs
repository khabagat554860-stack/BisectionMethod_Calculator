using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Bisection_Calculator
{
    public class MathParser
    {
        private readonly string _expression;
        private int _pos;
        private readonly double _xValue;

        private MathParser(string expression, double xValue)
        {
            _expression = Preprocess(expression);
            _pos = 0;
            _xValue = xValue;
        }

        public static double Evaluate(string expression, double x)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new ArgumentException("Equation cannot be empty.");

            var parser = new MathParser(expression, x);
            double result = parser.ParseExpression();

            if (parser._pos < parser._expression.Length)
                throw new FormatException($"Unexpected character '{parser._expression[parser._pos]}' at position {parser._pos + 1}.");

            if (double.IsNaN(result) || double.IsInfinity(result))
                throw new ArithmeticException($"Math error (undefined or infinity) at x = {x}.");

            return result;
        }

        private static string Preprocess(string expr)
        {
            string s = expr.Replace(" ", "").ToLowerInvariant();
            s = Regex.Replace(s, @"(\d)(x|\(|sin|cos|tan|sqrt|ln|log|exp|abs|pi|e\b)", "$1*$2");
            s = Regex.Replace(s, @"(\))(x|\d|\()", "$1*$2");
            s = Regex.Replace(s, @"(x)(\()", "$1*$2");
            return s;
        }

        private double ParseExpression()
        {
            double value = ParseTerm();
            while (_pos < _expression.Length)
            {
                char op = _expression[_pos];
                if (op == '+') { _pos++; value += ParseTerm(); }
                else if (op == '-') { _pos++; value -= ParseTerm(); }
                else break;
            }
            return value;
        }

        private double ParseTerm()
        {
            double value = ParseFactor();
            while (_pos < _expression.Length)
            {
                char op = _expression[_pos];
                if (op == '*') { _pos++; value *= ParseFactor(); }
                else if (op == '/')
                {
                    _pos++;
                    double divisor = ParseFactor();
                    if (Math.Abs(divisor) < 1e-15)
                        throw new DivideByZeroException("Division by zero encountered in formula.");
                    value /= divisor;
                }
                else break;
            }
            return value;
        }

        private double ParseFactor()
        {
            if (_pos < _expression.Length && _expression[_pos] == '+')
            {
                _pos++;
                return ParseFactor();
            }
            if (_pos < _expression.Length && _expression[_pos] == '-')
            {
                _pos++;
                return -ParseFactor();
            }

            double baseVal = ParsePrimary();
            if (_pos < _expression.Length && _expression[_pos] == '^')
            {
                _pos++;
                double exponent = ParseFactor();
                return Math.Pow(baseVal, exponent);
            }
            return baseVal;
        }

        private double ParsePrimary()
        {
            if (_pos >= _expression.Length)
                throw new FormatException("Unexpected end of formula.");

            char c = _expression[_pos];

            if (c == '(')
            {
                _pos++;
                double val = ParseExpression();
                if (_pos >= _expression.Length || _expression[_pos] != ')')
                    throw new FormatException("Missing closing parenthesis ')'.");
                _pos++;
                return val;
            }

            if (char.IsDigit(c) || c == '.')
            {
                int start = _pos;
                while (_pos < _expression.Length && (char.IsDigit(_expression[_pos]) || _expression[_pos] == '.'))
                    _pos++;

                string numStr = _expression.Substring(start, _pos - start);
                if (!double.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double num))
                    throw new FormatException($"Invalid number: '{numStr}'.");
                return num;
            }

            if (char.IsLetter(c))
            {
                int start = _pos;
                while (_pos < _expression.Length && char.IsLetter(_expression[_pos]))
                    _pos++;

                string identifier = _expression.Substring(start, _pos - start);

                if (identifier == "x") return _xValue;
                if (identifier == "pi") return Math.PI;
                if (identifier == "e") return Math.E;

                if (_pos < _expression.Length && _expression[_pos] == '(')
                {
                    _pos++;
                    double arg = ParseExpression();
                    if (_pos >= _expression.Length || _expression[_pos] != ')')
                        throw new FormatException($"Missing closing parenthesis for '{identifier}'.");
                    _pos++;

                    return identifier switch
                    {
                        "sin" => Math.Sin(arg),
                        "cos" => Math.Cos(arg),
                        "tan" => Math.Tan(arg),
                        "sqrt" => arg < 0 ? throw new ArithmeticException("Square root of a negative number.") : Math.Sqrt(arg),
                        "ln" => arg <= 0 ? throw new ArithmeticException("Natural log of non-positive number.") : Math.Log(arg),
                        "log" => arg <= 0 ? throw new ArithmeticException("Log10 of non-positive number.") : Math.Log10(arg),
                        "exp" => Math.Exp(arg),
                        "abs" => Math.Abs(arg),
                        _ => throw new FormatException($"Unknown function '{identifier}'.")
                    };
                }
                throw new FormatException($"Unknown variable or missing parentheses after '{identifier}'.");
            }

            throw new FormatException($"Invalid character '{c}'.");
        }
    }
}
