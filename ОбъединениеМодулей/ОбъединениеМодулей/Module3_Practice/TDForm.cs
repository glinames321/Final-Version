using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module3_Practice
{
    public partial class TDForm : Form
    {
        public TDForm()
        {
            InitializeComponent();
            this.Load += TDForm_Load;
        }

        private void TDForm_Load(object sender, EventArgs e)
        {
            // Настраиваем таблицу
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Car", "Автомобиль");
            dataGridView1.Columns.Add("Client", "Клиент");
            dataGridView1.Columns.Add("Date", "Дата");
            dataGridView1.Columns.Add("Status", "Статус");
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            LoadCombos();
            LoadTable();
        }

        private void LoadCombos()
        {
            comboBox1.Items.Clear();
            var cars = ОбъединениеМодулей.SharedData.Storage.SearchCars(null, null, "Все");
            foreach (var car in cars)
            {
                comboBox1.Items.Add(car.ID + " - " + car.Brand + " " + car.Model);
            }

            comboBox2.Items.Clear();
            foreach (string c in ОбъединениеМодулей.SharedData.Clients)
            {
                comboBox2.Items.Add(c);
            }
        }

        private void LoadTable()
        {
            dataGridView1.Rows.Clear();
            foreach (var ap in ОбъединениеМодулей.SharedData.Appointments)
            {
                dataGridView1.Rows.Add(ap.CarName, ap.ClientName, ap.Date, ap.Status);
            }
        }

        private void SchedB_Click(object sender, EventArgs e)
        {
            // 1. Проверяем, выбраны ли авто и клиент
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите автомобиль и клиента!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Собираем данные из элементов управления
            string selectedAuto = comboBox1.SelectedItem.ToString();
            string selectedClient = comboBox2.SelectedItem.ToString();
            DateTime appointmentDate = dateTimePicker1.Value;

            try
            {
                ОбъединениеМодулей.Appointment ap = new ОбъединениеМодулей.Appointment();
                ap.CarName = selectedAuto;
                ap.ClientName = selectedClient;
                ap.Date = appointmentDate.ToString("dd.MM.yyyy");
                ap.Status = "Активна";
                ap.Note = "Запись из модуля 3";
                ОбъединениеМодулей.SharedData.Appointments.Add(ap);

                // Также ставим авто как забронирован
                try
                {
                    int id = int.Parse(selectedAuto.Split('-')[0].Trim());
                    ОбъединениеМодулей.SharedData.Storage.ChangeStatus(id, "Забронирован");
                }
                catch { }

                MessageBox.Show("Запись " + selectedClient + " успешно назначена на " + appointmentDate.ToString("dd.MM.yyyy") + "!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadTable();
                LoadCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании записи: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Отменить запись" (ConsB)
        private void ConsB_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись в таблице для отмены!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Вы уверены, что хотите отменить эту запись?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    int index = dataGridView1.CurrentRow.Index;
                    if (index >= 0 && index < ОбъединениеМодулей.SharedData.Appointments.Count)
                    {
                        var ap = ОбъединениеМодулей.SharedData.Appointments[index];
                        ap.Status = "Отменена";

                        // Вернем авто в наличие
                        try
                        {
                            int id = int.Parse(ap.CarName.Split('-')[0].Trim());
                            ОбъединениеМодулей.SharedData.Storage.ChangeStatus(id, "В наличии");
                        }
                        catch { }
                    }

                    MessageBox.Show("Запись успешно отменена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTable();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при отмене записи: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Кнопка "Отметить как проведено" (CompB)
        private void CompB_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите активную запись в таблице!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int index = dataGridView1.CurrentRow.Index;
                if (index >= 0 && index < ОбъединениеМодулей.SharedData.Appointments.Count)
                {
                    var ap = ОбъединениеМодулей.SharedData.Appointments[index];
                    ap.Status = "Проведена";

                    // Помечаем авто как продан (простая логика)
                    try
                    {
                        int id = int.Parse(ap.CarName.Split('-')[0].Trim());
                        ОбъединениеМодулей.SharedData.Storage.ChangeStatus(id, "Продан");
                    }
                    catch { }
                }

                MessageBox.Show("Статус записи успешно изменен на <Проведено>!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении статуса: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
