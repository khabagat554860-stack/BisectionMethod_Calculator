namespace Bisection_Calculator
{
    public partial class Form1 : Form
    {
        private BisectionResult? _lastResult;

        public Form1()
        {
            InitializeComponent();

            // Connect button clicks
            btnCalculate.Click += btnCalculate_Click;
            btnSample.Click += btnSample_Click;
            btnClear.Click += btnClear_Click;

            // Dynamically re-format decimals when changed
            numDecimals.ValueChanged += (s, e) => RefreshDisplayPrecision();

            // Highlight final converged row
            dgvIterations.CellFormatting += DgvIterations_CellFormatting;

        }


        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                string eq = txtEquation.Text.Trim();
                if (string.IsNullOrWhiteSpace(eq))
                    throw new ArgumentException("Please enter an equation for f(x).");

                if (!double.TryParse(txtX1.Text.Trim(), out double x1))
                    throw new FormatException("Lower bound (x₁) must be a valid number.");

                if (!double.TryParse(txtX2.Text.Trim(), out double x2))
                    throw new FormatException("Upper bound (x₂) must be a valid number.");

                if (!double.TryParse(txtAbserror.Text.Trim(), out double tol))
                    throw new FormatException("Absolute Error tolerance must be a valid positive number.");

                int maxIter = (int)numMaxIter.Value;

                _lastResult = BisectionSolver.Solve(eq, x1, x2, tol, maxIter);

                RefreshDisplayPrecision();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Input / Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSample_Click(object sender, EventArgs e)
        {
            txtEquation.Text = "x^3 - x - 2";
            txtX1.Text = "1";
            txtX2.Text = "2";
            txtAbserror.Text = "0.0001";
            numMaxIter.Value = 100;
            numDecimals.Value = 6;

            btnCalculate_Click(sender, e);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEquation.Clear();
            txtX1.Clear();
            txtX2.Clear();
            txtAbserror.Clear();
            _lastResult = null;

            lblApproxRootVal.Text = "—";
            lblFRootVal.Text = "—";
            lblIterVal.Text = "—";
            lblAbsErrVal.Text = "—";

            lblStatusMessage.Text = "Enter parameters and click Calculate.";
            lblStatusMessage.ForeColor = Color.FromArgb(21, 128, 61);
            lblStepExplanation.Text = "";

            dgvIterations.Rows.Clear();
        }
        private void RefreshDisplayPrecision()
        {
            if (_lastResult == null) return;

            int dec = (int)numDecimals.Value;
            string fmt = $"F{dec}";

            // Top metric cards
            lblApproxRootVal.Text = _lastResult.ApproximateRoot.ToString(fmt);
            lblFRootVal.Text = _lastResult.FRoot.ToString(fmt);
            lblIterVal.Text = _lastResult.TotalIterations.ToString();
            lblAbsErrVal.Text = _lastResult.FinalAbsError.ToString(fmt);

            // Status banner
            lblStatusMessage.Text = _lastResult.StatusMessage;
            lblStatusMessage.ForeColor = _lastResult.Success
                ? Color.FromArgb(21, 128, 61)
                : Color.FromArgb(180, 83, 9);

            // Bottom step explanation
            var last = _lastResult.Iterations[^1];
            if (_lastResult.Success && last.AbsError.HasValue)
            {
                lblStepExplanation.Text =
                    $"Step {last.K}: xm = ({last.X1.ToString(fmt)} + {last.X2.ToString(fmt)}) / 2 = {last.Xm.ToString(fmt)}. " +
                    $"Absolute error = |xm({last.K}) - xm({last.K - 1})| = {last.AbsError.Value.ToString(fmt)}.\n" +
                    $"The absolute error is below the tolerance, so STOP. Root is approximately {last.Xm.ToString(fmt)}.";
            }
            else
            {
                lblStepExplanation.Text =
                    $"Step {last.K}: xm = {last.Xm.ToString(fmt)}, f(xm) = {last.FXm.ToString(fmt)}.";
            }

            // Fill your 8 columns: K | x₁ | x₂ | xm | f(x₁) | f(x₂) | f(xm) | Absolute Error
            dgvIterations.Rows.Clear();
            foreach (var iter in _lastResult.Iterations)
            {
                dgvIterations.Rows.Add(
                    iter.K,
                    iter.X1.ToString(fmt),
                    iter.X2.ToString(fmt),
                    iter.Xm.ToString(fmt),
                    iter.FX1.ToString(fmt),
                    iter.FX2.ToString(fmt),
                    iter.FXm.ToString(fmt),
                    iter.AbsError.HasValue ? iter.AbsError.Value.ToString(fmt) : "-"
                );
            }
        }

        private void DgvIterations_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_lastResult != null && e.RowIndex == dgvIterations.Rows.Count - 1)
            {
                e.CellStyle.BackColor = Color.FromArgb(219, 234, 254);
            }
        }
    }
}
