using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Практическая_работа_7_ПМ
{
    public partial class MainWindow : Window
    {
        private Robot bot = new Robot();
        public MainWindow()
        {
            InitializeComponent();
            cmbType.SelectedIndex = 0;

            if (cmbType.SelectedItem != null)
            {
                bot.Type = cmbType.Text;
            }
            UpdateUI();
        }
        /// <summary>
        /// Обновляет цвета градиента, картинку и текстовое состояние.
        /// </summary>
        private void UpdateUI()
        {
            Color c1, c2;

            // Определяем цвета для градиента в зависимости от типа робота
            if (bot.Type == "Уборщик")
            {
                c1 = Color.FromRgb(170, 215, 230);
                c2 = Color.FromRgb(220, 240, 245); 
            }
            else if (bot.Type == "Охранник")
            {
                c1 = Color.FromRgb(230, 170, 170); 
                c2 = Color.FromRgb(245, 220, 220); 
            }
            else
            {
                c1 = Color.FromRgb(170, 230, 180); 
                c2 = Color.FromRgb(220, 245, 225); 
            }

            // Меняем цвета градиента по именам
            StartColor.Color = c1;
            EndColor.Color = c2;

            // Выбираем картинку по типу робота 
            string img = "helper.png";
            if (bot.Type == "Уборщик") img = "cleaner.png";
            else if (bot.Type == "Охранник") img = "guard.png";

            // Загружаем выбранную картинку из папки img
            RobotImage.Source = new BitmapImage(new Uri("/img/" + img, UriKind.Relative));

            txtState.Text = bot.GetState();
        }
        /// <summary>
        /// Обработчик смены робота в выпадающем списке.
        /// </summary>
        private void CmbSelect_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (cmbType.SelectedItem == null) return;
            bot.Type = (cmbType.SelectedItem as ComboBoxItem).Content.ToString();

            UpdateUI();
        }
        /// <summary>
        /// Кнопка "Зарядка". Добавляет 10% заряда.
        /// </summary>
        private void BtnCharge_Click(object sender, RoutedEventArgs e)
        {
            string result = bot.Charge(10);
            txtLog.AppendText(result + "\n"); // Пишем результат в журнал 
            txtLog.ScrollToEnd();             // Прокручиваем вниз
            UpdateUI();
        }
        /// <summary>
        /// Кнопка "Работа". Робот выполняет задачу.
        /// </summary>
        private void BtnWork_Click(object sender, RoutedEventArgs e)
        {
            string result = bot.Work();
            txtLog.AppendText(result + "\n");
            txtLog.ScrollToEnd();
            UpdateUI();
        }
        /// <summary>
        /// Кнопка "Ремонт". Восстанавливает статус.
        /// </summary>
        private void BtnFix_Click(object sender, RoutedEventArgs e)
        {
            string result = bot.Repair();
            txtLog.AppendText(result + "\n");
            txtLog.ScrollToEnd();
            UpdateUI();
        }
        /// <summary>
        /// Кнопка "Диагностика". Выводит отчет о состоянии.
        /// </summary>
        private void BtnTest_Click(object sender, RoutedEventArgs e)
        {
            string result = bot.Diagnose();
            txtLog.AppendText(result + "\n");
            txtLog.ScrollToEnd();
            UpdateUI();
        }
        /// <summary>
        /// Кнопка "Перезагрузка". Сбрасывает робота к заводским настройкам.
        /// </summary>
        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            string result = bot.Reset();
            txtLog.AppendText(result + "\n");
            txtLog.ScrollToEnd();

            cmbType.SelectedIndex = 0;
            UpdateUI();
        }
    }
}