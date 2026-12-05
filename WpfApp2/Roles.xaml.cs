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
using WpfApp2.Models;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для Roles.xaml
    /// </summary>
    public partial class Roles : Window
    {
        public Roles()
        {
            InitializeComponent();
            LoadRoles();
        }
        private void LoadRoles()
        {
            try
            {
                var db = new excelContext();
                var roles = db.Roles.OrderBy(x => x.Name).ToList();

                ladrol.ItemsSource = roles;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddEditRoles();
            window.ShowDialog();
            LoadRoles();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var selectedRoles = ladrol.SelectedItem as Role;

            if (selectedRoles == null)
            {
                MessageBox.Show("Выберите роль");
                return;
            }

            var window = new AddEditRoles(selectedRoles);

            window.ShowDialog();

            LoadRoles();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
           
            var selectedRoles = ladrol.SelectedItem as Role;

            if (selectedRoles == null)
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
                db.Roles.Remove(selectedRoles);
                db.SaveChanges();
                LoadRoles();
                MessageBox.Show("Удалено!");
            }
        }
    
    }
}
