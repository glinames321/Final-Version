using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Module3_Practice
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ExpExcB_Click(object sender, EventArgs e)
        {
            DateTime startDate = dateTimePicker1.Value;
            DateTime endDate = dateTimePicker2.Value;

            // Считаем простую статистику из общих данных
            int totalCars = ОбъединениеМодулей.SharedData.Storage.SearchCars(null, null, "Все").Count;
            int soldCars = 0;
            decimal totalRevenue = 0;

            var cars = ОбъединениеМодулей.SharedData.Storage.SearchCars(null, null, "Все");
            foreach (var car in cars)
            {
                if (car.Status == "Продан")
                {
                    soldCars++;
                    decimal p = 0;
                    decimal.TryParse(car.Prise, out p);
                    totalRevenue += p;
                }
            }

            int clientsCount = ОбъединениеМодулей.SharedData.Clients.Count;
            int appointmentsCount = ОбъединениеМодулей.SharedData.Appointments.Count;

            decimal averageCheck = 0;
            if (soldCars > 0) averageCheck = totalRevenue / soldCars;

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстовый файл (*.txt)|*.txt";
            saveFileDialog.FileName = "Отчет_" + startDate.ToString("yyyyMMdd") + "_" + endDate.ToString("yyyyMMdd") + ".txt";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string text = "";
                    text += "Отчет по автосалону\r\n";
                    text += "Период: с " + startDate.ToString("dd.MM.yyyy") + " по " + endDate.ToString("dd.MM.yyyy") + "\r\n\r\n";
                    text += "Показатель: Значение\r\n";
                    text += "Всего автомобилей в базе: " + totalCars + "\r\n";
                    text += "Продано авто (шт): " + soldCars + "\r\n";
                    text += "Общая выручка: " + totalRevenue + " руб.\r\n";
                    text += "Средний чек: " + averageCheck + " руб.\r\n";
                    text += "Клиентов в базе: " + clientsCount + "\r\n";
                    text += "Записей/сделок: " + appointmentsCount + "\r\n\r\n";

                    text += "Список сделок/записей:\r\n";
                    foreach (var ap in ОбъединениеМодулей.SharedData.Appointments)
                    {
                        text += "- " + ap.Date + " | " + ap.ClientName + " | " + ap.CarName + " | " + ap.Status + " | " + ap.Note + "\r\n";
                    }

                    File.WriteAllText(saveFileDialog.FileName, text, Encoding.UTF8);

                    MessageBox.Show("Отчет успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении отчета: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
