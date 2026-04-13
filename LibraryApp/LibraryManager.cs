using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TextUtilities;

namespace LibraryApp
{
    public class LibraryManager
    {
        private List<Book> _books;
        private readonly string _filePath;
        public LibraryManager(string username)
        {
            _filePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "LibraryApp",
                "books_shared.json"
            );
            _books = new List<Book>();
            LoadData();
        }

        public void AddBook(Book newBook)
        {
            if (string.IsNullOrWhiteSpace(newBook.Title))
                throw new ArgumentException("Заглавието не може да е празно!");
            if (string.IsNullOrWhiteSpace(newBook.Author))
                throw new ArgumentException("Авторът не може да е празен!");

            bool isDuplicate = _books.Any(b =>
                b.Title.Equals(newBook.Title, StringComparison.OrdinalIgnoreCase) &&
                b.Author.Equals(newBook.Author, StringComparison.OrdinalIgnoreCase));

            if (isDuplicate)
                throw new ArgumentException("Тази книга вече съществува в библиотеката!");

            _books.Add(newBook);
            SaveData();
        }

        public void DeleteBook(Book book)
        {
            if (book == null) return;
            _books.Remove(book);
            SaveData();
        }

        public void UpdateBook(Book book, string newTitle, string newAuthor)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                throw new ArgumentException("Заглавието не може да е празно!");
            if (string.IsNullOrWhiteSpace(newAuthor))
                throw new ArgumentException("Авторът не може да е празен!");

            book.Title = newTitle.Trim();
            book.Author = newAuthor.Trim();
            SaveData();
        }

        public List<Book> GetAllBooks() => _books.ToList();
        public int GetBookCount() => _books.Count;

        public List<Book> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAllBooks();
            var byTitle = _books.SmartSearch(b => b.Title, query).ToList();
            var byAuthor = _books.SmartSearch(b => b.Author, query).ToList();
            return byTitle.Union(byAuthor).ToList();
        }

        private void SaveData()
        {
            string dir = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(_books, options));
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    if (!string.IsNullOrWhiteSpace(json))
                        _books = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
                }
            }
            catch (Exception ex)
            {
                _books = new List<Book>();
                System.Windows.MessageBox.Show(
                    $"Грешка при зареждане:\n{ex.Message}", "Грешка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
            }
        }
    }
}