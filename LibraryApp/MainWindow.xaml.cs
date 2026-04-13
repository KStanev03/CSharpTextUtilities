using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        private LibraryManager _manager;
        private readonly User _currentUser;
        private ObservableCollection<Book> _displayedBooks;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;

            _manager = new LibraryManager(user.Username);
            txtWelcome.Text = $"👤 {user.Username}  [{user.Role}]";
            btnDelete.Visibility = user.Role == "admin"
            ? Visibility.Visible
            : Visibility.Collapsed;


            _displayedBooks = new ObservableCollection<Book>(_manager.GetAllBooks());
            lstBooks.ItemsSource = _displayedBooks;

            UpdateStatus();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newBook = new Book(txtTitle.Text.Trim(), txtAuthor.Text.Trim());
                _manager.AddBook(newBook);
                txtTitle.Clear();
                txtAuthor.Clear();
                txtTitle.Focus();
                ShowMessage("Книгата е добавена успешно!", Brushes.Green);
                RefreshDisplayedList();
            }
            catch (System.ArgumentException ex)
            {
                ShowMessage(ex.Message, Brushes.Red);
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
            => OpenEditDialog();

        private void LstBooks_MouseDoubleClick(object sender, MouseButtonEventArgs e)
            => OpenEditDialog();

        private void OpenEditDialog()
        {
            Book selected = lstBooks.SelectedItem as Book;

            if (selected == null)
            {
                ShowMessage("Моля изберете книга за редактиране.", Brushes.Orange);
                return;
            }

            var editWindow = new EditBookWindow(selected) { Owner = this };
            bool? result = editWindow.ShowDialog();

            if (result == true)
            {
                try
                {
                    _manager.UpdateBook(selected, editWindow.NewTitle, editWindow.NewAuthor);
                    ShowMessage("Книгата е актуализирана.", Brushes.Green);
                    RefreshDisplayedList();
                }
                catch (System.ArgumentException ex)
                {
                    ShowMessage(ex.Message, Brushes.Red);
                }
            }
        }


        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.Role != "admin")
            {
                ShowMessage("Само администратор може да изтрива книги.", Brushes.Red);
                return;
            }
            Book selected = lstBooks.SelectedItem as Book;

            if (selected == null)
            {
                ShowMessage("Моля изберете книга за изтриване.", Brushes.Orange);
                return;
            }

            var confirm = MessageBox.Show(
                $"Сигурни ли сте, че искате да изтриете \"{selected.Title}\"?",
                "Потвърждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm == MessageBoxResult.Yes)
            {
                _manager.DeleteBook(selected);
                ShowMessage("Книгата е изтрита.", Brushes.Gray);
                RefreshDisplayedList();
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
            => RefreshDisplayedList();

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }

        private void RefreshDisplayedList()
        {
            var results = _manager.Search(txtSearch.Text);
            _displayedBooks.Clear();
            foreach (var book in results)
                _displayedBooks.Add(book);
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            int total = _manager.GetBookCount();
            int showing = _displayedBooks.Count;
            txtStatus.Text = string.IsNullOrWhiteSpace(txtSearch.Text)
                ? $"Книги в библиотеката: {total}"
                : $"Намерени: {showing} от {total}";
        }

        private void ShowMessage(string message, Brush color)
        {
            txtMessage.Foreground = color;
            txtMessage.Text = message;
        }
    }
}