using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FitnessManagerApp
{
    public partial class start : Form
    {
        public start()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;

            if (DataManager.ValidateUser(login, password))
            {
                MessageBox.Show("Успешный вход! Добро пожаловать, " + DataManager.CurrentUser.Name);

                
                this.Hide();

                
                if (DataManager.CurrentUser is FitnessManagerApp.models.Client)
                {
                    
                    ClientForm clientWindow = new ClientForm();
                    clientWindow.ShowDialog();
                }
                
                else if (DataManager.CurrentUser is FitnessManagerApp.models.Trainer)
                {
                    TrainerForm trainerWindow = new TrainerForm();
                    trainerWindow.ShowDialog();
                }
                else
                {
                    AdminForm adminWindow = new AdminForm();
                    adminWindow.ShowDialog();
                }

                
                this.Show();
            }
            else
            {
                MessageBox.Show("Ошибка! Неверный логин или пароль.");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            
            RegisterForm form = new RegisterForm();
            form.ShowDialog(); 
        }
    }
}
