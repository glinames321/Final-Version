using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Module1_Catalog
{
    public partial class Form1 : Form
    {
        private CarStorage storage = ОбъединениеМодулей.SharedData.Storage;
        private List<Car> cars = new List<Car>();

        public Form1()
        {
            InitializeComponent();
            cmbStatus.SelectedIndex = 0;

            btnFind.Click += (o, ev) => RefreshList();
            btnReset.Click += (o, ev) =>
            {
                txtBrand.Text = "";
                txtPrice.Text = "";
                cmbStatus.SelectedIndex = 0;
                RefreshList();
            };
            btnAdd.Click += (o, ev) =>
            {
                using (var f = new AddCarForm(storage))
                    if (f.ShowDialog() == DialogResult.OK) RefreshList();
            };
            btnOpen.Click += (o, ev) => OpenCard();
            btnExit.Click += (o, ev) => Close();

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "ID", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Марка", DataPropertyName = "Brand", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Модель", DataPropertyName = "Model", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Год выпуска", DataPropertyName = "Year", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "VIN", DataPropertyName = "VIN", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цвет", DataPropertyName = "Color", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Комплектация", DataPropertyName = "Trim", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена", DataPropertyName = "Prise", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", DataPropertyName = "Status", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Объем двигателя", DataPropertyName = "EngineVolume", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Лошадиные силы", DataPropertyName = "Horsepower", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Коробка передач", DataPropertyName = "Transmission", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            dataGridView1.CellDoubleClick += (o, ev) => { if (ev.RowIndex >= 0) OpenCard(); };

            RefreshList();
        }

        private void RefreshList()
        {
            string brand = txtBrand.Text.Trim();
            decimal? maxPrice = null;
            if (!string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                if (!decimal.TryParse(txtPrice.Text, out decimal p))
                {
                    MessageBox.Show("Цена - число");
                    return;
                }
                maxPrice = p;
            }
            string st = cmbStatus.SelectedItem?.ToString();
            cars = storage.SearchCars(brand, maxPrice, st);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = cars;
        }

        private void OpenCard()
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выбери строку в таблице!");
                return;
            }
            var row = dataGridView1.SelectedRows[0];
            if (row.Cells[0].Value == null) return;
            int id = Convert.ToInt32(row.Cells[0].Value);
            Car car = cars.FirstOrDefault(c => c.ID == id);
            if (car == null) return;

            using (var card = new CarCardForm(storage, car))
                if (card.ShowDialog() == DialogResult.OK) RefreshList();
        }
    }
}
