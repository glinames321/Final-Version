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
    public partial class UsersAdminForm : Form
    {
        public UsersAdminForm()
        {
            InitializeComponent();
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "Мл. менеджер", "Менеджер", "Старший" });

            // Настраиваем таблицу
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("FIO", "ФИО");
            dataGridView1.Columns.Add("Login", "Логин");
            dataGridView1.Columns.Add("Role", "Роль");
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            LoadUsers();
        }

        private void LoadUsers()
        {
            dataGridView1.Rows.Clear();
            foreach (var u in ОбъединениеМодулей.SharedData.Users)
            {
                // u: [0]=fio, [1]=login, [2]=password, [3]=role
                dataGridView1.Rows.Add(u[0], u[1], u[3]);
            }
        }

        private void AddUsB_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все текстовые поля (ФИО, логин, пароль)!",
                                "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите роль пользователя!",
                                "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fio = textBox1.Text.Trim();
            string login = textBox2.Text.Trim();
            string password = textBox3.Text;
            string role = comboBox1.SelectedItem.ToString();

            try
            {
                // Простая проверка на повтор логина
                foreach (var u in ОбъединениеМодулей.SharedData.Users)
                {
                    if (u[1] == login)
                    {
                        MessageBox.Show("Такой логин уже есть!");
                        return;
                    }
                }

                // Сохраняем в общий список
                ОбъединениеМодулей.SharedData.Users.Add(new string[] { fio, login, password, role });

                // Также добавим в список клиентов (для связи модулей)
                ОбъединениеМодулей.SharedData.Clients.Add(fio);

                LoadUsers();

                MessageBox.Show("Новый ФИО пользователя " + fio + " (" + role + ") успешно создан!",
                                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании записи: " + ex.Message,
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
        }

        private void DelUsB_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя в таблице для блокировки!",
                                "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userLogin = dataGridView1.CurrentRow.Cells[1].Value?.ToString() ?? "Неизвестный пользователь";

            DialogResult result = MessageBox.Show("Вы уверены, что хотите заблокировать пользователя " + userLogin + "?",
                                                  "Подтверждение блокировки",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Помечаем роль как заблокированную (и в таблице, и в данных)
                    string currentRole = dataGridView1.CurrentRow.Cells[2].Value?.ToString() ?? "";
                    if (!currentRole.Contains("(Заблокирован)"))
                    {
                        string newRole = currentRole + " (Заблокирован)";
                        dataGridView1.CurrentRow.Cells[2].Value = newRole;

                        foreach (var u in ОбъединениеМодулей.SharedData.Users)
                        {
                            if (u[1] == userLogin)
                            {
                                u[3] = newRole;
                                break;
                            }
                        }
                    }

                    MessageBox.Show("Пользователь " + userLogin + " успешно заблокирован.",
                                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при блокировке пользователя: " + ex.Message,
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Пусто (раньше тут ошибочно добавлялись элементы)
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            TDForm tdForm = new TDForm();
            tdForm.ShowDialog();
            // После возврата обновим список (на всякий случай)
            LoadUsers();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }
    }
}
