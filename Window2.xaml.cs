using System.Windows;

namespace ExamApp
{
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }

        private void BtnWriteLog_Click(object sender, RoutedEventArgs e)
        {
            // Мы снова вызываем Logger.Instance. 
            // Это будет ТОТ ЖЕ САМЫЙ объект в памяти, что и в первом окне.
            Logger.Instance.Log("Второе окно: я тоже умею писать в этот файл!");
            MessageBox.Show("Запись из второго окна добавлена!");
        }
    }
}