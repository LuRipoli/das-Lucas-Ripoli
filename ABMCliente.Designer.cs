namespace Vista
{
    partial class ABMCliente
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
            components = new System.ComponentModel.Container();
            btneliminar = new Button();
            btnagregar = new Button();
            dgvClientes = new DataGridView();
            grupoagg = new GroupBox();
            label4 = new Label();
            txttelefono = new TextBox();
            label3 = new Label();
            txtdni = new TextBox();
            label2 = new Label();
            txtapellido = new TextBox();
            label1 = new Label();
            txtnombre = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            grupomod = new GroupBox();
            label5 = new Label();
            txtmodtelef = new TextBox();
            label6 = new Label();
            txtmoddni = new TextBox();
            label7 = new Label();
            txtmodapellido = new TextBox();
            label8 = new Label();
            txtmodnombre = new TextBox();
            btnomdificar = new Button();
            btnsalir = new Button();
            btnguardar = new Button();
            btnInstrucciones = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            grupoagg.SuspendLayout();
            grupomod.SuspendLayout();
            SuspendLayout();
            // 
            // btneliminar
            // 
            btneliminar.Location = new Point(730, 376);
            btneliminar.Margin = new Padding(3, 4, 3, 4);
            btneliminar.Name = "btneliminar";
            btneliminar.Size = new Size(95, 40);
            btneliminar.TabIndex = 5;
            btneliminar.Text = "Eliminar";
            btneliminar.UseVisualStyleBackColor = true;
            btneliminar.Click += btneliminar_Click_1;
            // 
            // btnagregar
            // 
            btnagregar.Location = new Point(631, 376);
            btnagregar.Margin = new Padding(3, 4, 3, 4);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(93, 40);
            btnagregar.TabIndex = 3;
            btnagregar.Text = "Agregar";
            btnagregar.UseVisualStyleBackColor = true;
            btnagregar.Click += btnagregar_Click;
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(14, 16);
            dgvClientes.Margin = new Padding(3, 4, 3, 4);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.Size = new Size(850, 319);
            dgvClientes.TabIndex = 6;
            // 
            // grupoagg
            // 
            grupoagg.Controls.Add(label4);
            grupoagg.Controls.Add(txttelefono);
            grupoagg.Controls.Add(label3);
            grupoagg.Controls.Add(txtdni);
            grupoagg.Controls.Add(label2);
            grupoagg.Controls.Add(txtapellido);
            grupoagg.Controls.Add(label1);
            grupoagg.Controls.Add(txtnombre);
            grupoagg.Location = new Point(14, 356);
            grupoagg.Margin = new Padding(3, 4, 3, 4);
            grupoagg.Name = "grupoagg";
            grupoagg.Padding = new Padding(3, 4, 3, 4);
            grupoagg.Size = new Size(296, 197);
            grupoagg.TabIndex = 7;
            grupoagg.TabStop = false;
            grupoagg.Text = "Agregar Cliente";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 149);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 11;
            label4.Text = "Telefono";
            // 
            // txttelefono
            // 
            txttelefono.Location = new Point(82, 145);
            txttelefono.Margin = new Padding(3, 4, 3, 4);
            txttelefono.Name = "txttelefono";
            txttelefono.Size = new Size(114, 27);
            txttelefono.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 111);
            label3.Name = "label3";
            label3.Size = new Size(32, 20);
            label3.TabIndex = 9;
            label3.Text = "Dni";
            // 
            // txtdni
            // 
            txtdni.Location = new Point(82, 107);
            txtdni.Margin = new Padding(3, 4, 3, 4);
            txtdni.Name = "txtdni";
            txtdni.Size = new Size(114, 27);
            txtdni.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 72);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 7;
            label2.Text = "Apellido";
            // 
            // txtapellido
            // 
            txtapellido.Location = new Point(82, 68);
            txtapellido.Margin = new Padding(3, 4, 3, 4);
            txtapellido.Name = "txtapellido";
            txtapellido.Size = new Size(114, 27);
            txtapellido.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 33);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 5;
            label1.Text = "Nombre";
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(82, 29);
            txtnombre.Margin = new Padding(3, 4, 3, 4);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(114, 27);
            txtnombre.TabIndex = 4;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // grupomod
            // 
            grupomod.Controls.Add(label5);
            grupomod.Controls.Add(txtmodtelef);
            grupomod.Controls.Add(label6);
            grupomod.Controls.Add(txtmoddni);
            grupomod.Controls.Add(label7);
            grupomod.Controls.Add(txtmodapellido);
            grupomod.Controls.Add(label8);
            grupomod.Controls.Add(txtmodnombre);
            grupomod.Location = new Point(330, 356);
            grupomod.Margin = new Padding(3, 4, 3, 4);
            grupomod.Name = "grupomod";
            grupomod.Padding = new Padding(3, 4, 3, 4);
            grupomod.Size = new Size(294, 197);
            grupomod.TabIndex = 9;
            grupomod.TabStop = false;
            grupomod.Text = "Modificar Cliente";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 149);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 11;
            label5.Text = "Telefono";
            // 
            // txtmodtelef
            // 
            txtmodtelef.Location = new Point(82, 145);
            txtmodtelef.Margin = new Padding(3, 4, 3, 4);
            txtmodtelef.Name = "txtmodtelef";
            txtmodtelef.Size = new Size(114, 27);
            txtmodtelef.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(7, 111);
            label6.Name = "label6";
            label6.Size = new Size(32, 20);
            label6.TabIndex = 9;
            label6.Text = "Dni";
            // 
            // txtmoddni
            // 
            txtmoddni.Location = new Point(82, 107);
            txtmoddni.Margin = new Padding(3, 4, 3, 4);
            txtmoddni.Name = "txtmoddni";
            txtmoddni.Size = new Size(114, 27);
            txtmoddni.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(7, 72);
            label7.Name = "label7";
            label7.Size = new Size(66, 20);
            label7.TabIndex = 7;
            label7.Text = "Apellido";
            // 
            // txtmodapellido
            // 
            txtmodapellido.Location = new Point(82, 68);
            txtmodapellido.Margin = new Padding(3, 4, 3, 4);
            txtmodapellido.Name = "txtmodapellido";
            txtmodapellido.Size = new Size(114, 27);
            txtmodapellido.TabIndex = 6;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(7, 33);
            label8.Name = "label8";
            label8.Size = new Size(64, 20);
            label8.TabIndex = 5;
            label8.Text = "Nombre";
            // 
            // txtmodnombre
            // 
            txtmodnombre.Location = new Point(82, 29);
            txtmodnombre.Margin = new Padding(3, 4, 3, 4);
            txtmodnombre.Name = "txtmodnombre";
            txtmodnombre.Size = new Size(114, 27);
            txtmodnombre.TabIndex = 4;
            // 
            // btnomdificar
            // 
            btnomdificar.Location = new Point(631, 428);
            btnomdificar.Margin = new Padding(3, 4, 3, 4);
            btnomdificar.Name = "btnomdificar";
            btnomdificar.Size = new Size(93, 40);
            btnomdificar.TabIndex = 10;
            btnomdificar.Text = "Modificar";
            btnomdificar.UseVisualStyleBackColor = true;
            btnomdificar.Click += btnomdificar_Click;
            // 
            // btnsalir
            // 
            btnsalir.Location = new Point(771, 513);
            btnsalir.Margin = new Padding(3, 4, 3, 4);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(93, 40);
            btnsalir.TabIndex = 12;
            btnsalir.Text = "Salir";
            btnsalir.UseVisualStyleBackColor = true;
            btnsalir.Click += btnsalir_Click;
            // 
            // btnguardar
            // 
            btnguardar.Location = new Point(730, 428);
            btnguardar.Margin = new Padding(3, 4, 3, 4);
            btnguardar.Name = "btnguardar";
            btnguardar.Size = new Size(93, 40);
            btnguardar.TabIndex = 13;
            btnguardar.Text = "Guardar";
            btnguardar.UseVisualStyleBackColor = true;
            btnguardar.Click += btnguardar_Click;
            // 
            // btnInstrucciones
            // 
            btnInstrucciones.BackColor = Color.FromArgb(192, 255, 255);
            btnInstrucciones.Location = new Point(654, 513);
            btnInstrucciones.Margin = new Padding(3, 4, 3, 4);
            btnInstrucciones.Name = "btnInstrucciones";
            btnInstrucciones.Size = new Size(111, 40);
            btnInstrucciones.TabIndex = 14;
            btnInstrucciones.Text = "Instrucciones";
            btnInstrucciones.UseVisualStyleBackColor = false;
            btnInstrucciones.Click += btnInstrucciones_Click;
            // 
            // ABMCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 568);
            Controls.Add(btnInstrucciones);
            Controls.Add(btnguardar);
            Controls.Add(btnomdificar);
            Controls.Add(btnsalir);
            Controls.Add(grupomod);
            Controls.Add(grupoagg);
            Controls.Add(dgvClientes);
            Controls.Add(btneliminar);
            Controls.Add(btnagregar);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ABMCliente";
            Text = "ABMCliente";
            Load += ABMCliente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            grupoagg.ResumeLayout(false);
            grupoagg.PerformLayout();
            grupomod.ResumeLayout(false);
            grupomod.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btneliminar;
        private Button btnagregar;
        private DataGridView dataGridView1;
        private GroupBox grupoagg;
        private Label label4;
        private TextBox txttelefono;
        private Label label3;
        private TextBox txtdni;
        private Label label2;
        private TextBox txtapellido;
        private Label label1;
        private TextBox txtnombre;
        private ContextMenuStrip contextMenuStrip1;
        private GroupBox grupomod;
        private Label label5;
        private TextBox txtmodtelef;
        private Label label6;
        private TextBox txtmoddni;
        private Label label7;
        private TextBox txtmodapellido;
        private Label label8;
        private TextBox txtmodnombre;
        private Button btnomdificar;
        private Button btnsalir;
        private Button btnguardar;
        private DataGridView dgvClientes;
        private Button btnInstrucciones;
    }
}