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

namespace LibraryProgram
{
    /// <summary>
    /// Логика взаимодействия для HomePage.xaml
    /// </summary>
    public partial class HomePage : Window
    {
        LibraryEntity libraryEntity =new LibraryEntity();
        private int selesctedBooks;
        public HomePage()
        {
            InitializeComponent();
            LoadBooks();
            LoadGenreBooks();
        }

        //Метод загрузки данных из таблицы Books
        private void LoadBooks()
        {
            try
            {
                var books = (from book in libraryEntity.Books
                             select new
                             {
                                 book.id,
                                 book.title,
                                 book.publicationYear,
                                 book.isbn
                             }).ToList();

                listBooks.ItemsSource = books;
                listBooks.SelectedValuePath = "id";


            }
            catch 
            {
                MessageBox.Show("Возникла ошибка в загрузке базы данных",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private void LoadGenreBooks()
        {
            try
            {

                using (var dbContext = new LibraryEntity())
                {

                    var genre = (from genres in dbContext.Genres
                                 select new
                                 {
                                     genres.id,
                                     genres.name
                                 }).ToList();


                    genreBooksList.ItemsSource = genre;
                    genreBooksList.SelectedValuePath = "id";                  
                }
            }
            catch
            {
                MessageBox.Show(
                    $"Произошла ошибка загрузки списка жанров",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        //Метод открытия окна для редактирования
        private void ListBooksMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            selesctedBooks=(int)listBooks.SelectedValue;

            ChangeListBooks changeListBooks = new ChangeListBooks(selesctedBooks);
            changeListBooks.ShowDialog();

            LoadBooks();

        }

        //Метод удаления
        private void DeleteButtonClick(object sender, RoutedEventArgs e)
        {
            if(listBooks.SelectedValue==null)
            {
                MessageBox.Show("Выберите книгу из списка",
                   "Ошибка",
                   MessageBoxButton.OK,
                   MessageBoxImage.Error);
            }

            int selesctedBoks=(int)listBooks.SelectedValue;

            var booksToDelete = libraryEntity.Books.FirstOrDefault(p => p.id == selesctedBoks);

            if(booksToDelete!=null)
            {
                libraryEntity.Books.Remove(booksToDelete);
                libraryEntity.SaveChanges();
                
                MessageBox.Show("Книга успешно удалена",
                     "Упешное выполнение",
                     MessageBoxButton.OK,
                     MessageBoxImage.Information);

                LoadBooks();
            }
            
        }

        //Метод открытия окна для добавления
        private void AddButtonClick(object sender, RoutedEventArgs e)
        {
            selesctedBooks = 0;
            ChangeListBooks changeListBooks =new ChangeListBooks(selesctedBooks);
            changeListBooks.ShowDialog();

            LoadBooks();
        }
    }
}
