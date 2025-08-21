namespace WindowsFormsApp2
{
    partial class UserControl1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.labela = new System.Windows.Forms.Label();
            this.labelb = new System.Windows.Forms.Label();
            this.tbFarenheit = new System.Windows.Forms.Label();
            this.labeld = new System.Windows.Forms.Label();
            this.buttona = new System.Windows.Forms.Button();
            this.buttonb = new System.Windows.Forms.Button();
            this.tbKelvin = new System.Windows.Forms.TextBox();
            this.tbFahrenheit = new System.Windows.Forms.TextBox();
            this.tbCelsius = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // labela
            // 
            this.labela.AutoSize = true;
            this.labela.Font = new System.Drawing.Font("Old English Text MT", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labela.Location = new System.Drawing.Point(47, 15);
            this.labela.Name = "labela";
            this.labela.Size = new System.Drawing.Size(371, 38);
            this.labela.TabIndex = 0;
            this.labela.Text = "Conversor de temperatura";
            this.labela.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelb
            // 
            this.labelb.AutoSize = true;
            this.labelb.Font = new System.Drawing.Font("Old English Text MT", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelb.Location = new System.Drawing.Point(312, 96);
            this.labelb.Name = "labelb";
            this.labelb.Size = new System.Drawing.Size(99, 33);
            this.labelb.TabIndex = 1;
            this.labelb.Text = "Kelvin";
            // 
            // tbFarenheit
            // 
            this.tbFarenheit.AutoSize = true;
            this.tbFarenheit.Font = new System.Drawing.Font("Old English Text MT", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFarenheit.Location = new System.Drawing.Point(164, 248);
            this.tbFarenheit.Name = "tbFarenheit";
            this.tbFarenheit.Size = new System.Drawing.Size(138, 33);
            this.tbFarenheit.TabIndex = 2;
            this.tbFarenheit.Text = "Farenheit";
            // 
            // labeld
            // 
            this.labeld.AutoSize = true;
            this.labeld.Font = new System.Drawing.Font("Old English Text MT", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeld.Location = new System.Drawing.Point(60, 96);
            this.labeld.Name = "labeld";
            this.labeld.Size = new System.Drawing.Size(109, 33);
            this.labeld.TabIndex = 3;
            this.labeld.Text = "Celsius";
            this.labeld.Click += new System.EventHandler(this.labeld_Click);
            // 
            // buttona
            // 
            this.buttona.BackColor = System.Drawing.Color.Orange;
            this.buttona.Font = new System.Drawing.Font("Old English Text MT", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttona.ForeColor = System.Drawing.Color.Black;
            this.buttona.Location = new System.Drawing.Point(50, 398);
            this.buttona.Name = "buttona";
            this.buttona.Size = new System.Drawing.Size(141, 44);
            this.buttona.TabIndex = 4;
            this.buttona.Text = "Calcular";
            this.buttona.UseVisualStyleBackColor = false;
            this.buttona.Click += new System.EventHandler(this.buttona_Click);
            // 
            // buttonb
            // 
            this.buttonb.BackColor = System.Drawing.Color.Gold;
            this.buttonb.Font = new System.Drawing.Font("Old English Text MT", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonb.ForeColor = System.Drawing.Color.Black;
            this.buttonb.Location = new System.Drawing.Point(277, 397);
            this.buttonb.Name = "buttonb";
            this.buttonb.Size = new System.Drawing.Size(134, 45);
            this.buttonb.TabIndex = 5;
            this.buttonb.Text = "Limpiar";
            this.buttonb.UseVisualStyleBackColor = false;
            // 
            // tbKelvin
            // 
            this.tbKelvin.Font = new System.Drawing.Font("Old English Text MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbKelvin.Location = new System.Drawing.Point(272, 148);
            this.tbKelvin.Name = "tbKelvin";
            this.tbKelvin.Size = new System.Drawing.Size(142, 37);
            this.tbKelvin.TabIndex = 6;
            // 
            // tbFahrenheit
            // 
            this.tbFahrenheit.Font = new System.Drawing.Font("Old English Text MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFahrenheit.Location = new System.Drawing.Point(158, 300);
            this.tbFahrenheit.Name = "tbFahrenheit";
            this.tbFahrenheit.Size = new System.Drawing.Size(152, 37);
            this.tbFahrenheit.TabIndex = 7;
            // 
            // tbCelsius
            // 
            this.tbCelsius.Font = new System.Drawing.Font("Old English Text MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCelsius.Location = new System.Drawing.Point(50, 148);
            this.tbCelsius.Name = "tbCelsius";
            this.tbCelsius.Size = new System.Drawing.Size(141, 37);
            this.tbCelsius.TabIndex = 8;
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.tbCelsius);
            this.Controls.Add(this.tbFahrenheit);
            this.Controls.Add(this.tbKelvin);
            this.Controls.Add(this.buttonb);
            this.Controls.Add(this.buttona);
            this.Controls.Add(this.labeld);
            this.Controls.Add(this.tbFarenheit);
            this.Controls.Add(this.labelb);
            this.Controls.Add(this.labela);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.Color.Transparent;
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(470, 491);
            this.Load += new System.EventHandler(this.UserControl1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labela;
        private System.Windows.Forms.Label labelb;
        private System.Windows.Forms.Label tbFarenheit;
        private System.Windows.Forms.Label labeld;
        private System.Windows.Forms.Button buttona;
        private System.Windows.Forms.Button buttonb;
        private System.Windows.Forms.TextBox tbKelvin;
        private System.Windows.Forms.TextBox tbFahrenheit;
        private System.Windows.Forms.TextBox tbCelsius;
    }
}
