using System;
using System.Windows.Forms;

namespace Module1_Catalog
{
    public partial class CarCardForm : Form
    {
        private readonly CarStorage storage;
        private readonly Car car;

        public CarCardForm(CarStorage st, Car c)
        {
            InitializeComponent();
            storage = st;
            car = c;

            Text = "Карточка #" + car.ID + ": " + car.Brand + " " + car.Model;
            lblTitle.Text = car.Brand + " " + car.Model + " (" + car.Year + ")";
            lblInfo.Text =
                "VIN: " + car.VIN + "\r\n" +
                "Цвет: " + car.Color + "\r\n" +
                "Цена: " + car.Prise + " ₽\r\n" +
                "Статус: " + car.Status + "\r\n" +
                "Двигатель: " + car.EngineVolume + " л / " + car.Horsepower + " л.с.\r\n" +
                "Коробка передач: " + car.Transmission + "\r\n" +
                "Комплектация: " + car.Trim;

            cmbStatus.SelectedItem = car.Status;

            btnUpdatePrice.Click += (o, ev) =>
            {
                try
                {
                    if (!decimal.TryParse(txtNewPrice.Text, out decimal np))
                        throw new Exception("Введите число!");
                    storage.UpdateCarPrice(car.ID, np);
                    MessageBox.Show("Цена обновлена!");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
            };

            btnApplyStatus.Click += (o, ev) =>
            {
                try
                {
                    storage.ChangeStatus(car.ID, cmbStatus.SelectedItem.ToString());
                    MessageBox.Show("Статус изменён!");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
            };
        }
    }
}