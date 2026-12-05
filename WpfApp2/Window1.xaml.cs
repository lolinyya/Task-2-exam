using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        private int? id = null;

        public Window1(User user)
        {
            InitializeComponent();
            LoadRoles();


            fullNameTextBox.Text = user.FullName;
            loginTextBox.Text = user.Login;
            passwordTextBox.Text = user.Password;
            roleComboBox.SelectedValue = user.RoleId;

            this.id = user.Id;
            Title = "Редактирование Пользователя";
            saveButton.Content = "Редактировать";


        }
        public Window1()
        {
            InitializeComponent();
            LoadRoles();

            Title = "Добавление Пользователя";
            saveButton.Content = "Добавить";

        }

        private void LoadRoles()
        {
            try
            {
                var db = new excelContext();
                var roles = db.Roles.OrderBy(x => x.Name).ToList();


                roleComboBox.ItemsSource = roles;
            }
            catch(Exception ex) {
                MessageBox.Show(ex.Message);
              }
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using var db = new excelContext(); 

            User? user;

            if (id == null)
            {
                user = new User();
                db.Users.Add(user);
            }
            else
            {
                user = db.Users.FirstOrDefault(x => x.Id == id.Value);

                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден!");
                    return;
                }
            }

            user.FullName = fullNameTextBox.Text;
            user.Login = loginTextBox.Text;
            user.Password = passwordTextBox.Text;

            if (roleComboBox.SelectedValue is int roleId)
            {
                user.RoleId = roleId;
            }
            else
            {
                MessageBox.Show("Некорректное значение роли.");
                return;
            }

            db.SaveChanges();

            MessageBox.Show(
                id == null
                    ? "Пользователь успешно добавлен!"
                    : "Пользователь успешно обновлён!");

            this.Close();
        }

    }
}
