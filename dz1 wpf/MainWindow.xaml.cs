using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace dz1_wpf
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SolveButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем значения коэффициентов из полей ввода
            if (!double.TryParse(ATextBox.Text, out double a) ||
                !double.TryParse(BTextBox.Text, out double b) ||
                !double.TryParse(CTextBox.Text, out double c))
            {
                ResultTextBlock.Text = "Ошибка: введите корректные числовые значения для всех коэффициентов.";
                return;
            }

            // Решаем квадратное уравнение
            string result = SolveQuadraticEquation(a, b, c);
            ResultTextBlock.Text = result;
        }

        private string SolveQuadraticEquation(double a, double b, double c)
        {
            // Если a = 0, уравнение становится линейным
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                        return "Уравнение имеет бесконечное количество решений.";
                    else
                        return "Уравнение не имеет решений.";
                }
                else
                {
                    double x = -c / b;
                    return $"Уравнение линейное. Решение: x = {x:F4}";
                }
            }

            // Вычисляем дискриминант
            double discriminant = b * b - 4 * a * c;

            if (discriminant > 0)
            {
                // Два различных корня
                double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                return $"Два корня: x₁ = {x1:F4}, x₂ = {x2:F4}";
            }
            else if (discriminant == 0)
            {
                // Один корень (кратный)
                double x = -b / (2 * a);
                return $"Один корень: x = {x:F4}";
            }
            else
            {
                // Комплексные корни
                double realPart = -b / (2 * a);
                double imaginaryPart = Math.Sqrt(-discriminant) / (2 * a);
                return $"Комплексные корни: x₁ = {realPart:F4} + {imaginaryPart:F4}i, x₂ = {realPart:F4} - {imaginaryPart:F4}i";
            }
        }
    }
}