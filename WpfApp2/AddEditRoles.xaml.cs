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
    /// Логика взаимодействия для AddEditRoles.xaml
    /// </summary>
    public partial class AddEditRoles : Window
    {
        private readonly int? _id = null;

        public AddEditRoles(Role role)
        {
            InitializeComponent();
            _id = role.Id;
            roleTextBox.Text = role.Name;
            Title = "Редактирование роли";
            saveButton.Content = "Редактировать";

        }
        public AddEditRoles()
        {
            InitializeComponent();
            Title = "Добавление роли";
            saveButton.Content = "Добавить";

        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using var db = new excelContext();

                if (string.IsNullOrWhiteSpace(roleTextBox.Text))
                {
                    MessageBox.Show("Введите название роли.");
                    return;
                }

                Role role;
                if (_id == null)
                {
                    role = new Role();
                    db.Roles.Add(role);
                }
                else
                {
                    role = db.Roles.FirstOrDefault(x => x.Id == _id.Value);
                    if (role == null)
                    {
                        MessageBox.Show("Роль не найдена!");
                        return;
                    }
                }

                role.Name = roleTextBox.Text.Trim();
                db.SaveChanges();

                MessageBox.Show(_id == null
                    ? "Роль успешно добавлена!"
                    : "Роль успешно обновлена!");

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
