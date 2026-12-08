using System;
using System.Collections.Generic;
using System.Text;

namespace Bisection_Calculator
{
    public class BisectionIteration
    {
        public int K { get; set; }
        public double X1 { get; set; }
        public double X2 { get; set; }
        public double Xm { get; set; }
        public double FX1 { get; set; }
        public double FX2 { get; set; }
        public double FXm { get; set; }
        public double? AbsError { get; set; }
    }

    public class BisectionResult
    {
        public List<BisectionIteration> Iterations { get; set; } = new();
        public double ApproximateRoot { get; set; }
        public double FRoot { get; set; }
        public int TotalIterations { get; set; }
        public double FinalAbsError { get; set; }
        public string StatusMessage { get; set; } = string.Empty;
        public string StepExplanation { get; set; } = string.Empty;
        public bool Success { get; set; }
    }

    public static class BisectionSolver
    {
        public static BisectionResult Solve(string equation, double x1, double x2, double tolerance, int maxIterations)
        {
            var result = new BisectionResult();

            if (x1 >= x2)
                throw new ArgumentException("Lower bound (x₁) must be less than upper bound (x₂).");
            if (tolerance <= 0)
                throw new ArgumentException("Absolute Error tolerance must be greater than zero.");
            if (maxIterations <= 0)
                throw new ArgumentException("Maximum iterations must be at least 1.");

            double fx1 = MathParser.Evaluate(equation, x1);
            double fx2 = MathParser.Evaluate(equation, x2);

            if (fx1 * fx2 >= 0)
                throw new ArgumentException($"Interval does not bracket a root! f(x₁) = {fx1:G6} and f(x₂) = {fx2:G6} have the same sign (f(x₁)·f(x₂) >= 0).");

            double prevXm = 0;

            for (int k = 1; k <= maxIterations; k++)
            {
                double xm = (x1 + x2) / 2.0;
                double fxm = MathParser.Evaluate(equation, xm);
                double? absError = (k == 1) ? null : Math.Abs(xm - prevXm);

                result.Iterations.Add(new BisectionIteration
                {
                    K = k,
                    X1 = x1,
                    X2 = x2,
                    Xm = xm,
                    FX1 = fx1,
                    FX2 = fx2,
                    FXm = fxm,
                    AbsError = absError
                });

                result.ApproximateRoot = xm;
                result.FRoot = fxm;
                result.TotalIterations = k;
                result.FinalAbsError = absError ?? (x2 - x1) / 2.0;

                // Stopping Condition: Absolute Error |xm_k - xm_{k-1}| <= tolerance
                if (absError.HasValue && absError.Value <= tolerance)
                {
                    result.Success = true;
                    result.StatusMessage = $"Converged at iteration {k}: absolute error is below the tolerance.";
                    return result;
                }

                if (Math.Abs(fxm) < 1e-15)
                {
                    result.Success = true;
                    result.StatusMessage = $"Exact root found at iteration {k} (f(xm) = 0).";
                    return result;
                }

                // Update subinterval
                if (fx1 * fxm < 0)
                {
                    x2 = xm;
                    fx2 = fxm;
                }
                else
                {
                    x1 = xm;
                    fx1 = fxm;
                }

                prevXm = xm;
            }

            result.Success = false;
            result.StatusMessage = $"Stopped after reaching maximum iterations ({maxIterations}).";
            return result;
        }
    }
}
