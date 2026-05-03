using System.Windows;

namespace ExamApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnWriteLog_Click(object sender, RoutedEventArgs e)
        {
            // ОБРАТИ ВНИМАНИЕ: Мы не создаем объект через new. 
            // Мы обращаемся к классу по имени и берем его Instance.
            Logger.Instance.Log("Главное окно: пользователь нажал кнопку записи.");
            MessageBox.Show("Запись добавлена!");
        }

        private void BtnOpenWindow2_Click(object sender, RoutedEventArgs e)
        {
            Logger.Instance.Log("Главное окно: открывается второе окно.");

            // Создаем и показываем второе окно
            Window2 win2 = new Window2();
            win2.Show();
        }
    }
}