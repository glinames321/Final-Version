using System;
using System.Windows.Forms;

namespace ОбъединениеМодулей
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void btnModule1_Click(object sender, EventArgs e)
        {
            // Открываем модуль "Каталог автомобилей"
            Module1_Catalog.Form1 form = new Module1_Catalog.Form1();
            form.ShowDialog();
        }

        private void btnModule2_Click(object sender, EventArgs e)
        {
            // Открываем модуль "Автосалон" (используем общее хранилище)
            Module2_Autosalon.Form1 form = new Module2_Autosalon.Form1();
            form.ShowDialog();
        }

        private void btnModule3_Click(object sender, EventArgs e)
        {
            // Открываем модуль "Практика (отчеты и учет)"
            Module3_Practice.LoginForm form = new Module3_Practice.LoginForm();
            form.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
