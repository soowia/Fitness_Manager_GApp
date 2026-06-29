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
    public partial class ClientForm : Form
    {
        public ClientForm()
        {
            InitializeComponent();
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
          
            cmbDirections.DataSource = Enum.GetValues(typeof(FitnessManagerApp.models.TrainingDirection));

            
            string[] hours = { "09:00", "10:00", "11:00", "12:00", "14:00", "15:00", "16:00", "17:00" };
            cmbTime.Items.AddRange(hours);
            cmbTime.SelectedIndex = 0; 
        }

        private void cmbDirections_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            var selectedDir = (FitnessManagerApp.models.TrainingDirection)cmbDirections.SelectedItem;

            
            var suitableTrainers = DataManager.Trainers
                .Where(t => t.Specializations.Contains(selectedDir))
                .ToList();

            
            gridTrainers.DataSource = null; 
            gridTrainers.DataSource = suitableTrainers;

            
            if (gridTrainers.Columns["Password"] != null) gridTrainers.Columns["Password"].Visible = false;
            if (gridTrainers.Columns["Login"] != null) gridTrainers.Columns["Login"].Visible = false;
            if (gridTrainers.Columns["Id"] != null) gridTrainers.Columns["Id"].Visible = false;
            if (gridTrainers.Columns["BusySlots"] != null) gridTrainers.Columns["BusySlots"].Visible = false;
            if (gridTrainers.Columns["Specializations"] != null) gridTrainers.Columns["Specializations"].Visible = false;
        }

        private void btnbook_Click(object sender, EventArgs e)
        {
            if (gridTrainers.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите тренера из списка!");
                return;
            }

           
            var selectedTrainer = (FitnessManagerApp.models.Trainer)gridTrainers.CurrentRow.DataBoundItem;

            
            string date = dtpDate.Value.ToString("dd.MM.yyyy"); 
            string time = cmbTime.Text;

            
            if (selectedTrainer.IsSlotFree(date, time))
            {
                
                selectedTrainer.BookSlot(date, time);

                
                FitnessManagerApp.models.Order newOrder = new FitnessManagerApp.models.Order();
                newOrder.Id = DataManager.GenId();
                newOrder.ClientId = DataManager.CurrentUser.Id;
                newOrder.TrainerId = selectedTrainer.Id;
                newOrder.Date = date;
                newOrder.Time = time;
                newOrder.Direction = (FitnessManagerApp.models.TrainingDirection)cmbDirections.SelectedItem;
                newOrder.Cost = selectedTrainer.BaseCost;
                newOrder.Status = FitnessManagerApp.models.OrderStatus.Pending;

           
                DataManager.Orders.Add(newOrder);
                DataManager.SaveAll();

                
                FitnessManagerApp.models.Client currentClient = (FitnessManagerApp.models.Client)DataManager.CurrentUser;
                currentClient.OrderHistory.Add(newOrder.Id);

                MessageBox.Show($"Успешно! Вы записаны к {selectedTrainer.Name} на {date} в {time}.");
            }
            else
            {
                MessageBox.Show("Ошибка! У этого тренера данное время уже занято.");
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            if (tabControl1.SelectedIndex == 1)
            {
                
                var currentClient = (FitnessManagerApp.models.Client)DataManager.CurrentUser;

                
                var myOrders = DataManager.Orders
                    .Where(o => currentClient.OrderHistory.Contains(o.Id)) 
                    .Select(o => new
                    {
                        ID = o.Id,
                        Дата = o.Date + " " + o.Time,
                        Тренер = DataManager.Trainers.FirstOrDefault(t => t.Id == o.TrainerId)?.Name,
                        Направление = o.Direction,
                        Цена = o.Cost,
                        Статус = o.Status
                    })
                    .ToList();

                
                gridMyOrders.DataSource = null;
                gridMyOrders.DataSource = myOrders;
            }
        }

        private void btnRate_Click(object sender, EventArgs e)
        {
            if (gridMyOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите тренировку из списка!");
                return;
            }

            
            int orderId = (int)gridMyOrders.CurrentRow.Cells["ID"].Value;
            Order order = DataManager.Orders.FirstOrDefault(o => o.Id == orderId);

            
            if (order.Status != OrderStatus.Completed)
            {
                MessageBox.Show("Оценить можно только завершенную тренировку!\n(Тренер должен отметить её как проведенную).");
                return;
            }

           
            if (order.Status == OrderStatus.Closed)
            {
                MessageBox.Show("Вы уже оценили эту тренировку.");
                return;
            }

           
            int rating = (int)numRating.Value;

            
            Trainer trainer = DataManager.Trainers.FirstOrDefault(t => t.Id == order.TrainerId);
            if (trainer != null)
            {
                trainer.AddRating(rating); 
            }

            
            order.Rating = rating;
            order.Status = OrderStatus.Closed; 

            MessageBox.Show($"Спасибо! Вы поставили оценку {rating}.");

            DataManager.SaveAll(); 
            tabControl1_SelectedIndexChanged(sender, e);
        }
    }
}
