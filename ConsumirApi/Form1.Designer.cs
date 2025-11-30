namespace ConsumirApi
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
            dgDatos = new DataGridView();
            btnMostrar = new Button();
            lbId = new Label();
            lbNombre = new Label();
            lbTipo = new Label();
            lbNivel = new Label();
            lbDescripcion = new Label();
            txbId = new TextBox();
            txbNombre = new TextBox();
            txbTipo = new TextBox();
            txbNivel = new TextBox();
            txbDescription = new TextBox();
            btnAgregar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgDatos).BeginInit();
            SuspendLayout();
            // 
            // dgDatos
            // 
            dgDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgDatos.Location = new Point(408, 23);
            dgDatos.Name = "dgDatos";
            dgDatos.RowHeadersWidth = 82;
            dgDatos.Size = new Size(1015, 382);
            dgDatos.TabIndex = 0;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(191, 427);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(150, 46);
            btnMostrar.TabIndex = 1;
            btnMostrar.Text = "Mostrar";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click_1;
            // 
            // lbId
            // 
            lbId.AutoSize = true;
            lbId.Location = new Point(107, 33);
            lbId.Name = "lbId";
            lbId.Size = new Size(42, 32);
            lbId.TabIndex = 2;
            lbId.Text = "ID:";
            // 
            // lbNombre
            // 
            lbNombre.AutoSize = true;
            lbNombre.Location = new Point(42, 100);
            lbNombre.Name = "lbNombre";
            lbNombre.Size = new Size(107, 32);
            lbNombre.TabIndex = 3;
            lbNombre.Text = "Nombre:";
            // 
            // lbTipo
            // 
            lbTipo.AutoSize = true;
            lbTipo.Location = new Point(83, 172);
            lbTipo.Name = "lbTipo";
            lbTipo.Size = new Size(66, 32);
            lbTipo.TabIndex = 4;
            lbTipo.Text = "Tipo:";
            // 
            // lbNivel
            // 
            lbNivel.AutoSize = true;
            lbNivel.Location = new Point(75, 261);
            lbNivel.Name = "lbNivel";
            lbNivel.Size = new Size(74, 32);
            lbNivel.TabIndex = 5;
            lbNivel.Text = "Nivel:";
            // 
            // lbDescripcion
            // 
            lbDescripcion.AutoSize = true;
            lbDescripcion.Location = new Point(6, 329);
            lbDescripcion.Name = "lbDescripcion";
            lbDescripcion.Size = new Size(143, 32);
            lbDescripcion.TabIndex = 6;
            lbDescripcion.Text = "Descripcion:";
            // 
            // txbId
            // 
            txbId.Location = new Point(176, 33);
            txbId.Name = "txbId";
            txbId.Size = new Size(200, 39);
            txbId.TabIndex = 7;
            // 
            // txbNombre
            // 
            txbNombre.Location = new Point(176, 100);
            txbNombre.Name = "txbNombre";
            txbNombre.Size = new Size(200, 39);
            txbNombre.TabIndex = 8;
            // 
            // txbTipo
            // 
            txbTipo.Location = new Point(176, 185);
            txbTipo.Name = "txbTipo";
            txbTipo.Size = new Size(200, 39);
            txbTipo.TabIndex = 9;
            // 
            // txbNivel
            // 
            txbNivel.Location = new Point(176, 261);
            txbNivel.Name = "txbNivel";
            txbNivel.Size = new Size(200, 39);
            txbNivel.TabIndex = 10;
            // 
            // txbDescription
            // 
            txbDescription.Location = new Point(176, 338);
            txbDescription.Name = "txbDescription";
            txbDescription.Size = new Size(200, 39);
            txbDescription.TabIndex = 11;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(408, 471);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(150, 46);
            btnAgregar.TabIndex = 12;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(685, 471);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 46);
            btnActualizar.TabIndex = 13;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(987, 471);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 46);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1453, 635);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnAgregar);
            Controls.Add(txbDescription);
            Controls.Add(txbNivel);
            Controls.Add(txbTipo);
            Controls.Add(txbNombre);
            Controls.Add(txbId);
            Controls.Add(lbDescripcion);
            Controls.Add(lbNivel);
            Controls.Add(lbTipo);
            Controls.Add(lbNombre);
            Controls.Add(lbId);
            Controls.Add(btnMostrar);
            Controls.Add(dgDatos);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgDatos;
        private Button btnMostrar;
        private Label lbId;
        private Label lbNombre;
        private Label lbTipo;
        private Label lbNivel;
        private Label lbDescripcion;
        private TextBox txbId;
        private TextBox txbNombre;
        private TextBox txbTipo;
        private TextBox txbNivel;
        private TextBox txbDescription;
        private Button btnAgregar;
        private Button btnActualizar;
        private Button btnEliminar;
    }
}
