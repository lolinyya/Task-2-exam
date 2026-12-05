using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp2.Models;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadRoles();
            LoadUsers();
            authTextBlock.Text = AppState.CurrentUser!.FullName;

        }


        private void LoadUsers()
        {
            try
            {
                var db = new excelContext();
                var users = db.Users.Include(x => x.Role).ToList();

                userTable.ItemsSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void searchButton_Click(object sender, RoutedEventArgs e)
        {
            var db = new excelContext();

            var FullName = searchBox.Text;

            var users = string.IsNullOrWhiteSpace(FullName)
         ? db.Users.ToList()
         : db.Users
             .Where(x => x.FullName.Contains(FullName))
             .ToList();

            userTable.ItemsSource = users;

        }
        private void LoadRoles()
        {
            try
            {
                var db = new excelContext();
                var roles = db.Roles.OrderBy(x => x.Name).ToList();

                roleComboBox.ItemsSource = roles;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void userTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void roleComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int roleId = (int)roleComboBox.SelectedValue; // получаем значение из comboBox

            var db = new excelContext();
            var users = db.Users
                    .Include(x => x.Role)
                    .Where(x => x.RoleId == roleId) // фильтруем по RoleId
                    .ToList();

            userTable.ItemsSource = users;

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window1();
            window.ShowDialog();
            LoadUsers();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var selectedUser = userTable.SelectedItem as User;

            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользоватея!");
                return;
            }
            var db = new excelContext();

            var result = MessageBox.Show(
            "Вы действительно хотите удалить запись?",
            "Подтверждение удаления",
             MessageBoxButton.YesNo,
            MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                db.Users.Remove(selectedUser);
                db.SaveChanges();
                LoadUsers();
                MessageBox.Show("Удалено!");
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var selectedUser = userTable.SelectedItem as User;

            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            var window = new Window1(selectedUser);

            window.ShowDialog();

            LoadUsers();

        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            var window = new Roles();
            window.ShowDialog();
            LoadRoles();
        }
    }
}