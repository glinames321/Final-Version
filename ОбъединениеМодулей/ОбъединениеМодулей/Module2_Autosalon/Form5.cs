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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            this.Load += Form5_Load;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // Подправим подпись на форме (в макете дублируется "Номер сделки")
            try { this.label7.Text = "Оплата"; } catch { }

            // Заполняем список автомобилей
            comboBox1.Items.Clear();
            var cars = ОбъединениеМодулей.SharedData.Storage.SearchCars(null, null, "Все");
            foreach (var car in cars)
            {
                comboBox1.Items.Add(car.ID + " - " + car.Brand + " " + car.Model);
            }

            // Статус сделки
            comboBox5.Items.Clear();
            comboBox5.Items.Add("Активна");
            comboBox5.Items.Add("Проведена");
            comboBox5.Items.Add("Отменена");

            // Менеджеры (просто список для выбора)
            comboBox3.Items.Clear();
            comboBox3.Items.Add("Менеджер");
            comboBox3.Items.Add("Старший менеджер");
            comboBox3.Items.Add("Администратор");

            // Способ оплаты (в макете это comboBox4 возле "Номер сделки" - используем как есть)
            comboBox4.Items.Clear();
            comboBox4.Items.Add("Наличные");
            comboBox4.Items.Add("Карта");
            comboBox4.Items.Add("Кредит");

            comboBox1.SelectedIndexChanged += ShowInfo;

            // Двойной клик по форме сохраняет запись в журнал (без добавления кнопок)
            this.DoubleClick += SaveDeal;
        }

        private void ShowInfo(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;

            string t = comboBox1.SelectedItem.ToString();
            int id = 0;
            try
            {
                id = int.Parse(t.Split('-')[0].Trim());
            }
            catch { return; }

            // Подставляем цену авто
            var cars = ОбъединениеМодулей.SharedData.Storage.SearchCars(null, null, "Все");
            foreach (var car in cars)
            {
                if (car.ID == id)
                {
                    textBox1.Text = car.Prise;
                    break;
                }
            }

            // Подставляем клиента из активной брони (если есть)
            string client = "";
            foreach (var ap in ОбъединениеМодулей.SharedData.Appointments)
            {
                if (ap.CarName.StartsWith(id + " -") && ap.Status == "Активна")
                {
                    client = ap.ClientName;
                    break;
                }
            }
            textBox3.Text = client; // поле "Клиент"
        }

        private void SaveDeal(object sender, EventArgs e)
        {
            // Простая логика без новых кнопок: двойной клик по форме сохраняет запись
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите автомобиль.\nПотом сделайте двойной клик по форме для сохранения.");
                return;
            }

            string client = textBox3.Text.Trim();
            if (client == "")
            {
                client = "Не указан";
            }

            string manager = comboBox3.Text.Trim();
            if (manager == "") manager = "Менеджер";

            string status = comboBox5.Text.Trim();
            if (status == "") status = "Активна";

            string payment = comboBox4.Text.Trim();
            string dealNumber = textBox2.Text.Trim();

            ОбъединениеМодулей.Appointment ap = new ОбъединениеМодулей.Appointment();
            ap.CarName = comboBox1.SelectedItem.ToString();
            ap.ClientName = client;
            ap.Date = dateTimePicker1.Value.ToString("dd.MM.yyyy");
            ap.Status = status;
            ap.Note = "Менеджер: " + manager + ", Номер сделки: " + dealNumber + ", Оплата: " + payment + ", Цена: " + textBox1.Text;
            ОбъединениеМодулей.SharedData.Appointments.Add(ap);

            MessageBox.Show("Запись в журнале сделок сохранена.\nКлиент: " + client + "\nМенеджер: " + manager);
        }
    }
}
