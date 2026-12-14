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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.Load += Form2_Load;
            this.button1.Click += button1_Click;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            // Заполняем список автомобилей из общего хранилища
            comboBox1.Items.Clear();
            var cars = ОбъединениеМодулей.SharedData.Storage.SearchCars(null, null, "Все");
            foreach (var car in cars)
            {
                comboBox1.Items.Add(car.ID + " - " + car.Brand + " " + car.Model + " (" + car.Status + ")");
            }

            // Заполняем список клиентов
            comboBox2.Items.Clear();
            foreach (string c in ОбъединениеМодулей.SharedData.Clients)
            {
                comboBox2.Items.Add(c);
            }

            // Если клиентов еще нет - добавим подсказку
            if (comboBox2.Items.Count == 0)
            {
                comboBox2.Items.Add("Клиент не добавлен (сначала добавьте в модуле 2)");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите автомобиль!");
                return;
            }
            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }

            string carText = comboBox1.SelectedItem.ToString();
            string clientText = comboBox2.SelectedItem.ToString();
            string date = dateTimePicker1.Value.ToString("dd.MM.yyyy");
            string timeFrom = dateTimePicker3.Value.ToString("HH:mm");
            string timeTo = dateTimePicker2.Value.ToString("HH:mm");
            string price = textBox1.Text.Trim();

            // Проверяем что клиент реальный
            if (clientText.StartsWith("Клиент не добавлен"))
            {
                MessageBox.Show("Сначала добавьте клиента через кнопку 'Добавление клиента'.");
                return;
            }

            // Сохраняем запись в общий список
            ОбъединениеМодулей.Appointment ap = new ОбъединениеМодулей.Appointment();
            ap.CarName = carText;
            ap.ClientName = clientText;
            ap.Date = date + " " + timeFrom + "-" + timeTo;
            ap.Status = "Активна";
            ap.Note = "Предоплата: " + price;
            ОбъединениеМодулей.SharedData.Appointments.Add(ap);

            // Меняем статус автомобиля на "Забронирован"
            try
            {
                int id = int.Parse(carText.Split('-')[0].Trim());
                ОбъединениеМодулей.SharedData.Storage.ChangeStatus(id, "Забронирован");
            }
            catch
            {
                // если не получилось - ничего страшного
            }

            MessageBox.Show("Автомобиль забронирован!\nКлиент: " + clientText + "\nДата: " + date);
            this.Close();
        }
    }
}
