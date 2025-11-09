using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfAppTudaSuda
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void ComputeSumButton_Click(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text = string.Empty;
            SumProgressBar.Value = 0;

            for (int i = 0; i <= 100; i++)
            {
                SumProgressBar.Value = i;
                await Task.Delay(20);
            }

            int sum = 0;
            for (int i = 1; i <= 10000000; i++)
            {
                sum += i;
            }

            ResultTextBlock.Text = $"Сумма: {sum}";
        }

        private async void LoadDataButton_Click(object sender, RoutedEventArgs e)
        {
            DataTextBlock.Text = string.Empty;

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var result = await client.GetStringAsync("https://jsonplaceholder.typicode.com/posts/1");
                    DataTextBlock.Text = result;
                }
                catch (Exception ex)
                {
                    DataTextBlock.Text = $"Ошибка: {ex.Message}";
                }
            }
        }

        private async void BlockingButton_Click(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text = "Операция выполняется...";
            await Task.Delay(5000);
            ResultTextBlock.Text = "Операция завершена";
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text = string.Empty;
            DataTextBlock.Text = string.Empty;
            SumProgressBar.Value = 0;
        }
    }
}
}