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
using System.Windows.Navigation;
using System.Windows.Shapes;
using rkis12.db;

namespace rkis12.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        private Model1 model { get; set; }
        public AdminPage(Model1 _model)
        {
            InitializeComponent();
            model = _model;
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу добавления/редактирования учетных записей.
            this.NavigationService.Navigate(new AddUpdateAccountsPage(model));
        }
        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка наличия выделенной строки в DataGrid.
            if (accountsDataGrid.SelectedItems.Count > 0)
            {

                Accounts selectedAcount = accountsDataGrid.SelectedItem as Accounts;
              
                if (selectedAcount != null)
                {
                    this.NavigationService.Navigate(new AddUpdateAccountsPage(model, selectedAcount));
                }
            }
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            // Возврат на предыдущую страницу.
            this.NavigationService.GoBack();
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Преобразование выделенной строки в объект типа Accounts.
            Accounts selectedAcount = accountsDataGrid.SelectedItem as Accounts;
            // Запрос подтверждения удаления у пользователя.
            var result = MessageBox.Show($"Вы точно хотите удалить элемент c ID {selectedAcount.ID}?",
            "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
            // Если пользователь подтвердил удаление.

            if (result == MessageBoxResult.Yes)
            {
                // Удаление учетной записи из контекста базы данных.
                model.Accounts.Remove(selectedAcount);
                try
                {
                    // Сохранение изменений в базу данных.
                    model.SaveChanges();
                    // Уведомление об успешном удалении.
                    MessageBox.Show($"Пользователь с ID - {selectedAcount.ID} удалён");
                }
                catch (Exception ex)
                {
                    // Вывод сообщения об ошибке, если удаление прошло неуспешно.
                    MessageBox.Show(ex.Message);
                }
                // Перезагрузка данных в DataGrid.
                LoadDataInCollectionViewSource();
            }
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Загрузка данных в CollectionViewSource.
            LoadDataInCollectionViewSource();
        }
        private void LoadDataInCollectionViewSource()
        {
            // Присвоение списка учетных записей источнику данных CollectionViewSource.
            (Resources["accountsViewSource"] as CollectionViewSource).Source = model.Accounts.ToList();
        }
    }

}
