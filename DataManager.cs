using FitnessManagerApp.models;
using System;
using System.Collections.Generic;
using System.IO;          
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace FitnessManagerApp
{
    public static class DataManager
    {
            public static List<Client> Clients = new List<Client>();
            public static List<Trainer> Trainers = new List<Trainer>();
            public static List<Admin> Admins = new List<Admin>();
            public static List<Order> Orders = new List<Order>();

            public static User CurrentUser { get; set; }
            private static int _nextId = 1;

            
            private static string clientFile = "clients.json";
            private static string trainerFile = "trainers.json";
            private static string orderFile = "orders.json";
            private static string idFile = "id.txt";

            public static int GenId()
            {
                _nextId++;
                SaveAll(); 
                return _nextId - 1;
            }

         
            static DataManager()
            {
                
                Admins.Add(new Admin { Id = 0, Name = "Админ", Login = "admin", Password = "1" });

                
                if (!LoadAll())
                {
                   
                    InitTestData();
                    SaveAll();
                }
            }

          
            private static void InitTestData()
            {
                Trainer t1 = new Trainer
                {
                    Id = GenId(),
                    Name = "Иван Петров",
                    Login = "t1",
                    Password = "1",
                    Rating = 4.8,
                    BaseCost = 1500
                };
                t1.Specializations.Add(TrainingDirection.WeightLoss);
                t1.Specializations.Add(TrainingDirection.Cardio);
                Trainers.Add(t1);

                Client c1 = new Client
                {
                    Id = GenId(),
                    Name = "Сергей Иванов",
                    Login = "c1",
                    Password = "1"
                };
                Clients.Add(c1);
            }

            public static void SaveAll()
            {
               
                var options = new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

                string jsonClients = JsonSerializer.Serialize(Clients, options);
                File.WriteAllText(clientFile, jsonClients);

                string jsonTrainers = JsonSerializer.Serialize(Trainers, options);
                File.WriteAllText(trainerFile, jsonTrainers);

                string jsonOrders = JsonSerializer.Serialize(Orders, options);
                File.WriteAllText(orderFile, jsonOrders);

               
                File.WriteAllText(idFile, _nextId.ToString());
            }

            public static bool LoadAll()
            {
               
                if (!File.Exists(clientFile) || !File.Exists(trainerFile) || !File.Exists(orderFile))
                    return false;

                try
                {
                    string jsonClients = File.ReadAllText(clientFile);
                    Clients = JsonSerializer.Deserialize<List<Client>>(jsonClients);

                    string jsonTrainers = File.ReadAllText(trainerFile);
                    Trainers = JsonSerializer.Deserialize<List<Trainer>>(jsonTrainers);

                    string jsonOrders = File.ReadAllText(orderFile);
                    Orders = JsonSerializer.Deserialize<List<Order>>(jsonOrders);

                    if (File.Exists(idFile))
                    {
                        _nextId = int.Parse(File.ReadAllText(idFile));
                    }

                    return true;
                }
                catch
                {
                   
                    return false;
                }
            }

            public static bool ValidateUser(string login, string password)
            {
                foreach (var c in Clients) { if (c.Login == login && c.Password == password) { CurrentUser = c; return true; } }
                foreach (var t in Trainers) { if (t.Login == login && t.Password == password) { CurrentUser = t; return true; } }
                foreach (var a in Admins) { if (a.Login == login && a.Password == password) { CurrentUser = a; return true; } }
                return false;
            }
        }
    }