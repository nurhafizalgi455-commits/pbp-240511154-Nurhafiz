using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace KalkulatorWPF;

public partial class MainWindow : Window
{
    private double _accumulator = 0;
    private string? _pendingOperator = null;
    private string? _lastOperator = null;
    private double _lastOperand = 0;
    private bool _isNewEntry = true;
    private bool _isError = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    private static string OperatorSymbol(string op) => op switch
    {
        "+" => "+",
        "-" => "−",
        "*" => "×",
        "/" => "÷",
        _ => op
    };

    private static string FormatNumber(double value)
    {
        if (Math.Abs(value) < 1e-12)
        {
            return "0";
        }
        return value.ToString("G12", CultureInfo.InvariantCulture);
    }

    private double CurrentValue()
    {
        if (double.TryParse(txtDisplay.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
        {
            return result;
        }
        return 0;
    }

    private void ShowError(string message)
    {
        txtDisplay.Text = message;
        txtExpression.Text = "";
        _pendingOperator = null;
        _lastOperator = null;
        _isNewEntry = true;
        _isError = true;
    }

    private void AddHistory(string expression, string result)
    {
        lstHistory.Items.Insert(0, $"{expression} = {result}");
        while (lstHistory.Items.Count > 20)
        {
            lstHistory.Items.RemoveAt(lstHistory.Items.Count - 1);
        }
    }

    private void ResetAll()
    {
        _accumulator = 0;
        _pendingOperator = null;
        _lastOperator = null;
        _lastOperand = 0;
        _isNewEntry = true;
        _isError = false;
        txtDisplay.Text = "0";
        txtExpression.Text = "";
    }

    private void InputDigit(string digit)
    {
        if (_isError)
        {
            ResetAll();
        }

        if (_isNewEntry || txtDisplay.Text == "0")
        {
            txtDisplay.Text = digit;
            _isNewEntry = false;
        }
        else if (txtDisplay.Text.Length < 16)
        {
            txtDisplay.Text += digit;
        }
    }

    private void InputDecimal()
    {
        if (_isError)
        {
            ResetAll();
        }

        if (_isNewEntry)
        {
            txtDisplay.Text = "0.";
            _isNewEntry = false;
        }
        else if (!txtDisplay.Text.Contains('.'))
        {
            txtDisplay.Text += ".";
        }
    }

    private bool TryCompute(double left, string op, double right, out double result, out string error)
    {
        result = 0;
        error = "";

        switch (op)
        {
            case "+":
                result = left + right;
                break;
            case "-":
                result = left - right;
                break;
            case "*":
                result = left * right;
                break;
            case "/":
                if (right == 0)
                {
                    error = "Tidak bisa dibagi 0";
                    return false;
                }
                result = left / right;
                break;
            default:
                error = "Operator tidak valid";
                return false;
        }

        if (double.IsNaN(result) || double.IsInfinity(result))
        {
            error = "Overflow";
            return false;
        }

        return true;
    }

    private void InputOperator(string op)
    {
        if (_isError)
        {
            return;
        }

        double current = CurrentValue();

        if (_pendingOperator != null && !_isNewEntry)
        {
            if (!TryCompute(_accumulator, _pendingOperator, current, out double result, out string error))
            {
                ShowError(error);
                return;
            }
            string expr = $"{FormatNumber(_accumulator)} {OperatorSymbol(_pendingOperator)} {FormatNumber(current)}";
            string formatted = FormatNumber(result);
            AddHistory(expr, formatted);
            _accumulator = result;
            txtDisplay.Text = formatted;
        }
        else
        {
            _accumulator = current;
        }

        _pendingOperator = op;
        txtExpression.Text = $"{FormatNumber(_accumulator)} {OperatorSymbol(op)}";
        _isNewEntry = true;
    }

    private void ComputeEquals()
    {
        if (_isError)
        {
            ResetAll();
            return;
        }

        double current = CurrentValue();

        if (_pendingOperator != null)
        {
            string op = _pendingOperator;
            double right = current;
            if (!TryCompute(_accumulator, op, right, out double result, out string error))
            {
                ShowError(error);
                return;
            }

            string expr = $"{FormatNumber(_accumulator)} {OperatorSymbol(op)} {FormatNumber(right)}";
            string formatted = FormatNumber(result);
            txtExpression.Text = $"{expr} =";
            txtDisplay.Text = formatted;
            AddHistory(expr, formatted);

            _lastOperator = op;
            _lastOperand = right;
            _accumulator = result;
            _pendingOperator = null;
            _isNewEntry = true;
        }
        else if (_lastOperator != null)
        {
            if (!TryCompute(current, _lastOperator, _lastOperand, out double result, out string error))
            {
                ShowError(error);
                return;
            }

            string expr = $"{FormatNumber(current)} {OperatorSymbol(_lastOperator)} {FormatNumber(_lastOperand)}";
            string formatted = FormatNumber(result);
            txtExpression.Text = $"{expr} =";
            txtDisplay.Text = formatted;
            AddHistory(expr, formatted);

            _accumulator = result;
            _isNewEntry = true;
        }
    }

    private void InputBackspace()
    {
        if (_isError)
        {
            ResetAll();
            return;
        }

        if (_isNewEntry)
        {
            return;
        }

        if (txtDisplay.Text.Length <= 1 || (txtDisplay.Text.Length == 2 && txtDisplay.Text.StartsWith('-')))
        {
            txtDisplay.Text = "0";
            _isNewEntry = true;
        }
        else
        {
            txtDisplay.Text = txtDisplay.Text[..^1];
        }
    }

    private void InputClearEntry()
    {
        if (_isError)
        {
            ResetAll();
            return;
        }

        txtDisplay.Text = "0";
        _isNewEntry = true;
    }

    private void InputPercent()
    {
        if (_isError)
        {
            return;
        }

        double current = CurrentValue();
        double result = (_pendingOperator == "+" || _pendingOperator == "-")
            ? _accumulator * current / 100.0
            : current / 100.0;

        txtDisplay.Text = FormatNumber(result);
        _isNewEntry = false;
    }

    private void BtnNumber_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Content is string digit)
        {
            InputDigit(digit);
        }
    }

    private void BtnDecimal_Click(object sender, RoutedEventArgs e) => InputDecimal();

    private void BtnOperator_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string op)
        {
            InputOperator(op);
        }
    }

    private void BtnEquals_Click(object sender, RoutedEventArgs e) => ComputeEquals();

    private void BtnClear_Click(object sender, RoutedEventArgs e) => ResetAll();

    private void BtnClearEntry_Click(object sender, RoutedEventArgs e) => InputClearEntry();

    private void BtnBackspace_Click(object sender, RoutedEventArgs e) => InputBackspace();

    private void BtnPercent_Click(object sender, RoutedEventArgs e) => InputPercent();

    private void BtnToggleSign_Click(object sender, RoutedEventArgs e)
    {
        if (_isError)
        {
            return;
        }

        double value = CurrentValue();
        if (value == 0)
        {
            return;
        }

        txtDisplay.Text = FormatNumber(-value);
    }

    private void BtnSquare_Click(object sender, RoutedEventArgs e)
    {
        if (_isError)
        {
            return;
        }

        double value = CurrentValue();
        double result = value * value;
        if (double.IsNaN(result) || double.IsInfinity(result))
        {
            ShowError("Overflow");
            return;
        }

        string formatted = FormatNumber(result);
        string expr = $"sqr({FormatNumber(value)})";
        txtExpression.Text = $"{expr} =";
        txtDisplay.Text = formatted;
        AddHistory(expr, formatted);
        _isNewEntry = true;
    }

    private void BtnSqrt_Click(object sender, RoutedEventArgs e)
    {
        if (_isError)
        {
            return;
        }

        double value = CurrentValue();
        if (value < 0)
        {
            ShowError("Input tidak valid");
            return;
        }

        double result = Math.Sqrt(value);
        string formatted = FormatNumber(result);
        string expr = $"√({FormatNumber(value)})";
        txtExpression.Text = $"{expr} =";
        txtDisplay.Text = formatted;
        AddHistory(expr, formatted);
        _isNewEntry = true;
    }

    private void BtnReciprocal_Click(object sender, RoutedEventArgs e)
    {
        if (_isError)
        {
            return;
        }

        double value = CurrentValue();
        if (value == 0)
        {
            ShowError("Tidak bisa dibagi 0");
            return;
        }

        double result = 1.0 / value;
        string formatted = FormatNumber(result);
        string expr = $"1/({FormatNumber(value)})";
        txtExpression.Text = $"{expr} =";
        txtDisplay.Text = formatted;
        AddHistory(expr, formatted);
        _isNewEntry = true;
    }

    private void BtnToggleHistory_Click(object sender, RoutedEventArgs e)
    {
        historyPanel.Visibility = historyPanel.Visibility == Visibility.Visible
            ? Visibility.Collapsed
            : Visibility.Visible;
    }

    private void BtnClearHistory_Click(object sender, RoutedEventArgs e)
    {
        lstHistory.Items.Clear();
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        bool shift = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;

        if (shift)
        {
            switch (e.Key)
            {
                case Key.D8:
                    InputOperator("*");
                    e.Handled = true;
                    return;
                case Key.OemPlus:
                    InputOperator("+");
                    e.Handled = true;
                    return;
                case Key.D5:
                    InputPercent();
                    e.Handled = true;
                    return;
            }
        }

        switch (e.Key)
        {
            case Key.D0:
            case Key.NumPad0:
                InputDigit("0");
                break;
            case Key.D1:
            case Key.NumPad1:
                InputDigit("1");
                break;
            case Key.D2:
            case Key.NumPad2:
                InputDigit("2");
                break;
            case Key.D3:
            case Key.NumPad3:
                InputDigit("3");
                break;
            case Key.D4:
            case Key.NumPad4:
                InputDigit("4");
                break;
            case Key.D5:
            case Key.NumPad5:
                InputDigit("5");
                break;
            case Key.D6:
            case Key.NumPad6:
                InputDigit("6");
                break;
            case Key.D7:
            case Key.NumPad7:
                InputDigit("7");
                break;
            case Key.D8:
            case Key.NumPad8:
                InputDigit("8");
                break;
            case Key.D9:
            case Key.NumPad9:
                InputDigit("9");
                break;
            case Key.Add:
                InputOperator("+");
                break;
            case Key.Subtract:
            case Key.OemMinus:
                InputOperator("-");
                break;
            case Key.Multiply:
                InputOperator("*");
                break;
            case Key.Divide:
            case Key.OemQuestion:
                InputOperator("/");
                break;
            case Key.Decimal:
            case Key.OemPeriod:
            case Key.OemComma:
                InputDecimal();
                break;
            case Key.Enter:
            case Key.OemPlus:
                ComputeEquals();
                break;
            case Key.Back:
                InputBackspace();
                break;
            case Key.Escape:
                ResetAll();
                break;
            case Key.Delete:
                InputClearEntry();
                break;
            default:
                return;
        }

        e.Handled = true;
    }
}
