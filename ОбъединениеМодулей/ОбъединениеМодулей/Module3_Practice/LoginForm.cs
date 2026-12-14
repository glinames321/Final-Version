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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void LogB_Click(object sender, EventArgs e)
        {
            // 1. Получаем данные из текстовых полей
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            // 2. Проверяем, что поля не пустые
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool ok = false;

            // 3. Проверка логина (админ по умолчанию)
            if (username == "admin" && password == "1234")
            {
                ok = true;
            }

            // 4. Проверка по пользователям, которых добавили в модуле
            foreach (var u in ОбъединениеМодулей.SharedData.Users)
            {
                // u: [0]=fio, [1]=login, [2]=password, [3]=role
                if (u[1] == username && u[2] == password)
                {
                    if (u[3].Contains("Заблокирован"))
                    {
                        MessageBox.Show("Этот пользователь заблокирован!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    ok = true;
                    break;
                }
            }

            if (ok)
            {
                MessageBox.Show("Авторизация успешна!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Скрываем текущую форму логина
                this.Hide();

                // Открываем главную форму
                UsersAdminForm mainForm = new UsersAdminForm();
                mainForm.ShowDialog();

                // Закрываем приложение после закрытия главной формы
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
