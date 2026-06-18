namespace InventarioApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblID = new Label();
            txtId = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCategoria = new Label();
            txtCategoria = new TextBox();
            lblCantidad = new Label();
            txtCantidad = new TextBox();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            btnAgregar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            btnListar = new Button();
            btnGuardar = new Button();
            btnCargar = new Button();
            btnReporte = new Button();
            lstProductos = new ListBox();
            txtMensajes = new TextBox();
            SuspendLayout();
            //
            // lblID
            //
            lblID.AutoSize = true;
            lblID.Location = new Point(30, 30);
            lblID.Name = "lblID";
            lblID.Size = new Size(27, 20);
            lblID.TabIndex = 0;
            lblID.Text = "ID:";
            //
            // txtId
            //
            txtId.Location = new Point(120, 27);
            txtId.Name = "txtId";
            txtId.Size = new Size(150, 27);
            txtId.TabIndex = 1;
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(30, 70);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            //
            // txtNombre
            //
            txtNombre.Location = new Point(120, 67);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(220, 27);
            txtNombre.TabIndex = 3;
            //
            // lblCategoria
            //
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(30, 110);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(74, 20);
            lblCategoria.TabIndex = 4;
            lblCategoria.Text = "Categoria:";
            //
            // txtCategoria
            //
            txtCategoria.Location = new Point(120, 107);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(220, 27);
            txtCategoria.TabIndex = 5;
            //
            // lblCantidad
            //
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(30, 150);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(69, 20);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad:";
            //
            // txtCantidad
            //
            txtCantidad.Location = new Point(120, 147);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(150, 27);
            txtCantidad.TabIndex = 7;
            //
            // lblPrecio
            //
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(30, 190);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(50, 20);
            lblPrecio.TabIndex = 8;
            lblPrecio.Text = "Precio:";
            //
            // txtPrecio
            //
            txtPrecio.Location = new Point(120, 187);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(150, 27);
            txtPrecio.TabIndex = 9;
            //
            // btnAgregar
            //
            btnAgregar.Location = new Point(30, 240);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(160, 40);
            btnAgregar.TabIndex = 10;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            //
            // btnEditar
            //
            btnEditar.Location = new Point(200, 240);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(160, 40);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            //
            // btnEliminar
            //
            btnEliminar.Location = new Point(30, 290);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(160, 40);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            //
            // btnBuscar
            //
            btnBuscar.Location = new Point(200, 290);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(160, 40);
            btnBuscar.TabIndex = 13;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            //
            // btnListar
            //
            btnListar.Location = new Point(30, 340);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(160, 40);
            btnListar.TabIndex = 14;
            btnListar.Text = "Listar todos";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            //
            // btnGuardar
            //
            btnGuardar.Location = new Point(200, 340);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(160, 40);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar en archivo";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            //
            // btnCargar
            //
            btnCargar.Location = new Point(30, 390);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(160, 40);
            btnCargar.TabIndex = 16;
            btnCargar.Text = "Cargar desde archivo";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            //
            // btnReporte
            //
            btnReporte.Location = new Point(200, 390);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(160, 40);
            btnReporte.TabIndex = 17;
            btnReporte.Text = "Reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            //
            // lstProductos
            //
            lstProductos.FormattingEnabled = true;
            lstProductos.Location = new Point(400, 30);
            lstProductos.Name = "lstProductos";
            lstProductos.Size = new Size(550, 300);
            lstProductos.TabIndex = 18;
            //
            // txtMensajes
            //
            txtMensajes.Location = new Point(400, 350);
            txtMensajes.Multiline = true;
            txtMensajes.Name = "txtMensajes";
            txtMensajes.ScrollBars = ScrollBars.Vertical;
            txtMensajes.Size = new Size(550, 150);
            txtMensajes.TabIndex = 19;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 530);
            Controls.Add(lblID);
            Controls.Add(txtId);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblCategoria);
            Controls.Add(txtCategoria);
            Controls.Add(lblCantidad);
            Controls.Add(txtCantidad);
            Controls.Add(lblPrecio);
            Controls.Add(txtPrecio);
            Controls.Add(btnAgregar);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnBuscar);
            Controls.Add(btnListar);
            Controls.Add(btnGuardar);
            Controls.Add(btnCargar);
            Controls.Add(btnReporte);
            Controls.Add(lstProductos);
            Controls.Add(txtMensajes);
            Name = "Form1";
            Text = "Sistema de Inventario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblID;
        private TextBox txtId;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCategoria;
        private TextBox txtCategoria;
        private Label lblCantidad;
        private TextBox txtCantidad;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnBuscar;
        private Button btnListar;
        private Button btnGuardar;
        private Button btnCargar;
        private Button btnReporte;
        private ListBox lstProductos;
        private TextBox txtMensajes;
    }
}