namespace Vista
{
    partial class Movimientos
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
            btnRegistrarMonto = new Button();
            btnGenerarInforme = new Button();
            btnSalir = new Button();
            label1 = new Label();
            txtMonto = new TextBox();
            cmbCuentas = new ComboBox();
            grpTipo = new GroupBox();
            rbtDebito = new RadioButton();
            rbtCredito = new RadioButton();
            dgvMovimientos = new DataGridView();
            btnInstrucciones = new Button();
            grpTipo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            SuspendLayout();
            // 
            // btnRegistrarMonto
            // 
            btnRegistrarMonto.Location = new Point(5, 175);
            btnRegistrarMonto.Name = "btnRegistrarMonto";
            btnRegistrarMonto.Size = new Size(225, 29);
            btnRegistrarMonto.TabIndex = 0;
            btnRegistrarMonto.Text = "Registrar Monto";
            btnRegistrarMonto.UseVisualStyleBackColor = true;
            btnRegistrarMonto.Click += btnRegistrarMonto_Click;
            // 
            // btnGenerarInforme
            // 
            btnGenerarInforme.Location = new Point(12, 409);
            btnGenerarInforme.Name = "btnGenerarInforme";
            btnGenerarInforme.Size = new Size(152, 29);
            btnGenerarInforme.TabIndex = 1;
            btnGenerarInforme.Text = "Generar Informe";
            btnGenerarInforme.UseVisualStyleBackColor = true;
            btnGenerarInforme.Click += btnGenerarInforme_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(694, 409);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.TextAlign = ContentAlignment.TopCenter;
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 3;
            label1.Text = "ID Cuenta";
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(3, 142);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(225, 27);
            txtMonto.TabIndex = 4;
            // 
            // cmbCuentas
            // 
            cmbCuentas.FormattingEnabled = true;
            cmbCuentas.Location = new Point(88, 17);
            cmbCuentas.Name = "cmbCuentas";
            cmbCuentas.Size = new Size(151, 28);
            cmbCuentas.TabIndex = 5;
            cmbCuentas.SelectedIndexChanged += cmbClientes_SelectedIndexChanged;
            // 
            // grpTipo
            // 
            grpTipo.Controls.Add(rbtDebito);
            grpTipo.Controls.Add(rbtCredito);
            grpTipo.Location = new Point(3, 51);
            grpTipo.Name = "grpTipo";
            grpTipo.Size = new Size(225, 85);
            grpTipo.TabIndex = 7;
            grpTipo.TabStop = false;
            grpTipo.Text = "Tipo";
            // 
            // rbtDebito
            // 
            rbtDebito.AutoSize = true;
            rbtDebito.Location = new Point(8, 55);
            rbtDebito.Name = "rbtDebito";
            rbtDebito.Size = new Size(76, 24);
            rbtDebito.TabIndex = 1;
            rbtDebito.TabStop = true;
            rbtDebito.Text = "Debito";
            rbtDebito.UseVisualStyleBackColor = true;
            // 
            // rbtCredito
            // 
            rbtCredito.AutoSize = true;
            rbtCredito.Location = new Point(8, 26);
            rbtCredito.Name = "rbtCredito";
            rbtCredito.Size = new Size(79, 24);
            rbtCredito.TabIndex = 0;
            rbtCredito.TabStop = true;
            rbtCredito.Text = "Credito";
            rbtCredito.UseVisualStyleBackColor = true;
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientos.Location = new Point(263, 20);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.RowHeadersWidth = 51;
            dgvMovimientos.Size = new Size(525, 383);
            dgvMovimientos.TabIndex = 8;
            // 
            // btnInstrucciones
            // 
            btnInstrucciones.BackColor = Color.FromArgb(192, 255, 255);
            btnInstrucciones.Location = new Point(12, 372);
            btnInstrucciones.Margin = new Padding(3, 4, 3, 4);
            btnInstrucciones.Name = "btnInstrucciones";
            btnInstrucciones.Size = new Size(152, 31);
            btnInstrucciones.TabIndex = 26;
            btnInstrucciones.Text = "Instrucciones";
            btnInstrucciones.UseVisualStyleBackColor = false;
            btnInstrucciones.Click += btnInstrucciones_Click;
            // 
            // Movimientos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnInstrucciones);
            Controls.Add(dgvMovimientos);
            Controls.Add(grpTipo);
            Controls.Add(cmbCuentas);
            Controls.Add(txtMonto);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnGenerarInforme);
            Controls.Add(btnRegistrarMonto);
            Name = "Movimientos";
            Text = "Movimientos";
            Load += Movimientos_Load;
            grpTipo.ResumeLayout(false);
            grpTipo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrarMonto;
        private Button btnGenerarInforme;
        private Button btnSalir;
        private Label label1;
        private TextBox txtMonto;
        private ComboBox cmbCuentas;
        private GroupBox grpTipo;
        private DataGridView dgvMovimientos;
        private RadioButton rbtDebito;
        private RadioButton rbtCredito;
        private Button btnInstrucciones;
    }
}