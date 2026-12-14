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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.Load += Form4_Load;
            this.button1.Click += button1_Click;
            this.comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadCars();
        }

        private void LoadCars()
        {
            comboBox1.Items.Clear();
            var cars = ОбъединениеМодулей.SharedData.Storage.SearchCars(null, null, "Все");
            foreach (var car in cars)
            {
                comboBox1.Items.Add(car.ID + " - " + car.Brand + " " + car.Model);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;
            string text = comboBox1.SelectedItem.ToString();
            int id = 0;
            try
            {
                id = int.Parse(text.Split('-')[0].Trim());
            }
            catch
            {
                return;
            }

            var cars = ОбъединениеМодулей.SharedData.Storage.SearchCars(null, null, "Все");
            Module1_Catalog.Car car = null;
            foreach (var c in cars)
            {
                if (c.ID == id)
                {
                    car = c;
                    break;
                }
            }
            if (car == null) return;

            // Заполняем поля по подписям на форме
            SetCombo(comboBox2, car.Brand);          // Марка
            SetCombo(comboBox3, car.Model);          // Модель
            SetCombo(comboBox4, car.Year);           // Год выпуска
            SetCombo(comboBox5, car.VIN);            // VIN
            SetCombo(comboBox6, car.Trim);           // Комплектация
            SetCombo(comboBox7, car.Prise);          // Цена
            SetCombo(comboBox8, car.Status);         // Статус
            SetCombo(comboBox9, car.Color);          // Цвет
            SetCombo(comboBox10, car.EngineVolume);  // Объем двигателя
            SetCombo(comboBox11, car.Horsepower);    // Лошадиные силы
            SetCombo(comboBox12, car.Transmission);  // Коробка передач

            // В статусе показываем текущий статус (можно выбрать)
            comboBox8.Items.Clear();
            comboBox8.Items.Add("В наличии");
            comboBox8.Items.Add("Забронирован");
            comboBox8.Items.Add("Продан");
            comboBox8.Text = car.Status;

            // Клиент - показываем кто забронировал этот автомобиль
            comboBox13.Items.Clear();
            comboBox13.Text = "";
            foreach (var ap in ОбъединениеМодулей.SharedData.Appointments)
            {
                if (ap.CarName.StartsWith(id + " -") && ap.Status == "Активна")
                {
                    if (!comboBox13.Items.Contains(ap.ClientName))
                    {
                        comboBox13.Items.Add(ap.ClientName);
                    }
                }
            }
            if (comboBox13.Items.Count > 0)
            {
                comboBox13.SelectedIndex = 0;
            }
            else
            {
                comboBox13.Text = "Нет брони";
            }
        }

        private void SetCombo(ComboBox cb, string value)
        {
            cb.Items.Clear();
            if (value != null && value != "")
            {
                cb.Items.Add(value);
                cb.SelectedIndex = 0;
            }
            else
            {
                cb.Text = "";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите автомобиль!");
                return;
            }

            string text = comboBox1.SelectedItem.ToString();
            int id = int.Parse(text.Split('-')[0].Trim());

            try
            {
                // Обновляем цену если ввели
                string priceText = comboBox7.Text.Trim();
                decimal price = 0;
                if (decimal.TryParse(priceText, out price))
                {
                    ОбъединениеМодулей.SharedData.Storage.UpdateCarPrice(id, price);
                }

                // При оформлении продажи ставим статус "Продан"
                string status = "Продан";
                ОбъединениеМодулей.SharedData.Storage.ChangeStatus(id, status);
                comboBox8.Text = status;

                // Клиент
                string clientName = comboBox13.Text.Trim();
                if (clientName == "" || clientName == "Нет брони")
                {
                    clientName = "Покупатель";
                }

                // Отмечаем активную бронь этого клиента как проведенную
                foreach (var ap in ОбъединениеМодулей.SharedData.Appointments)
                {
                    if (ap.CarName.StartsWith(id + " -") && ap.ClientName == clientName && ap.Status == "Активна")
                    {
                        ap.Status = "Проведена";
                        ap.Note = ap.Note + " (оформлена продажа)";
                    }
                }

                // Запоминаем сделку в общий список
                ОбъединениеМодулей.Appointment ap2 = new ОбъединениеМодулей.Appointment();
                ap2.CarName = text;
                ap2.ClientName = clientName;
                ap2.Date = DateTime.Now.ToString("dd.MM.yyyy");
                ap2.Status = "Проведена";
                ap2.Note = "Продажа. Цена: " + comboBox7.Text;
                ОбъединениеМодулей.SharedData.Appointments.Add(ap2);

                MessageBox.Show("Продажа оформлена!\nКлиент: " + clientName + "\nСтатус: " + status);
                LoadCars();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
