using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для ChangeListBooks.xaml
    /// </summary>
    public partial class ChangeListBooks : Window
    {
        private readonly int selectedBooks;
        public ChangeListBooks(int idBooks)
        {
            InitializeComponent();

            selectedBooks = idBooks;

            if (selectedBooks == 0) // Если открыто добавление
            {
                LoadGenreBooks(); // Мы подгружаем данные в ComboBox для выбора
            }
            else // Если открыто редактирование
            {
                LoadGenreBooks();
                LoadBooksForEdit(selectedBooks);
            }
        }


        //Метод загрузки данных книги для редактирования
        private void LoadBooksForEdit(int selectedIdBooks)
        {
            try
            {
                using (var dbContext = new LibraryEntity())
                {                  
                    var books = dbContext.Books
                                           .FirstOrDefault(p => p.id == selectedIdBooks);
                    //Загрузка полученных данных в интерфейс
                    titleBooksBox.Text = books.title;
                    genreBooksBox.SelectedValue = books.genreId;
                    publicationYearBox.Text = Convert.ToString(books.publicationYear);
                    isbnBox.Text = books.isbn;                 

                }
            }
            catch
            {
               
                MessageBox.Show(
                    $"Произошла ошибка загрузки данных о книгах", 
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

                    
                    genreBooksBox.ItemsSource = genre;
                    genreBooksBox.SelectedValuePath = "id";
                    genreBooksBox.DisplayMemberPath = "name";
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


        //Метод закрытия окна
        private void CloseWindowClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        //Метод сохранения данных
        private void SaveChangedClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (titleBooksBox.Text!=""|| publicationYearBox.Text!=null|| isbnBox.Text!="")
                {
                    //Если запущено как окно добавления
                    if (selectedBooks == 0)
                    {
                        using (var dbContext = new LibraryEntity())
                        {
                            // Сбор данных из формы
                            Books books = new Books()
                            {
                                title= titleBooksBox.Text,
                                genreId= Convert.ToInt32(genreBooksBox.SelectedValue),
                                publicationYear = Convert.ToInt32(publicationYearBox.Text),
                                isbn= isbnBox.Text                             
                            };

                            dbContext.Books.Add(books); // добавляем запись в базу данных

                            dbContext.SaveChanges();                     
                        }
                        MessageBox.Show("Новая книга успешно добавлена.", 
                                  "Успех!",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                     
                    }
                    else 
                    {
                        using (var dbContext = new LibraryEntity())
                        {
                            // Поиск книги по выбранному id
                            var booksEdit = dbContext.Books
                                           .FirstOrDefault(p => p.id == selectedBooks);
                            //Вставка изменений
                            booksEdit.title = titleBooksBox.Text;
                            booksEdit.genreId = Convert.ToInt32(genreBooksBox.SelectedValue);
                            booksEdit.publicationYear = Convert.ToInt32(publicationYearBox.Text);
                            booksEdit.isbn = isbnBox.Text;

                            dbContext.SaveChanges(); // сохраняем изменения  

                        }

                        MessageBox.Show($"Данные о книге успешно обновлены!", 
                                "Успех!", 
                                MessageBoxButton.OK, 
                                MessageBoxImage.Information); 
                    }
                }
                else
                {
                    MessageBox.Show($"Ошибка обработки введенной информации. Проверьте ввод.", 
                                "Ошибка!", 
                                MessageBoxButton.OK, 
                                MessageBoxImage.Error); 
                }
            }
            catch
            {
                MessageBox.Show($"Ошибка сохранения информации.", 
                                 "Ошибка!",
                                 MessageBoxButton.OK, 
                                 MessageBoxImage.Error); 
            }
        }

    
        
    }
}
