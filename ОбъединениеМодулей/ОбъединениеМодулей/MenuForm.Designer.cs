namespace ОбъединениеМодулей
{
    partial class MenuForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSub;
        private System.Windows.Forms.Button btnModule1;
        private System.Windows.Forms.Button btnModule2;
        private System.Windows.Forms.Button btnModule3;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSub = new System.Windows.Forms.Label();
            this.btnModule1 = new System.Windows.Forms.Button();
            this.btnModule2 = new System.Windows.Forms.Button();
            this.btnModule3 = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(60, 25);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(280, 30);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Главное меню";
            // 
            // labelSub
            // 
            this.labelSub.AutoSize = true;
            this.labelSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelSub.Location = new System.Drawing.Point(40, 65);
            this.labelSub.Name = "labelSub";
            this.labelSub.Size = new System.Drawing.Size(320, 19);
            this.labelSub.TabIndex = 1;
            this.labelSub.Text = "Выберите модуль, который хотите открыть:";
            // 
            // btnModule1
            // 
            this.btnModule1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnModule1.Location = new System.Drawing.Point(40, 110);
            this.btnModule1.Name = "btnModule1";
            this.btnModule1.Size = new System.Drawing.Size(320, 45);
            this.btnModule1.TabIndex = 2;
            this.btnModule1.Text = "Модуль 1: Каталог автомобилей";
            this.btnModule1.UseVisualStyleBackColor = true;
            this.btnModule1.Click += new System.EventHandler(this.btnModule1_Click);
            // 
            // btnModule2
            // 
            this.btnModule2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnModule2.Location = new System.Drawing.Point(40, 165);
            this.btnModule2.Name = "btnModule2";
            this.btnModule2.Size = new System.Drawing.Size(320, 45);
            this.btnModule2.TabIndex = 3;
            this.btnModule2.Text = "Модуль 2: Автосалон (меню форм)";
            this.btnModule2.UseVisualStyleBackColor = true;
            this.btnModule2.Click += new System.EventHandler(this.btnModule2_Click);
            // 
            // btnModule3
            // 
            this.btnModule3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnModule3.Location = new System.Drawing.Point(40, 220);
            this.btnModule3.Name = "btnModule3";
            this.btnModule3.Size = new System.Drawing.Size(320, 45);
            this.btnModule3.TabIndex = 4;
            this.btnModule3.Text = "Модуль 3: Учет и отчеты (вход)";
            this.btnModule3.UseVisualStyleBackColor = true;
            this.btnModule3.Click += new System.EventHandler(this.btnModule3_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnExit.Location = new System.Drawing.Point(40, 290);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(320, 35);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(404, 361);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnModule3);
            this.Controls.Add(this.btnModule2);
            this.Controls.Add(this.btnModule1);
            this.Controls.Add(this.labelSub);
            this.Controls.Add(this.labelTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Объединение модулей";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
