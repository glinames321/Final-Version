namespace Module1_Catalog
{
    partial class AddCarForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBrand, lblModel, lblYear, lblVIN, lblColor, lblPrice, lblEngine, lblHp, lblTrans, lblTrim;
        private System.Windows.Forms.TextBox txtBrand, txtModel, txtYear, txtVIN, txtColor, txtPrice, txtEngine, txtHp;
        private System.Windows.Forms.ComboBox cmbTrans, cmbTrim;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBrand = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.lblVIN = new System.Windows.Forms.Label();
            this.txtVIN = new System.Windows.Forms.TextBox();
            this.lblColor = new System.Windows.Forms.Label();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblEngine = new System.Windows.Forms.Label();
            this.txtEngine = new System.Windows.Forms.TextBox();
            this.lblHp = new System.Windows.Forms.Label();
            this.txtHp = new System.Windows.Forms.TextBox();
            this.lblTrans = new System.Windows.Forms.Label();
            this.cmbTrans = new System.Windows.Forms.ComboBox();
            this.lblTrim = new System.Windows.Forms.Label();
            this.cmbTrim = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();

            int y = 20;
            lblBrand.Text = "Марка:"; lblBrand.Left = 20; lblBrand.Top = y; lblBrand.Width = 140;
            txtBrand.Left = 170; txtBrand.Top = y; txtBrand.Width = 240; y += 35;
            lblModel.Text = "Модель:"; lblModel.Left = 20; lblModel.Top = y; lblModel.Width = 140;
            txtModel.Left = 170; txtModel.Top = y; txtModel.Width = 240; y += 35;
            lblYear.Text = "Год выпуска:"; lblYear.Left = 20; lblYear.Top = y; lblYear.Width = 140;
            txtYear.Text = "2023"; txtYear.Left = 170; txtYear.Top = y; txtYear.Width = 240; y += 35;
            lblVIN.Text = "VIN:"; lblVIN.Left = 20; lblVIN.Top = y; lblVIN.Width = 140;
            txtVIN.Left = 170; txtVIN.Top = y; txtVIN.Width = 240; y += 35;
            lblColor.Text = "Цвет:"; lblColor.Left = 20; lblColor.Top = y; lblColor.Width = 140;
            txtColor.Left = 170; txtColor.Top = y; txtColor.Width = 240; y += 35;
            lblPrice.Text = "Цена:"; lblPrice.Left = 20; lblPrice.Top = y; lblPrice.Width = 140;
            txtPrice.Left = 170; txtPrice.Top = y; txtPrice.Width = 240; y += 35;
            lblEngine.Text = "Объем двигателя:"; lblEngine.Left = 20; lblEngine.Top = y; lblEngine.Width = 140;
            txtEngine.Text = "1.6"; txtEngine.Left = 170; txtEngine.Top = y; txtEngine.Width = 240; y += 35;
            lblHp.Text = "Лошадиные силы:"; lblHp.Left = 20; lblHp.Top = y; lblHp.Width = 140;
            txtHp.Text = "120"; txtHp.Left = 170; txtHp.Top = y; txtHp.Width = 240; y += 35;
            lblTrans.Text = "Коробка передач:"; lblTrans.Left = 20; lblTrans.Top = y; lblTrans.Width = 140;
            cmbTrans.Left = 170; cmbTrans.Top = y; cmbTrans.Width = 240;
            cmbTrans.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTrans.Items.AddRange(new object[] { "Автомат", "Механика", "Робот", "Вариатор" });
            y += 35;
            lblTrim.Text = "Комплектация:"; lblTrim.Left = 20; lblTrim.Top = y; lblTrim.Width = 140;
            cmbTrim.Left = 170; cmbTrim.Top = y; cmbTrim.Width = 240;
            cmbTrim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTrim.Items.AddRange(new object[] { "Комфорт", "Люкс", "Спорт" });
            y += 40;

            btnSave.Text = "Сохранить";
            btnSave.Left = 120; btnSave.Top = y + 10; btnSave.Width = 200; btnSave.Height = 35;

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblBrand, txtBrand, lblModel, txtModel, lblYear, txtYear, lblVIN, txtVIN,
                lblColor, txtColor, lblPrice, txtPrice, lblEngine, txtEngine,
                lblHp, txtHp, lblTrans, cmbTrans, lblTrim, cmbTrim, btnSave
            });
            this.ClientSize = new System.Drawing.Size(460, y + 70);
            this.Text = "Добавление автомобиля";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ResumeLayout(false);
        }
    }
}