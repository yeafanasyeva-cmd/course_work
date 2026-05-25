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
using System.Windows.Shapes;
using курсач.Services;

namespace курсач.Views
{
    public partial class LoginWindow : Window
    {
        private DatabaseAdapter adapter;

        public LoginWindow()
        {
            InitializeComponent();
            adapter = new DatabaseAdapter();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            var user = adapter.AuthenticateUser(login, password);

            if (user != null)
            {
                var mainWindow = new MainWindow(adapter, user);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtLogin.Clear();
                txtPassword.Clear();
            }
        }
    }
}
