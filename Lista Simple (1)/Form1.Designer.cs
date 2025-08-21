namespace Lista_Simple__1_
{
    partial class Form1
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Listatxt = new System.Windows.Forms.Label();
            this.Ingresarbtn = new System.Windows.Forms.Label();
            this.numerotxt = new System.Windows.Forms.TextBox();
            this.Insetarbtn = new System.Windows.Forms.Button();
            this.eliminarbtn = new System.Windows.Forms.Button();
            this.ListBox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // Listatxt
            // 
            this.Listatxt.AutoSize = true;
            this.Listatxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Listatxt.Location = new System.Drawing.Point(94, 35);
            this.Listatxt.Name = "Listatxt";
            this.Listatxt.Size = new System.Drawing.Size(271, 29);
            this.Listatxt.TabIndex = 0;
            this.Listatxt.Text = "Lista Enlazada Simple";
            // 
            // Ingresarbtn
            // 
            this.Ingresarbtn.AutoSize = true;
            this.Ingresarbtn.Location = new System.Drawing.Point(76, 99);
            this.Ingresarbtn.Name = "Ingresarbtn";
            this.Ingresarbtn.Size = new System.Drawing.Size(85, 13);
            this.Ingresarbtn.TabIndex = 1;
            this.Ingresarbtn.Text = "Ingrese Numero:";
            // 
            // numerotxt
            // 
            this.numerotxt.Location = new System.Drawing.Point(164, 92);
            this.numerotxt.Name = "numerotxt";
            this.numerotxt.Size = new System.Drawing.Size(201, 20);
            this.numerotxt.TabIndex = 2;
            // 
            // Insetarbtn
            // 
            this.Insetarbtn.Location = new System.Drawing.Point(69, 126);
            this.Insetarbtn.Name = "Insetarbtn";
            this.Insetarbtn.Size = new System.Drawing.Size(75, 23);
            this.Insetarbtn.TabIndex = 3;
            this.Insetarbtn.Text = "Insertar ";
            this.Insetarbtn.UseVisualStyleBackColor = true;
            this.Insetarbtn.Click += new System.EventHandler(this.Insetarbtn_Click);
            // 
            // eliminarbtn
            // 
            this.eliminarbtn.Location = new System.Drawing.Point(69, 155);
            this.eliminarbtn.Name = "eliminarbtn";
            this.eliminarbtn.Size = new System.Drawing.Size(75, 23);
            this.eliminarbtn.TabIndex = 4;
            this.eliminarbtn.Text = "Eliminarbtn";
            this.eliminarbtn.UseVisualStyleBackColor = true;
            // 
            // ListBox
            // 
            this.ListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ListBox.FormattingEnabled = true;
            this.ListBox.ItemHeight = 20;
            this.ListBox.Location = new System.Drawing.Point(164, 126);
            this.ListBox.Name = "ListBox";
            this.ListBox.Size = new System.Drawing.Size(201, 364);
            this.ListBox.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 545);
            this.Controls.Add(this.ListBox);
            this.Controls.Add(this.eliminarbtn);
            this.Controls.Add(this.Insetarbtn);
            this.Controls.Add(this.numerotxt);
            this.Controls.Add(this.Ingresarbtn);
            this.Controls.Add(this.Listatxt);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Listatxt;
        private System.Windows.Forms.Label Ingresarbtn;
        private System.Windows.Forms.TextBox numerotxt;
        private System.Windows.Forms.Button Insetarbtn;
        private System.Windows.Forms.Button eliminarbtn;
        private System.Windows.Forms.ListBox ListBox;
    }
}

