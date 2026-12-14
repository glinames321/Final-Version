namespace Module1_Catalog
{
    partial class CarCardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.GroupBox grpPrice;
        private System.Windows.Forms.Label lblNewPrice;
        private System.Windows.Forms.TextBox txtNewPrice;
        private System.Windows.Forms.Button btnUpdatePrice;
        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnApplyStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.grpPrice = new System.Windows.Forms.GroupBox();
            this.lblNewPrice = new System.Windows.Forms.Label();
            this.txtNewPrice = new System.Windows.Forms.TextBox();
            this.btnUpdatePrice = new System.Windows.Forms.Button();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnApplyStatus = new System.Windows.Forms.Button();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Text = "Toyota Camry (2023)";

            this.lblInfo.AutoSize = false;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo.Location = new System.Drawing.Point(20, 55);
            this.lblInfo.Size = new System.Drawing.Size(420, 200);
            this.lblInfo.Text = "VIN: ...\r\nЦвет: ...\r\nЦена: ...";

            this.grpPrice.Text = "Переоценка";
            this.grpPrice.Location = new System.Drawing.Point(20, 270);
            this.grpPrice.Size = new System.Drawing.Size(410, 90);

            this.lblNewPrice.AutoSize = true;
            this.lblNewPrice.Location = new System.Drawing.Point(10, 35);
            this.lblNewPrice.Text = "Новая цена:";

            this.txtNewPrice.Location = new System.Drawing.Point(105, 30);
            this.txtNewPrice.Size = new System.Drawing.Size(130, 22);

            this.btnUpdatePrice.Text = "Обновить";
            this.btnUpdatePrice.Location = new System.Drawing.Point(250, 28);
            this.btnUpdatePrice.Size = new System.Drawing.Size(140, 30);

            this.grpPrice.Controls.Add(this.lblNewPrice);
            this.grpPrice.Controls.Add(this.txtNewPrice);
            this.grpPrice.Controls.Add(this.btnUpdatePrice);

            this.grpStatus.Text = "продажа / бронь";
            this.grpStatus.Location = new System.Drawing.Point(20, 370);
            this.grpStatus.Size = new System.Drawing.Size(410, 90);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(10, 35);
            this.lblStatus.Text = "Статус:";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Location = new System.Drawing.Point(75, 30);
            this.cmbStatus.Size = new System.Drawing.Size(160, 22);
            this.cmbStatus.Items.AddRange(new object[] { "В наличии", "Забронировано", "Продано" });

            this.btnApplyStatus.Text = "Применить";
            this.btnApplyStatus.Location = new System.Drawing.Point(250, 28);
            this.btnApplyStatus.Size = new System.Drawing.Size(140, 30);

            this.grpStatus.Controls.Add(this.lblStatus);
            this.grpStatus.Controls.Add(this.cmbStatus);
            this.grpStatus.Controls.Add(this.btnApplyStatus);

            this.ClientSize = new System.Drawing.Size(460, 490);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.grpPrice);
            this.Controls.Add(this.grpStatus);
            this.Text = "Карточка автомобиля";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}