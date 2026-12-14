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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Берем данные из полей
            string fio = (textBox2.Text + " " + textBox1.Text + " " + textBox3.Text).Trim();
            string phone = textBox4.Text.Trim();

            if (textBox2.Text.Trim() == "" || textBox1.Text.Trim() == "")
            {
                MessageBox.Show("Заполните фамилию и имя!");
                return;
            }

            string client = fio;
            if (phone != "")
            {
                client = fio + " (" + phone + ")";
            }

            // Сохраняем клиента в общий список (чтобы видно было в других модулях)
            ОбъединениеМодулей.SharedData.Clients.Add(client);

            MessageBox.Show("Клиент добавлен: " + client);

            // Очищаем поля
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }
    }
}
