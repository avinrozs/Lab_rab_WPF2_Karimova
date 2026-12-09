using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Lab_rab_WPF2_Karimova 
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            GenerateTable(); 
        }

        // ЛОГИКА ДЛЯ ВАРИАНТА 0
        private void Calc_V0_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Формула 1
                if (Radio1.IsChecked == true)
                {
                    double a = Convert.ToDouble(R1TextA.Text.Replace('.', ','));
                    double f = Convert.ToDouble(((ComboBoxItem)R1ComboF.SelectedItem).Content);
                    this.Title = "Ответ (В0): " + Math.Sin(f * a).ToString("F4");
                }
                // Формула 2
                else if (Radio2.IsChecked == true)
                {
                    double a = Convert.ToDouble(R2TextA.Text.Replace('.', ','));
                    double b = Convert.ToDouble(R2TextB.Text.Replace('.', ','));
                    double f = Convert.ToDouble(((ComboBoxItem)R2ComboF.SelectedItem).Content);
                    this.Title = "Ответ (В0): " + (Math.Cos(f * a) + Math.Sin(f * b)).ToString("F4");
                }
                // Формула 3
                else if (Radio3.IsChecked == true)
                {
                    double a = Convert.ToDouble(R3TextA.Text.Replace('.', ','));
                    double b = Convert.ToDouble(R3TextB.Text.Replace('.', ','));
                    double c = Convert.ToDouble(((ComboBoxItem)R3ComboC.SelectedItem).Content);
                    double d = Convert.ToDouble(((ComboBoxItem)R3ComboD.SelectedItem).Content);
                    this.Title = "Ответ (В0): " + (c * (a * a) + d * (b * b)).ToString("F4");
                }
                // Формула 4 (Сумма)
                else if (Radio4.IsChecked == true)
                {
                    double a = Convert.ToDouble(R4TextA.Text.Replace('.', ','));
                    double c = Convert.ToDouble(((ComboBoxItem)R4ComboC.SelectedItem).Content);
                    int d = Convert.ToInt32(R4TextD.Text);
                    double result = 0;
                    for (int i = 0; i <= d; i++)
                    {
                        result += Math.Pow(c + a, i);
                    }
                    this.Title = "Ответ (В0): " + result.ToString("F4");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка в Варианте 0: " + ex.Message);
            }
        }

        // ЛОГИКА ДЛЯ ВАРИАНТА 2 (Двойная сумма)
        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            GenerateTable();
        }

        private void GenerateTable()
        {
            if (int.TryParse(TxtN.Text, out int n) && int.TryParse(TxtK.Text, out int k))
            {
                if (n <= 0 || k <= 0) return;

                DataTable dt = new DataTable();
                for (int j = 1; j <= k; j++)
                {
                    dt.Columns.Add($"t_{j}", typeof(double));
                }
                for (int i = 1; i <= n; i++)
                {
                    dt.Rows.Add(dt.NewRow());
                }
                DgMatrix.ItemsSource = dt.DefaultView;
            }
        }

        private void Calc_V2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int n = int.Parse(TxtN.Text);
                int k = int.Parse(TxtK.Text);

                double[] x = TxtX.Text.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
                double[] y = TxtY.Text.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
                double[] f = TxtF.Text.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();

                if (x.Length < k || y.Length < k || f.Length < k)
                {
                    MessageBox.Show($"Ошибка! Длина массивов должна быть не меньше K (={k}).", "Ошибка");
                    return;
                }

                if (DgMatrix.ItemsSource is not DataView dv) return;

                double[,] t = new double[n, k];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < k; j++)
                    {
                        if (dv[i][j] == DBNull.Value)
                            t[i, j] = 0;
                        else
                            t[i, j] = Convert.ToDouble(dv[i][j]);
                    }
                }

                double Z = 0;
                for (int i = 1; i <= n; i++)
                {
                    for (int j = 1; j <= k; j++)
                    {
                        double tij = t[i - 1, j - 1];
                        double xj = x[j - 1];
                        double yj = y[j - 1];
                        double fj = f[j - 1];
                        Z += (tij * xj + fj * yj) / (i * j);
                    }
                }
                TxtResult.Text = $"Ответ (В2): Z = {Z:F4}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете В2. Проверьте числа.\n\nДетали: {ex.Message}", "Ошибка");
            }
        }
    }
}