using System;
using System.Globalization;
using System.Windows;

namespace WpfExample
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Понимает и "1,5", и "1.5".
        // Возвращает false, если строка пустая или не является числом
        private bool TryParseDouble(string text, out double value)
        {
            value = 0;
            text = text.Trim().Replace(',', '.');

            if (text.Length == 0)
            {
                return false;
            }

            return double.TryParse(text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out value);
        }

        // Целое число для N и K. Проверяем ещё и положительность
        private bool TryParseInt(string text, out int value, string fieldName)
        {
            value = 0;
            text = text.Trim();

            if (text.Length == 0)
            {
                MessageBox.Show("Поле \"" + fieldName + "\" не заполнено.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(text, out value))
            {
                MessageBox.Show("Поле \"" + fieldName + "\" должно быть целым числом.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (value < 1)
            {
                MessageBox.Show("Поле \"" + fieldName + "\" должно быть не меньше 1.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        // Показывает сообщение об ошибке и подсвечивает поле
        private void ShowError(string fieldName)
        {
            MessageBox.Show("Поле \"" + fieldName + "\" не заполнено или содержит " +
                "недопустимое значение. Введите число (разделитель — запятая или точка).",
                "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // Дополнительная проверка конечности результата
        // (переполнение, деление на ноль и т.п.)
        private void ShowResult(double res)
        {
            if (double.IsNaN(res) || double.IsInfinity(res))
            {
                MessageBox.Show("Результат не определён или слишком велик. " +
                    "Проверьте введённые значения.",
                    "Ошибка вычисления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            this.Title = "Ответ: " + res.ToString("F");
        }

        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            if (Radio1.IsChecked.GetValueOrDefault())
            {
                double a, f;

                if (!TryParseDouble(R1TextA.Text, out a))
                {
                    ShowError("a");
                    return;
                }
                if (!TryParseDouble(R1ComboF.Text, out f))
                {
                    ShowError("f");
                    return;
                }

                ShowResult(Math.Sin(f * a));
            }

            if (Radio2.IsChecked.GetValueOrDefault())
            {
                double a, b, f;

                if (!TryParseDouble(R2TextA.Text, out a))
                {
                    ShowError("a");
                    return;
                }
                if (!TryParseDouble(R2TextB.Text, out b))
                {
                    ShowError("b");
                    return;
                }
                if (!TryParseDouble(R2ComboF.Text, out f))
                {
                    ShowError("f");
                    return;
                }

                ShowResult(Math.Cos(f * a) + Math.Sin(f * b));
            }

            if (Radio3.IsChecked.GetValueOrDefault())
            {
                double a, b, c, d;

                if (!TryParseDouble(R3TextA.Text, out a))
                {
                    ShowError("a");
                    return;
                }
                if (!TryParseDouble(R3TextB.Text, out b))
                {
                    ShowError("b");
                    return;
                }
                if (!TryParseDouble(R3ComboC.Text, out c))
                {
                    ShowError("c");
                    return;
                }
                if (!TryParseDouble(R3ComboD.Text, out d))
                {
                    ShowError("d");
                    return;
                }

                ShowResult(c * a * a + d * b * b);
            }

            if (Radio4.IsChecked.GetValueOrDefault())
            {
                double a, d, c;

                if (!TryParseDouble(R4TextA.Text, out a))
                {
                    ShowError("a");
                    return;
                }
                if (!TryParseDouble(R4TextD.Text, out d))
                {
                    ShowError("d");
                    return;
                }
                if (!TryParseDouble(R4ComboC.Text, out c))
                {
                    ShowError("c");
                    return;
                }

                // d — верхний предел суммы: должен быть целым неотрицательным числом
                if (d < 0 || d != Math.Floor(d))
                {
                    MessageBox.Show("Поле \"d\" должно быть целым неотрицательным числом.",
                        "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (d > 100)
                {
                    MessageBox.Show("Поле \"d\" слишком велико (не больше 100).",
                        "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Σ от i = 0 до d: (c + a)^i
                double res = 1;
                for (int i = 0; i < (int)d; i++)
                {
                    res = res * (c + a) + 1;
                }

                ShowResult(res);
            }

            if (Radio5.IsChecked.GetValueOrDefault())
            {
                double x, y;
                int N, K;

                if (!TryParseDouble(R5TextX.Text, out x))
                {
                    ShowError("x");
                    return;
                }
                if (!TryParseDouble(R5TextY.Text, out y))
                {
                    ShowError("y");
                    return;
                }
                if (!TryParseInt(R5TextN.Text, out N, "N"))
                {
                    return;
                }
                if (!TryParseInt(R5TextK.Text, out K, "K"))
                {
                    return;
                }

                double Z = 0;

                for (int i = 1; i <= N; i++)
                {
                    for (int j = 1; j <= K; j++)
                    {
                        Z += (Math.Abs(Math.Pow(x, i)) + Math.Cos(y) * Math.Pow(y, j)) / (i * j);
                    }
                }

                ShowResult(Z);
            }
        }
    }
}
