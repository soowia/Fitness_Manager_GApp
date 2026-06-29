using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using FitnessManagerApp.models;

namespace FitnessManagerApp
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }
        private void btnShowClients_Click_1(object sender, EventArgs e)
        {
            gridUsers.DataSource = null;
            gridUsers.DataSource = DataManager.Clients;
            if (gridUsers.Columns["Password"] != null) gridUsers.Columns["Password"].Visible = false;
            if (gridUsers.Columns["OrderHistory"] != null) gridUsers.Columns["OrderHistory"].Visible = false;
        }

        private void btnShowTrainers_Click_1(object sender, EventArgs e)
        {
            gridUsers.DataSource = null;
            gridUsers.DataSource = DataManager.Trainers;
            if (gridUsers.Columns["Password"] != null) gridUsers.Columns["Password"].Visible = false;
            if (gridUsers.Columns["BusySlots"] != null) gridUsers.Columns["BusySlots"].Visible = false;
            if (gridUsers.Columns["Specializations"] != null) gridUsers.Columns["Specializations"].Visible = false;
        }

        private void btnShowAdmins_Click_1(object sender, EventArgs e)
        {
             gridUsers.DataSource = null;
            gridUsers.DataSource = DataManager.Admins;
            if (gridUsers.Columns["Password"] != null) gridUsers.Columns["Password"].Visible = false;
        }

        private void tabControl1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 1)
            {
                var allOrders = DataManager.Orders.Select(o => new
                {
                    ID = o.Id,
                    Дата = o.Date + " " + o.Time,
                    Клиент = DataManager.Clients.FirstOrDefault(c => c.Id == o.ClientId)?.Name ?? "Неизвестно",
                    Тренер = DataManager.Trainers.FirstOrDefault(t => t.Id == o.TrainerId)?.Name ?? "Неизвестно",
                    Направление = o.Direction,
                    Цена = o.Cost,
                    Статус = o.Status
                }).ToList();

                gridOrders.DataSource = null;
                gridOrders.DataSource = allOrders;
            }
        }
    }
}