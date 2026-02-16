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
using System.Windows.Media.Imaging;
using rkis12.db;
namespace rkis12.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        private Model1 model { get; set; }
        private Accounts captchAccount { get; set; }
        private List<int> pictures { get; set; }
        private bool captchIsOk { get; set; }
        public LoginPage()
        {
            InitializeComponent();
            model = new Model1();
            captchAccount = null;
            pictures = new List<int>() { 1, 2, 3, 4 };
            captchIsOk = false;
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем логин и пароль
            string login = LoginTextBox.Text;
            string password = PasswordBox.Password;
            // Ищем учетную запись
            Accounts account = IsValidCredentials(login, password);

            // Если пользователь не админ и не прошел каптчу
            if (account != null && account.RoleID != 1 && !captchIsOk)
            {
                MessageBox.Show("Для входа пожалуйста заполните каптчу!");
                captchAccount = account;
                LoadCaptch();
                ChangeVisibilityElements(Visibility.Visible); ;
                return;
            }
            if (account != null)
            {
                // Проверяем роль пользователя
                switch (account.RoleID)
                {
                    case 1:
                        // Администратор
                        MessageBox.Show("Вы успешно авторизовались");
                        this.NavigationService.Navigate(new AdminPage(model));
                        break;
                    case 2:
                        // Обычный пользователь
                        ZeroiseBadLoginTry(account);
                        MessageBox.Show("Вы успешно авторизовались");
                        this.NavigationService.Navigate(new UserPage());
                        break;
                    default:
                        // Неизвестная роль
                        MessageBox.Show("Роль не найдена");
                        break;
                }
            }
        }
        // Сброс счетчика неудачных попыток
        private void ZeroiseBadLoginTry(Accounts account)
        {
            account.BadLoginTry = 0;
            try
            {
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // Блокировка учетной записи
        private void BlockAccount(Accounts account)
        {
            account.StatusID = 2;
            try
            {
                model.SaveChanges();
            }
            catch (Exception ex)

            {
                MessageBox.Show(ex.Message);
            }
            MessageBox.Show("Вы заблокированы. Обратитесь к администратору");
        }
        // Учет неудачной попытки входа
        private void AddTryBadLogin(Accounts account)
        {
            account.BadLoginTry += 1;
            try
            {
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            // Блокируем при 3+ попытках
            if (account.BadLoginTry >= 3)
            {
                BlockAccount(account);
                return;
            }
            string text = "Вы не правильно ввели пароль или каптчу\n" +
            "Пожалуйста проверьте ещё раз\n";
            text += account.RoleID != 1 ? $"Оставшиеся попытки входа {3 - account.BadLoginTry}" : "";
            MessageBox.Show(text);
        }
        // Поиск учетной записи
        private Accounts SearchAccount(string login, string password)
        {
            // Ищем по логину и паролю
            Accounts account = model.Accounts.FirstOrDefault(x => x.Login == login && x.Password == password);
            if (account != null)
            {
                if (IsValidAccount(account))
                    return account;
            }
            if (account != null)
            {
                if (IsValidAccount(account))
                    return account;
            }
            else
            {
                // Ищем только по логину
                account = model.Accounts.FirstOrDefault(x => x.Login == login);
                IsValidLogin(account);
            }
            return null;
        }

        // Проверка корректности логина
        private void IsValidLogin(Accounts accounts)
        {
            if (accounts != null && accounts.RoleID != 1)
            {
                // Проверка на блокировку
                if (accounts.StatusID == 2)
                {
                    MessageBox.Show("Вы заблокированы. Обратитесь к администратору");
                    return;
                }
                // Фиксируем неудачную попытку
                AddTryBadLogin(accounts);
                return;
            }
            MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные");
        }
        // Проверка состояния учетной записи
        private bool IsValidAccount(Accounts accounts)
        {
            if (accounts.StatusID == 2)
            {
                MessageBox.Show("Вы заблокированы. Обратитесь к администратору");
                return false;
            }
            return true;
        }
        // Валидация полей ввода
        private Accounts IsValidCredentials(string login, string password)
        {
            if (String.IsNullOrWhiteSpace(login) || String.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните поля Логин и Пароль");
                return null;
            }
            Accounts account = SearchAccount(login, password);
            return account;
        }
        // Загрузка изображений в элементы Image
        private void LoadData(List<int> list)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path = System.IO.Path.Combine(baseDir, "Pictures", $"{list[0]}.png");
            Picture1.Source = new BitmapImage(new Uri(path));
            path = System.IO.Path.Combine(baseDir, "Pictures", $"{list[1]}.png");
            Picture2.Source = new BitmapImage(new Uri(path));
            path = System.IO.Path.Combine(baseDir, "Pictures", $"{list[2]}.png");
            Picture3.Source = new BitmapImage(new Uri(path));
            path = System.IO.Path.Combine(baseDir, "Pictures", $"{list[3]}.png");
            Picture4.Source = new BitmapImage(new Uri(path));
        }
        // Инициализация каптчи

        private void LoadCaptch()
        {
            Random random = new Random();
            int r = random.Next(1, 3);
            // Случайный сдвиг порядка картинок
            for (int i = 0; i < r; i++)
            {
                pictures.Insert(0, pictures.Last());
                pictures.RemoveAt(4);
            }
            LoadData(pictures);
        }
        // Переключение видимости каптчи
        private void ChangeVisibilityElements(Visibility visibility)
        {
            if (visibility == Visibility.Visible)
            {
                ButtonEnter.IsEnabled = false;
            }
            else if (visibility == Visibility.Collapsed)
            {
                ButtonEnter.IsEnabled = true;
            }
            GridCaptch.Visibility = visibility;
        }
        // Завершение каптчи
        private void CaptchComplete()
        {
            captchIsOk = true;
            MessageBox.Show("Каптча собрана!");
            ChangeVisibilityElements(Visibility.Collapsed);
        }
        // Сдвиг картинок влево
        private void Left_Click(object sender, RoutedEventArgs e)
        {
            pictures.Insert(4, pictures.First());
            pictures.RemoveAt(0);
            LoadData(pictures);
        }
        // Сдвиг картинок вправо
        private void Right_Click(object sender, RoutedEventArgs e)
        {
            pictures.Insert(0, pictures.Last());
            pictures.RemoveAt(4);
            LoadData(pictures);
        }
        // Проверка правильности каптчи
        private void OkCaptch_Click(object sender, RoutedEventArgs e)
        {
            if (pictures[0] == 1)
            {
                CaptchComplete();
            }

            else
            {
                if (IsValidAccount(captchAccount))
                    AddTryBadLogin(captchAccount);
            }
        }
        // Закрытие каптчи
        private void CloseCaptch_Click(object sender, RoutedEventArgs e)
        {
            ChangeVisibilityElements(Visibility.Collapsed);
        }
    }
}
