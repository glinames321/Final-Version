using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module2_Autosalon
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            this.Load += Form6_Load;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            LoadCars();

            comboBox1.SelectedIndexChanged += ShowClientsForCar;

            // Двойной клик по форме - отменить бронь (без добавления кнопок)
            this.DoubleClick += DoCancel;
            this.label1.DoubleClick += DoCancel;
            this.label2.DoubleClick += DoCancel;

            textBox1.Text = "Выберите автомобиль";
        }

        private void LoadCars()
        {
            // Загружаем список автомобилей (в comboBox1 по макету "Автомобиль")
            comboBox1.Items.Clear();
            var cars = ОбъединениеМодулей.SharedData.Storage.SearchCars(null, null, "Все");
            foreach (var car in cars)
            {
                // Показываем только те авто, у которых есть активная бронь
                bool hasBooking = false;
                foreach (var ap in ОбъединениеМодулей.SharedData.Appointments)
                {
                    if (ap.CarName.StartsWith(car.ID + " -") && ap.Status == "Активна")
                    {
                        hasBooking = true;
                        break;
                    }
                }
                if (hasBooking)
                {
                    comboBox1.Items.Add(car.ID + " - " + car.Brand + " " + car.Model);
                }
            }

            // Если активных броней нет - покажем все авто, чтобы форма не была пустой
            if (comboBox1.Items.Count == 0)
            {
                foreach (var car in cars)
                {
                    comboBox1.Items.Add(car.ID + " - " + car.Brand + " " + car.Model);
                }
            }
        }

        private void ShowClientsForCar(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;

            string carText = comboBox1.SelectedItem.ToString();
            int id = 0;
            try
            {
                id = int.Parse(carText.Split('-')[0].Trim());
            }
            catch { return; }

            // Собираем клиентов, которые забронировали этот авто
            List<string> clients = new List<string>();
            foreach (var ap in ОбъединениеМодулей.SharedData.Appointments)
            {
                if (ap.CarName.StartsWith(id + " -") && ap.Status == "Активна")
                {
                    if (!clients.Contains(ap.ClientName))
                    {
                        clients.Add(ap.ClientName);
                    }
                }
            }

            // Показываем список прямо в текстовом поле (без добавления новых элементов на форму)
            if (clients.Count == 0)
            {
                textBox1.Text = "Нет активных броней";
            }
            else
            {
                // если несколько - показываем через запятую
                string all = "";
                foreach (string c in clients)
                {
                    if (all != "") all += ", ";
                    all += c;
                }
                textBox1.Text = all;
            }
        }

        private void DoCancel(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите автомобиль.");
                return;
            }

            string carText = comboBox1.SelectedItem.ToString();
            int id = 0;
            try
            {
                id = int.Parse(carText.Split('-')[0].Trim());
            }
            catch
            {
                MessageBox.Show("Не удалось определить автомобиль.");
                return;
            }

            // Берем имя клиента из текстового поля (можно оставить первого)
            string client = textBox1.Text.Trim();
            if (client == "" || client == "Нет активных броней")
            {
                MessageBox.Show("Для этого авто нет активной брони.");
                return;
            }

            // Если в поле несколько клиентов через запятую - берем первого
            if (client.Contains(","))
            {
                client = client.Split(',')[0].Trim();
            }

            // Ищем активную запись этого клиента на этот авто
            ОбъединениеМодулей.Appointment found = null;
            foreach (var ap in ОбъединениеМодулей.SharedData.Appointments)
            {
                if (ap.CarName.StartsWith(id + " -") && ap.ClientName == client && ap.Status == "Активна")
                {
                    found = ap;
                    break;
                }
            }

            if (found == null)
            {
                MessageBox.Show("Активная бронь для этого клиента не найдена.");
                return;
            }

            found.Status = "Отменена";
            found.Note = found.Note + " (отменено)";

            // Если активных броней на авто больше нет - вернуть авто в "В наличии"
            bool hasMore = false;
            foreach (var ap in ОбъединениеМодулей.SharedData.Appointments)
            {
                if (ap.CarName.StartsWith(id + " -") && ap.Status == "Активна")
                {
                    hasMore = true;
                    break;
                }
            }

            if (!hasMore)
            {
                try
                {
                    ОбъединениеМодулей.SharedData.Storage.ChangeStatus(id, "В наличии");
                }
                catch { }
            }

            MessageBox.Show("Бронь отменена.\nАвто: " + carText + "\nКлиент: " + client);
            LoadCars();
            textBox1.Text = "Выберите автомобиль";
        }
    }
}
