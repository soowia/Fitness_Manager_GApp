using FitnessManagerApp.models;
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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
     
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtRegLogin.Text) ||
                string.IsNullOrWhiteSpace(txtRegPassword.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            
            foreach (var client in DataManager.Clients)
            {
                if (client.Login == txtRegLogin.Text)
                {
                    MessageBox.Show("Этот логин уже занят!");
                    return;
                }
            }

            
            Client newClient = new Client();
            newClient.Id = DataManager.GenId();
            newClient.Name = txtName.Text;
            newClient.Login = txtRegLogin.Text;
            newClient.Password = txtRegPassword.Text;

           
            DataManager.Clients.Add(newClient);
            DataManager.SaveAll(); 

            MessageBox.Show("Регистрация успешна! Теперь вы можете войти.");

            
            this.Close();
        }
    }
}
