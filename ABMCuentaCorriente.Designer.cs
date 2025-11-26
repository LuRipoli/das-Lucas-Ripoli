namespace Vista
{
    partial class ABMCuentaCorriente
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
            btnguardar = new Button();
            btnomdificar = new Button();
            btnsalir = new Button();
            grupomod = new GroupBox();
            cmbClienteIdModificar = new ComboBox();
            txtNumeroModificar = new TextBox();
            label5 = new Label();
            label6 = new Label();
            grupoagg = new GroupBox();
            cmbClienteId = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            txtNumero = new TextBox();
            dgvCuentas = new DataGridView();
            btneliminar = new Button();
            btnagregar = new Button();
            label9 = new Label();
            cmbFiltrar = new ComboBox();
            btnInstrucciones = new Button();
            grupomod.SuspendLayout();
            grupoagg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).BeginInit();
            SuspendLayout();
            // 
            // btnguardar
            // 
            btnguardar.Location = new Point(235, 446);
            btnguardar.Margin = new Padding(3, 4, 3, 4);
            btnguardar.Name = "btnguardar";
            btnguardar.Size = new Size(182, 35);
            btnguardar.TabIndex = 21;
            btnguardar.Text = "Guardar";
            btnguardar.UseVisualStyleBackColor = true;
            btnguardar.Click += btnguardar_Click;
            // 
            // btnomdificar
            // 
            btnomdificar.Location = new Point(38, 446);
            btnomdificar.Margin = new Padding(3, 4, 3, 4);
            btnomdificar.Name = "btnomdificar";
            btnomdificar.Size = new Size(182, 35);
            btnomdificar.TabIndex = 19;
            btnomdificar.Text = "Modificar";
            btnomdificar.UseVisualStyleBackColor = true;
            btnomdificar.Click += btnomdificar_Click;
            // 
            // btnsalir
            // 
            btnsalir.Location = new Point(1053, 450);
            btnsalir.Margin = new Padding(3, 4, 3, 4);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(182, 35);
            btnsalir.TabIndex = 20;
            btnsalir.Text = "Salir";
            btnsalir.UseVisualStyleBackColor = true;
            btnsalir.Click += btnsalir_Click;
            // 
            // grupomod
            // 
            grupomod.Controls.Add(cmbClienteIdModificar);
            grupomod.Controls.Add(txtNumeroModificar);
            grupomod.Controls.Add(label5);
            grupomod.Controls.Add(label6);
            grupomod.Location = new Point(735, 340);
            grupomod.Margin = new Padding(3, 4, 3, 4);
            grupomod.Name = "grupomod";
            grupomod.Padding = new Padding(3, 4, 3, 4);
            grupomod.Size = new Size(269, 120);
            grupomod.TabIndex = 18;
            grupomod.TabStop = false;
            grupomod.Text = "Modificar Cuenta";
            // 
            // cmbClienteIdModificar
            // 
            cmbClienteIdModificar.FormattingEnabled = true;
            cmbClienteIdModificar.Location = new Point(128, 50);
            cmbClienteIdModificar.Name = "cmbClienteIdModificar";
            cmbClienteIdModificar.Size = new Size(114, 28);
            cmbClienteIdModificar.TabIndex = 17;
            cmbClienteIdModificar.SelectedIndexChanged += cmbClienteIdModificar_SelectedIndexChanged;
            // 
            // txtNumeroModificar
            // 
            txtNumeroModificar.Location = new Point(128, 85);
            txtNumeroModificar.Margin = new Padding(3, 4, 3, 4);
            txtNumeroModificar.Name = "txtNumeroModificar";
            txtNumeroModificar.Size = new Size(114, 27);
            txtNumeroModificar.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 52);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 13;
            label5.Text = "Cliente Id";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 90);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 11;
            label6.Text = "Numero";
            // 
            // grupoagg
            // 
            grupoagg.Controls.Add(cmbClienteId);
            grupoagg.Controls.Add(label2);
            grupoagg.Controls.Add(label1);
            grupoagg.Controls.Add(txtNumero);
            grupoagg.Location = new Point(446, 340);
            grupoagg.Margin = new Padding(3, 4, 3, 4);
            grupoagg.Name = "grupoagg";
            grupoagg.Padding = new Padding(3, 4, 3, 4);
            grupoagg.Size = new Size(260, 120);
            grupoagg.TabIndex = 17;
            grupoagg.TabStop = false;
            grupoagg.Text = "Agregar Cuenta";
            // 
            // cmbClienteId
            // 
            cmbClienteId.FormattingEnabled = true;
            cmbClienteId.Location = new Point(129, 49);
            cmbClienteId.Name = "cmbClienteId";
            cmbClienteId.Size = new Size(114, 28);
            cmbClienteId.TabIndex = 16;
            cmbClienteId.SelectedIndexChanged += cmbClienteId_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 52);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 7;
            label2.Text = "Cliente Id";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 89);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 5;
            label1.Text = "Numero";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(129, 84);
            txtNumero.Margin = new Padding(3, 4, 3, 4);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(114, 27);
            txtNumero.TabIndex = 4;
            // 
            // dgvCuentas
            // 
            dgvCuentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCuentas.Location = new Point(38, 13);
            dgvCuentas.Margin = new Padding(3, 4, 3, 4);
            dgvCuentas.Name = "dgvCuentas";
            dgvCuentas.RowHeadersWidth = 51;
            dgvCuentas.Size = new Size(1197, 267);
            dgvCuentas.TabIndex = 16;
            dgvCuentas.CellContentClick += dgvClientes_CellContentClick;
            // 
            // btneliminar
            // 
            btneliminar.Location = new Point(235, 394);
            btneliminar.Margin = new Padding(3, 4, 3, 4);
            btneliminar.Name = "btneliminar";
            btneliminar.Size = new Size(184, 35);
            btneliminar.TabIndex = 15;
            btneliminar.Text = "Eliminar";
            btneliminar.UseVisualStyleBackColor = true;
            btneliminar.Click += btneliminar_Click;
            // 
            // btnagregar
            // 
            btnagregar.Location = new Point(38, 394);
            btnagregar.Margin = new Padding(3, 4, 3, 4);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(182, 35);
            btnagregar.TabIndex = 14;
            btnagregar.Text = "Agregar";
            btnagregar.UseVisualStyleBackColor = true;
            btnagregar.Click += btnagregar_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(44, 316);
            label9.Name = "label9";
            label9.Size = new Size(91, 20);
            label9.TabIndex = 12;
            label9.Text = "FIltrar por id";
            // 
            // cmbFiltrar
            // 
            cmbFiltrar.FormattingEnabled = true;
            cmbFiltrar.Location = new Point(44, 343);
            cmbFiltrar.Name = "cmbFiltrar";
            cmbFiltrar.Size = new Size(139, 28);
            cmbFiltrar.TabIndex = 24;
            cmbFiltrar.SelectedIndexChanged += cmbFiltrar_SelectedIndexChanged;
            // 
            // btnInstrucciones
            // 
            btnInstrucciones.BackColor = Color.FromArgb(192, 255, 255);
            btnInstrucciones.Location = new Point(1053, 407);
            btnInstrucciones.Margin = new Padding(3, 4, 3, 4);
            btnInstrucciones.Name = "btnInstrucciones";
            btnInstrucciones.Size = new Size(182, 35);
            btnInstrucciones.TabIndex = 25;
            btnInstrucciones.Text = "Instrucciones";
            btnInstrucciones.UseVisualStyleBackColor = false;
            btnInstrucciones.Click += btnInstrucciones_Click;
            // 
            // ABMCuentaCorriente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1253, 512);
            Controls.Add(btnInstrucciones);
            Controls.Add(cmbFiltrar);
            Controls.Add(label9);
            Controls.Add(btnguardar);
            Controls.Add(btnomdificar);
            Controls.Add(btnsalir);
            Controls.Add(grupomod);
            Controls.Add(grupoagg);
            Controls.Add(dgvCuentas);
            Controls.Add(btneliminar);
            Controls.Add(btnagregar);
            Name = "ABMCuentaCorriente";
            Text = "ABMCuentaCorriente";
            Load += ABMCuentaCorriente_Load;
            grupomod.ResumeLayout(false);
            grupomod.PerformLayout();
            grupoagg.ResumeLayout(false);
            grupoagg.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnguardar;
        private Button btnomdificar;
        private Button btnsalir;
        private GroupBox grupomod;
        private GroupBox grupoagg;
        private Label label2;
        private Label label1;
        private TextBox txtNumero;
        private DataGridView dgvCuentas;
        private Button btneliminar;
        private Button btnagregar;
        private Label label9;
        private TextBox txtNumeroModificar;
        private Label label5;
        private Label label6;
        private ComboBox cmbClienteId;
        private ComboBox cmbClienteIdModificar;
        private ComboBox cmbFiltrar;
        private Button btnInstrucciones;
    }
}