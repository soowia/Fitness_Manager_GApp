using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using FitnessManagerApp.models; 

namespace FitnessManagerApp
{
    public partial class TrainerForm : Form
    {
        public TrainerForm()
        {
            InitializeComponent();
            RefreshTable(); 
        }

       
        private void RefreshSchedule()
        {
            Trainer me = (Trainer)DataManager.CurrentUser;

            
            var mySchedule = DataManager.Orders
                .Where(o => o.TrainerId == me.Id && o.Status == OrderStatus.Confirmed)
                .Select(o => new
                {
                    ID = o.Id,
                    Клиент = DataManager.Clients.FirstOrDefault(c => c.Id == o.ClientId)?.Name,
                    Дата = o.Date + " " + o.Time,
                    Направление = o.Direction
                })
                .ToList();

            if (gridSchedule != null) 
                gridSchedule.DataSource = null;
                gridSchedule.DataSource = mySchedule;
            }
        private void RefreshTable()
        {
            
            Trainer me = (Trainer)DataManager.CurrentUser;

           
            var myRequests = DataManager.Orders
                .Where(o => o.TrainerId == me.Id && o.Status == OrderStatus.Pending)
                .Select(o => new
                {
                    ID = o.Id, 
                    Клиент = DataManager.Clients.FirstOrDefault(c => c.Id == o.ClientId)?.Name,
                    Дата = o.Date,
                    Время = o.Time,
                    Направление = o.Direction,
                    Цена = o.Cost
                })
                .ToList();
            RefreshSchedule();
            
            gridRequests.DataSource = null;
            gridRequests.DataSource = myRequests;
        }
       

        private void btnConfirm_Click_1(object sender, EventArgs e)
        {
            if (gridRequests.CurrentRow == null) return;

            
            int orderId = (int)gridRequests.CurrentRow.Cells["ID"].Value;

            
            Order order = DataManager.Orders.FirstOrDefault(o => o.Id == orderId);

            if (order != null)
            {
                order.Status = OrderStatus.Confirmed; 
                MessageBox.Show("Тренировка подтверждена!");
                RefreshTable();
                DataManager.SaveAll();
            }
        }

        private void btnReject_Click_1(object sender, EventArgs e)
        {
            if (gridRequests.CurrentRow == null) return;

            int orderId = (int)gridRequests.CurrentRow.Cells["ID"].Value;
            Order order = DataManager.Orders.FirstOrDefault(o => o.Id == orderId);
            Trainer me = (Trainer)DataManager.CurrentUser;

            if (order != null)
            {
                order.Status = OrderStatus.Cancelled; 
               
                me.CancelSlot(order.Date, order.Time);

                MessageBox.Show("Тренировка отклонена. Время снова свободно.");
                RefreshTable();
                DataManager.SaveAll();
            }
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            if (gridSchedule.CurrentRow == null) return;

            int orderId = (int)gridSchedule.CurrentRow.Cells["ID"].Value;
            Order order = DataManager.Orders.FirstOrDefault(o => o.Id == orderId);

            if (order != null)
            {
                order.Status = OrderStatus.Completed; 
                MessageBox.Show("Тренировка отмечена как проведенная! Теперь клиент может ее оценить.");

                DataManager.SaveAll(); 
                RefreshSchedule();    
            }
        }
    }
}