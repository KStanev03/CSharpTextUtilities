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

namespace LibraryApp
{

    public partial class LoginWindow : Window
    {
        private readonly UserManager _userManager;

        public LoginWindow()
        {
            InitializeComponent();
            _userManager = new UserManager();
            txtUsername.Focus();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                BtnLogin_Click(sender, null);
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            User loggedIn = _userManager.Login(txtUsername.Text.Trim(), txtPassword.Password);

            if (loggedIn == null)
            {
                ShowMessage("Грешно потребителско име или парола.", System.Windows.Media.Brushes.Red);
                txtPassword.Clear();
                return;
            }

            new MainWindow(loggedIn).Show();
            this.Close();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string error = _userManager.Register(txtUsername.Text.Trim(), txtPassword.Password);

            if (error != null)
            {
                ShowMessage(error, System.Windows.Media.Brushes.Red);
                return;
            }

            ShowMessage($"Акаунтът '{txtUsername.Text.Trim()}' е създаден! Можеш да влезеш.",
                        System.Windows.Media.Brushes.Green);
            txtPassword.Clear();
        }

        private void ShowMessage(string msg, System.Windows.Media.Brush color)
        {
            txtMessage.Foreground = color;
            txtMessage.Text = msg;
        }
    }
}
