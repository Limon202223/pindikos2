using System;
using System.Windows;

namespace PindikOS2
{
    public partial class CalculatorWindow : Window
    {
        private double result = 0;
        private string currentInput = "";
        private string lastOperator = "";
        private bool operatorClicked = false;

        public CalculatorWindow()
        {
            InitializeComponent();
        }

        private void Number_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                string number = button.Content.ToString() ?? "";
                
                if (operatorClicked)
                {
                    currentInput = "";
                    operatorClicked = false;
                }

                currentInput += number;
                InputDisplay.Text = currentInput;
            }
        }

        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                string op = button.Tag.ToString() ?? "";

                if (!string.IsNullOrEmpty(currentInput))
                {
                    if (!string.IsNullOrEmpty(lastOperator))
                    {
                        Calculate();
                    }
                    else
                    {
                        result = double.Parse(currentInput);
                    }
                }

                lastOperator = op;
                operatorClicked = true;
            }
        }

        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            Calculate();
            lastOperator = "";
        }

        private void Calculate()
        {
            if (!string.IsNullOrEmpty(currentInput) && !string.IsNullOrEmpty(lastOperator))
            {
                double secondNumber = double.Parse(currentInput);

                switch (lastOperator)
                {
                    case "+":
                        result += secondNumber;
                        break;
                    case "-":
                        result -= secondNumber;
                        break;
                    case "*":
                        result *= secondNumber;
                        break;
                    case "/":
                        if (secondNumber != 0)
                            result /= secondNumber;
                        else
                            MessageBox.Show("Sıfıra bölünemez!", "Hesap Makinesi", MessageBoxButton.OK, MessageBoxImage.Warning);
                        break;
                }

                currentInput = result.ToString();
                InputDisplay.Text = currentInput;
                ResultDisplay.Text = result.ToString();
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            result = 0;
            currentInput = "";
            lastOperator = "";
            operatorClicked = false;
            InputDisplay.Text = "";
            ResultDisplay.Text = "0";
        }

        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (currentInput.Length > 0)
            {
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
                InputDisplay.Text = currentInput;
            }
        }

        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            if (!currentInput.Contains("."))
            {
                if (string.IsNullOrEmpty(currentInput))
                    currentInput = "0";
                currentInput += ".";
                InputDisplay.Text = currentInput;
            }
        }

        private void Sqrt_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(currentInput))
            {
                double num = double.Parse(currentInput);
                result = Math.Sqrt(num);
                currentInput = result.ToString();
                InputDisplay.Text = currentInput;
                ResultDisplay.Text = result.ToString();
            }
        }
    }
}