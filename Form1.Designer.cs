namespace TPParcial2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btncliente = new Button();
            btncuentacorriente = new Button();
            btninforme = new Button();
            btnSalir = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btncliente
            // 
            btncliente.Location = new Point(43, 208);
            btncliente.Margin = new Padding(3, 4, 3, 4);
            btncliente.Name = "btncliente";
            btncliente.Size = new Size(97, 48);
            btncliente.TabIndex = 0;
            btncliente.Text = "Cliente";
            btncliente.UseVisualStyleBackColor = true;
            btncliente.Click += btncliente_Click;
            // 
            // btncuentacorriente
            // 
            btncuentacorriente.Location = new Point(43, 96);
            btncuentacorriente.Margin = new Padding(3, 4, 3, 4);
            btncuentacorriente.Name = "btncuentacorriente";
            btncuentacorriente.Size = new Size(195, 48);
            btncuentacorriente.TabIndex = 1;
            btncuentacorriente.Text = "Cuenta Corriente";
            btncuentacorriente.UseVisualStyleBackColor = true;
            btncuentacorriente.Click += btncuentacorriente_Click;
            // 
            // btninforme
            // 
            btninforme.Location = new Point(43, 152);
            btninforme.Margin = new Padding(3, 4, 3, 4);
            btninforme.Name = "btninforme";
            btninforme.Size = new Size(195, 48);
            btninforme.TabIndex = 2;
            btninforme.Text = "Movimientos e Informes";
            btninforme.UseVisualStyleBackColor = true;
            btninforme.Click += btninforme_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(255, 128, 128);
            btnSalir.Location = new Point(146, 208);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(92, 48);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 34);
            label1.Name = "label1";
            label1.Size = new Size(259, 34);
            label1.TabIndex = 4;
            label1.Text = "Sistema Bancario";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(292, 303);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btninforme);
            Controls.Add(btncuentacorriente);
            Controls.Add(btncliente);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btncliente;
        private Button btncuentacorriente;
        private Button btninforme;
        private Button btnSalir;
        private Label label1;
    }
}
