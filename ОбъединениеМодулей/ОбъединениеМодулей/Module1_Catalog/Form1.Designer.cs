namespace Module1_Catalog
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblBrand, lblPrice, lblStatus;
        private System.Windows.Forms.TextBox txtBrand, txtPrice;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnFind, btnReset, btnAdd, btnOpen, btnExit;
        private System.Windows.Forms.DataGridView dataGridView1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 95;

            this.lblBrand.Text = "Марка/Модель:";
            this.lblBrand.Location = new System.Drawing.Point(10, 15);
            this.lblBrand.AutoSize = true;

            this.txtBrand.Location = new System.Drawing.Point(115, 12);
            this.txtBrand.Width = 150;

            this.lblPrice.Text = "Цена до:";
            this.lblPrice.Location = new System.Drawing.Point(280, 15);
            this.lblPrice.AutoSize = true;

            this.txtPrice.Location = new System.Drawing.Point(345, 12);
            this.txtPrice.Width = 100;

            this.lblStatus.Text = "Статус:";
            this.lblStatus.Location = new System.Drawing.Point(460, 15);
            this.lblStatus.AutoSize = true;

            this.cmbStatus.Location = new System.Drawing.Point(520, 12);
            this.cmbStatus.Width = 130;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "Все", "В наличии", "Забронировано", "Продано" });

            this.btnFind.Text = "Найти";
            this.btnFind.Location = new System.Drawing.Point(670, 10);
            this.btnFind.Size = new System.Drawing.Size(90, 28);

            this.btnReset.Text = "Сбросить";
            this.btnReset.Location = new System.Drawing.Point(770, 10);
            this.btnReset.Size = new System.Drawing.Size(90, 28);

            this.btnAdd.Text = "+ Добавить";
            this.btnAdd.Location = new System.Drawing.Point(10, 50);
            this.btnAdd.Size = new System.Drawing.Size(140, 32);

            this.btnOpen.Text = "Открыть карточку";
            this.btnOpen.Location = new System.Drawing.Point(160, 50);
            this.btnOpen.Size = new System.Drawing.Size(180, 32);

            this.btnExit.Text = "Выход";
            this.btnExit.Location = new System.Drawing.Point(350, 50);
            this.btnExit.Size = new System.Drawing.Size(100, 32);

            this.panelTop.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblBrand, this.txtBrand, this.lblPrice, this.txtPrice,
                this.lblStatus, this.cmbStatus, this.btnFind, this.btnReset,
                this.btnAdd, this.btnOpen, this.btnExit
            });

            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;

            this.ClientSize = new System.Drawing.Size(1130, 610);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panelTop);
            this.Text = "Каталог автомобилей";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }
    }
}