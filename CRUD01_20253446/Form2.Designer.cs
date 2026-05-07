namespace CRUD01_20253446
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textcod2 = new System.Windows.Forms.TextBox();
            this.textapel2 = new System.Windows.Forms.TextBox();
            this.textnom2 = new System.Windows.Forms.TextBox();
            this.textedad2 = new System.Windows.Forms.TextBox();
            this.buscar2 = new System.Windows.Forms.Button();
            this.insertar2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(115, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Código\r\n";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(115, 131);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nombre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(115, 247);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Edad";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(115, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Apellido";
            // 
            // textcod2
            // 
            this.textcod2.Location = new System.Drawing.Point(240, 62);
            this.textcod2.Name = "textcod2";
            this.textcod2.Size = new System.Drawing.Size(202, 20);
            this.textcod2.TabIndex = 6;
            // 
            // textapel2
            // 
            this.textapel2.Location = new System.Drawing.Point(240, 187);
            this.textapel2.Name = "textapel2";
            this.textapel2.Size = new System.Drawing.Size(202, 20);
            this.textapel2.TabIndex = 7;
            // 
            // textnom2
            // 
            this.textnom2.Location = new System.Drawing.Point(240, 131);
            this.textnom2.Name = "textnom2";
            this.textnom2.Size = new System.Drawing.Size(202, 20);
            this.textnom2.TabIndex = 8;
            // 
            // textedad2
            // 
            this.textedad2.Location = new System.Drawing.Point(240, 249);
            this.textedad2.Name = "textedad2";
            this.textedad2.Size = new System.Drawing.Size(202, 20);
            this.textedad2.TabIndex = 9;
            // 
            // buscar2
            // 
            this.buscar2.Location = new System.Drawing.Point(464, 317);
            this.buscar2.Name = "buscar2";
            this.buscar2.Size = new System.Drawing.Size(183, 68);
            this.buscar2.TabIndex = 10;
            this.buscar2.Text = "BUSCAR";
            this.buscar2.UseVisualStyleBackColor = true;
            this.buscar2.Click += new System.EventHandler(this.buscar2_Click);
            // 
            // insertar2
            // 
            this.insertar2.Location = new System.Drawing.Point(144, 317);
            this.insertar2.Name = "insertar2";
            this.insertar2.Size = new System.Drawing.Size(183, 68);
            this.insertar2.TabIndex = 11;
            this.insertar2.Text = "INSERTAR";
            this.insertar2.UseVisualStyleBackColor = true;
            this.insertar2.Click += new System.EventHandler(this.insertar2_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.insertar2);
            this.Controls.Add(this.buscar2);
            this.Controls.Add(this.textedad2);
            this.Controls.Add(this.textnom2);
            this.Controls.Add(this.textapel2);
            this.Controls.Add(this.textcod2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textcod2;
        private System.Windows.Forms.TextBox textapel2;
        private System.Windows.Forms.TextBox textnom2;
        private System.Windows.Forms.TextBox textedad2;
        private System.Windows.Forms.Button buscar2;
        private System.Windows.Forms.Button insertar2;
    }
}