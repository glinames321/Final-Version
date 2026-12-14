using System;
using System.Windows.Forms;

namespace Module1_Catalog
{
    public partial class AddCarForm : Form
    {
        private readonly CarStorage storage;

        public AddCarForm(CarStorage st)
        {
            InitializeComponent();
            storage = st;
            cmbTrans.SelectedIndex = 0;
            cmbTrim.SelectedIndex = 0;
            btnSave.Click += OnSave;
        }

        private void OnSave(object sender, EventArgs e)
        {
            try
            {
                var car = new Car
                {
                    Brand = txtBrand.Text.Trim(),
                    Model = txtModel.Text.Trim(),
                    Year = txtYear.Text.Trim(),
                    VIN = txtVIN.Text.Trim(),
                    Color = txtColor.Text.Trim(),
                    Prise = txtPrice.Text.Trim(),
                    Status = "В наличии",
                    EngineVolume = txtEngine.Text.Trim(),
                    Horsepower = txtHp.Text.Trim(),
                    Transmission = cmbTrans.SelectedItem.ToString(),
                    Trim = cmbTrim.SelectedItem.ToString()
                };
                storage.AddCar(car);
                MessageBox.Show("Автомобиль успешно добавлен!");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}