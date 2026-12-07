using System.Windows;

namespace Практическая_работа_7_ПМ
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int n = int.Parse(tb1.Text);

            int a = n / 10;
            int b = n % 10;
            string res = "";

            if (a == 3 || b == 3) res += "3 ";
            if (a == 6 || b == 6) res += "6 ";
            if (a == 9 || b == 9) res += "9 ";

            if (res != "")
            {
                tb2.Text = "Да, в числе есть цифра: " + res;
            }
            else
            {
                tb2.Text = "Нет таких цифр";
            }
        }
    }
}