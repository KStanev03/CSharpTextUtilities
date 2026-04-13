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
using System.Windows;

namespace LibraryApp
{
    public partial class EditBookWindow : Window
    {
        public string NewTitle { get; private set; }
        public string NewAuthor { get; private set; }

        public EditBookWindow(Book book)
        {
            InitializeComponent();

            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;

            txtTitle.Focus();
            txtTitle.SelectAll();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Заглавието не може да е празно!", "Грешка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Авторът не може да е празен!", "Грешка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewTitle = txtTitle.Text.Trim();
            NewAuthor = txtAuthor.Text.Trim();

            this.DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}