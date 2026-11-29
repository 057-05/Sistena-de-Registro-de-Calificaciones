namespace Sistena_de_Registro_de_Calificaciones
{
    partial class FrmPrincipal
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
            pnlHeader = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            pnlSidebar = new Panel();
            btnLimpiarTabla = new Button();
            btnEliminarFila = new Button();
            btnCargarFila = new Button();
            cmbFiltroEstado = new ComboBox();
            lblFiltroEstado = new Label();
            txtBuscarSidebar = new TextBox();
            lblBuscarSidebar = new Label();
            pnlDatos = new Panel();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            btnRegistrar = new Button();
            txtPeriodo4 = new TextBox();
            txtPeriodo3 = new TextBox();
            txtPeriodo2 = new TextBox();
            txtPeriodo1 = new TextBox();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            lblPeriodo4 = new Label();
            lblPeriodo3 = new Label();
            lblPeriodo2 = new Label();
            lblPeriodo1 = new Label();
            lblNombre = new Label();
            lblCodigo = new Label();
            pnlResultado = new Panel();
            lblMinimo = new Label();
            lblEstadoValor = new Label();
            lblEstadoTexto = new Label();
            lblPromedioValor = new Label();
            lblPromedioTexto = new Label();
            lblTituloResultado = new Label();
            pnlTabla = new Panel();
            dgvCalificaciones = new DataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colPeriodo1 = new DataGridViewTextBoxColumn();
            colPeriodo2 = new DataGridViewTextBoxColumn();
            colPeriodo3 = new DataGridViewTextBoxColumn();
            colPeriodo4 = new DataGridViewTextBoxColumn();
            colPromedio = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlDatos.SuspendLayout();
            pnlResultado.SuspendLayout();
            pnlTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCalificaciones).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(20, 43, 76);
            pnlHeader.Controls.Add(lblSubtitulo);
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(932, 75);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 214, 229);
            lblSubtitulo.Location = new Point(22, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(314, 23);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Registro escolar por períodos (Base 100)";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(510, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "SISTEMA DE REGISTRO DE CALIFICACIONES";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(30, 58, 95);
            pnlSidebar.Controls.Add(btnLimpiarTabla);
            pnlSidebar.Controls.Add(btnEliminarFila);
            pnlSidebar.Controls.Add(btnCargarFila);
            pnlSidebar.Controls.Add(cmbFiltroEstado);
            pnlSidebar.Controls.Add(lblFiltroEstado);
            pnlSidebar.Controls.Add(txtBuscarSidebar);
            pnlSidebar.Controls.Add(lblBuscarSidebar);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 75);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(180, 528);
            pnlSidebar.TabIndex = 1;
            // 
            // btnLimpiarTabla
            // 
            btnLimpiarTabla.Location = new Point(14, 232);
            btnLimpiarTabla.Name = "btnLimpiarTabla";
            btnLimpiarTabla.Size = new Size(152, 34);
            btnLimpiarTabla.TabIndex = 6;
            btnLimpiarTabla.Text = "Vaciar tabla";
            btnLimpiarTabla.UseVisualStyleBackColor = true;
            // 
            // btnEliminarFila
            // 
            btnEliminarFila.Location = new Point(14, 188);
            btnEliminarFila.Name = "btnEliminarFila";
            btnEliminarFila.Size = new Size(152, 34);
            btnEliminarFila.TabIndex = 5;
            btnEliminarFila.Text = "Eliminar fila";
            btnEliminarFila.UseVisualStyleBackColor = true;
            // 
            // btnCargarFila
            // 
            btnCargarFila.Location = new Point(14, 144);
            btnCargarFila.Name = "btnCargarFila";
            btnCargarFila.Size = new Size(152, 34);
            btnCargarFila.TabIndex = 4;
            btnCargarFila.Text = "Cargar en form.";
            btnCargarFila.UseVisualStyleBackColor = true;
            // 
            // cmbFiltroEstado
            // 
            cmbFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroEstado.FormattingEnabled = true;
            cmbFiltroEstado.Location = new Point(14, 96);
            cmbFiltroEstado.Name = "cmbFiltroEstado";
            cmbFiltroEstado.Size = new Size(152, 28);
            cmbFiltroEstado.TabIndex = 3;
            // 
            // lblFiltroEstado
            // 
            lblFiltroEstado.AutoSize = true;
            lblFiltroEstado.ForeColor = Color.White;
            lblFiltroEstado.Location = new Point(14, 74);
            lblFiltroEstado.Name = "lblFiltroEstado";
            lblFiltroEstado.Size = new Size(57, 20);
            lblFiltroEstado.TabIndex = 2;
            lblFiltroEstado.Text = "Estado:";
            // 
            // txtBuscarSidebar
            // 
            txtBuscarSidebar.Location = new Point(14, 38);
            txtBuscarSidebar.Name = "txtBuscarSidebar";
            txtBuscarSidebar.Size = new Size(152, 27);
            txtBuscarSidebar.TabIndex = 1;
            // 
            // lblBuscarSidebar
            // 
            lblBuscarSidebar.AutoSize = true;
            lblBuscarSidebar.ForeColor = Color.White;
            lblBuscarSidebar.Location = new Point(14, 16);
            lblBuscarSidebar.Name = "lblBuscarSidebar";
            lblBuscarSidebar.Size = new Size(55, 20);
            lblBuscarSidebar.TabIndex = 0;
            lblBuscarSidebar.Text = "Buscar:";
            // 
            // pnlDatos
            // 
            pnlDatos.BackColor = Color.FromArgb(248, 249, 250);
            pnlDatos.BorderStyle = BorderStyle.FixedSingle;
            pnlDatos.Controls.Add(btnLimpiar);
            pnlDatos.Controls.Add(btnCalcular);
            pnlDatos.Controls.Add(btnRegistrar);
            pnlDatos.Controls.Add(txtPeriodo4);
            pnlDatos.Controls.Add(txtPeriodo3);
            pnlDatos.Controls.Add(txtPeriodo2);
            pnlDatos.Controls.Add(txtPeriodo1);
            pnlDatos.Controls.Add(txtNombre);
            pnlDatos.Controls.Add(txtCodigo);
            pnlDatos.Controls.Add(lblPeriodo4);
            pnlDatos.Controls.Add(lblPeriodo3);
            pnlDatos.Controls.Add(lblPeriodo2);
            pnlDatos.Controls.Add(lblPeriodo1);
            pnlDatos.Controls.Add(lblNombre);
            pnlDatos.Controls.Add(lblCodigo);
            pnlDatos.Location = new Point(200, 95);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(460, 270);
            pnlDatos.TabIndex = 2;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(325, 215);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(105, 34);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += BtnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(160, 215);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(155, 34);
            btnCalcular.TabIndex = 13;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += BtnCalcular_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(20, 215);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(130, 34);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += BtnRegistrar_Click;
            // 
            // txtPeriodo4
            // 
            txtPeriodo4.Location = new Point(330, 153);
            txtPeriodo4.Name = "txtPeriodo4";
            txtPeriodo4.Size = new Size(100, 27);
            txtPeriodo4.TabIndex = 11;
            // 
            // txtPeriodo3
            // 
            txtPeriodo3.Location = new Point(110, 153);
            txtPeriodo3.Name = "txtPeriodo3";
            txtPeriodo3.Size = new Size(100, 27);
            txtPeriodo3.TabIndex = 9;
            // 
            // txtPeriodo2
            // 
            txtPeriodo2.Location = new Point(330, 109);
            txtPeriodo2.Name = "txtPeriodo2";
            txtPeriodo2.Size = new Size(100, 27);
            txtPeriodo2.TabIndex = 7;
            // 
            // txtPeriodo1
            // 
            txtPeriodo1.Location = new Point(110, 109);
            txtPeriodo1.Name = "txtPeriodo1";
            txtPeriodo1.Size = new Size(100, 27);
            txtPeriodo1.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(110, 62);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(320, 27);
            txtNombre.TabIndex = 3;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(110, 22);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(320, 27);
            txtCodigo.TabIndex = 1;
            // 
            // lblPeriodo4
            // 
            lblPeriodo4.AutoSize = true;
            lblPeriodo4.Location = new Point(240, 156);
            lblPeriodo4.Name = "lblPeriodo4";
            lblPeriodo4.Size = new Size(72, 20);
            lblPeriodo4.TabIndex = 10;
            lblPeriodo4.Text = "Período 4";
            // 
            // lblPeriodo3
            // 
            lblPeriodo3.AutoSize = true;
            lblPeriodo3.Location = new Point(20, 156);
            lblPeriodo3.Name = "lblPeriodo3";
            lblPeriodo3.Size = new Size(72, 20);
            lblPeriodo3.TabIndex = 8;
            lblPeriodo3.Text = "Período 3";
            // 
            // lblPeriodo2
            // 
            lblPeriodo2.AutoSize = true;
            lblPeriodo2.Location = new Point(240, 112);
            lblPeriodo2.Name = "lblPeriodo2";
            lblPeriodo2.Size = new Size(72, 20);
            lblPeriodo2.TabIndex = 6;
            lblPeriodo2.Text = "Período 2";
            // 
            // lblPeriodo1
            // 
            lblPeriodo1.AutoSize = true;
            lblPeriodo1.Location = new Point(20, 112);
            lblPeriodo1.Name = "lblPeriodo1";
            lblPeriodo1.Size = new Size(72, 20);
            lblPeriodo1.TabIndex = 4;
            lblPeriodo1.Text = "Período 1";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 65);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(20, 25);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(58, 20);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código";
            // 
            // pnlResultado
            // 
            pnlResultado.BackColor = Color.FromArgb(248, 249, 250);
            pnlResultado.BorderStyle = BorderStyle.FixedSingle;
            pnlResultado.Controls.Add(lblMinimo);
            pnlResultado.Controls.Add(lblEstadoValor);
            pnlResultado.Controls.Add(lblEstadoTexto);
            pnlResultado.Controls.Add(lblPromedioValor);
            pnlResultado.Controls.Add(lblPromedioTexto);
            pnlResultado.Controls.Add(lblTituloResultado);
            pnlResultado.Location = new Point(675, 95);
            pnlResultado.Name = "pnlResultado";
            pnlResultado.Size = new Size(245, 270);
            pnlResultado.TabIndex = 3;
            // 
            // lblMinimo
            // 
            lblMinimo.AutoSize = true;
            lblMinimo.ForeColor = Color.FromArgb(100, 116, 139);
            lblMinimo.Location = new Point(18, 225);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(167, 20);
            lblMinimo.TabIndex = 5;
            lblMinimo.Text = "Mínimo aprobatorio: 70";
            // 
            // lblEstadoValor
            // 
            lblEstadoValor.AutoSize = true;
            lblEstadoValor.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstadoValor.Location = new Point(115, 105);
            lblEstadoValor.Name = "lblEstadoValor";
            lblEstadoValor.Size = new Size(101, 25);
            lblEstadoValor.TabIndex = 4;
            lblEstadoValor.Text = "Pendiente";
            // 
            // lblEstadoTexto
            // 
            lblEstadoTexto.AutoSize = true;
            lblEstadoTexto.Location = new Point(18, 105);
            lblEstadoTexto.Name = "lblEstadoTexto";
            lblEstadoTexto.Size = new Size(57, 20);
            lblEstadoTexto.TabIndex = 3;
            lblEstadoTexto.Text = "Estado:";
            // 
            // lblPromedioValor
            // 
            lblPromedioValor.AutoSize = true;
            lblPromedioValor.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPromedioValor.Location = new Point(115, 65);
            lblPromedioValor.Name = "lblPromedioValor";
            lblPromedioValor.Size = new Size(23, 25);
            lblPromedioValor.TabIndex = 2;
            lblPromedioValor.Text = "0";
            // 
            // lblPromedioTexto
            // 
            lblPromedioTexto.AutoSize = true;
            lblPromedioTexto.Location = new Point(18, 65);
            lblPromedioTexto.Name = "lblPromedioTexto";
            lblPromedioTexto.Size = new Size(77, 20);
            lblPromedioTexto.TabIndex = 1;
            lblPromedioTexto.Text = "Promedio:";
            // 
            // lblTituloResultado
            // 
            lblTituloResultado.AutoSize = true;
            lblTituloResultado.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloResultado.Location = new Point(18, 18);
            lblTituloResultado.Name = "lblTituloResultado";
            lblTituloResultado.Size = new Size(199, 25);
            lblTituloResultado.TabIndex = 0;
            lblTituloResultado.Text = "Resultado académico";
            // 
            // pnlTabla
            // 
            pnlTabla.BackColor = Color.FromArgb(248, 249, 250);
            pnlTabla.BorderStyle = BorderStyle.FixedSingle;
            pnlTabla.Controls.Add(dgvCalificaciones);
            pnlTabla.Location = new Point(200, 380);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.Size = new Size(720, 215);
            pnlTabla.TabIndex = 4;
            // 
            // dgvCalificaciones
            // 
            dgvCalificaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalificaciones.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colNombre, colPeriodo1, colPeriodo2, colPeriodo3, colPeriodo4, colPromedio, colEstado });
            dgvCalificaciones.Location = new Point(10, 10);
            dgvCalificaciones.Name = "dgvCalificaciones";
            dgvCalificaciones.RowHeadersWidth = 51;
            dgvCalificaciones.Size = new Size(698, 193);
            dgvCalificaciones.TabIndex = 0;
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "Código";
            colCodigo.MinimumWidth = 6;
            colCodigo.Name = "colCodigo";
            colCodigo.Width = 90;
            // 
            // colNombre
            // 
            colNombre.HeaderText = "Nombre";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.Width = 160;
            // 
            // colPeriodo1
            // 
            colPeriodo1.HeaderText = "P1";
            colPeriodo1.MinimumWidth = 6;
            colPeriodo1.Name = "colPeriodo1";
            colPeriodo1.Width = 60;
            // 
            // colPeriodo2
            // 
            colPeriodo2.HeaderText = "P2";
            colPeriodo2.MinimumWidth = 6;
            colPeriodo2.Name = "colPeriodo2";
            colPeriodo2.Width = 60;
            // 
            // colPeriodo3
            // 
            colPeriodo3.HeaderText = "P3";
            colPeriodo3.MinimumWidth = 6;
            colPeriodo3.Name = "colPeriodo3";
            colPeriodo3.Width = 60;
            // 
            // colPeriodo4
            // 
            colPeriodo4.HeaderText = "P4";
            colPeriodo4.MinimumWidth = 6;
            colPeriodo4.Name = "colPeriodo4";
            colPeriodo4.Width = 60;
            // 
            // colPromedio
            // 
            colPromedio.HeaderText = "Promedio";
            colPromedio.MinimumWidth = 6;
            colPromedio.Name = "colPromedio";
            colPromedio.Width = 90;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.MinimumWidth = 6;
            colEstado.Name = "colEstado";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 603);
            Controls.Add(pnlTabla);
            Controls.Add(pnlResultado);
            Controls.Add(pnlDatos);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Registro de Calificaciones";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlDatos.ResumeLayout(false);
            pnlDatos.PerformLayout();
            pnlResultado.ResumeLayout(false);
            pnlResultado.PerformLayout();
            pnlTabla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCalificaciones).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel pnlDatos;
        private Panel pnlResultado;
        private Panel pnlTabla;
        private Label lblPeriodo4;
        private Label lblPeriodo3;
        private Label lblPeriodo2;
        private Label lblPeriodo1;
        private Label lblNombre;
        private Label lblCodigo;
        private TextBox txtPeriodo4;
        private TextBox txtPeriodo3;
        private TextBox txtPeriodo2;
        private TextBox txtPeriodo1;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private Button btnLimpiar;
        private Button btnCalcular;
        private Button btnRegistrar;
        private Label lblPromedioTexto;
        private Label lblTituloResultado;
        private Label lblEstadoTexto;
        private Label lblPromedioValor;
        private Label lblMinimo;
        private Label lblEstadoValor;
        private DataGridView dgvCalificaciones;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colPeriodo1;
        private DataGridViewTextBoxColumn colPeriodo2;
        private DataGridViewTextBoxColumn colPeriodo3;
        private DataGridViewTextBoxColumn colPeriodo4;
        private DataGridViewTextBoxColumn colPromedio;
        private DataGridViewTextBoxColumn colEstado;
        private Label lblBuscarSidebar;
        private Label lblFiltroEstado;
        private TextBox txtBuscarSidebar;
        private ComboBox cmbFiltroEstado;
        private Button btnLimpiarTabla;
        private Button btnEliminarFila;
        private Button btnCargarFila;
    }
}