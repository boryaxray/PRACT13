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
using WPF_praktikaa7.Classes;
using WPF_praktikaa7.Service;

namespace WPF_praktikaa7.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
        private UserService _service;
        public User _user = new();
        private User _originalUser; // Для хранения оригинала при редактировании
        bool isEdit = false;

        public EditPage(UserService service, User? editUser = null)
        {
            InitializeComponent();
            _service = service;

            if (editUser != null)
            {
                _user = editUser;
                _originalUser = _service.Users.FirstOrDefault(u => u.Id == editUser.Id);
                isEdit = true;

                //UserProfile инициализирован
                if (_user.UserProfile == null)
                {
                    _user.UserProfile = new UserProfile();
                }
            }
            else
            {
                // Для нового пользователя создаем UserProfile
                _user.UserProfile = new UserProfile();
            }

            DataContext = _user;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            try
            {
                //UserProfile существует
                if (_user.UserProfile == null)
                {
                    _user.UserProfile = new UserProfile();
                }

                if (isEdit && _originalUser != null)
                {
                    // Обновляем свойства
                    _originalUser.Login = _user.Login;
                    _originalUser.Name = _user.Name;
                    _originalUser.Email = _user.Email;
                    _originalUser.Password = _user.Password;
                    _originalUser.CreatedAt = _user.CreatedAt;
                    _originalUser.RoleId = _user.RoleId;

                    // Обновляем UserProfile
                    if (_originalUser.UserProfile == null)
                    {
                        _originalUser.UserProfile = new UserProfile();
                    }
                    _originalUser.UserProfile.AvatarUrl = _user.UserProfile.AvatarUrl;
                    _originalUser.UserProfile.Phone = _user.UserProfile.Phone;
                    _originalUser.UserProfile.Birthday = _user.UserProfile.Birthday;
                    _originalUser.UserProfile.Bio = _user.UserProfile.Bio;

                    _service.Commit();
                    MessageBox.Show("Данные успешно обновлены!");
                }
                else
                {
                    _service.Add(_user);
                    MessageBox.Show("Пользователь успешно добавлен!");
                }
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\nДетали: {ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}