namespace SumajPacha.Presentacion
{
    partial class FrmAdministracion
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabAdministracion = new System.Windows.Forms.TabControl();
            this.tabUsuarios = new System.Windows.Forms.TabPage();
            this.lblUsuarios = new System.Windows.Forms.Label();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.colUsuariosNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsuariosRol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsuariosDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsuariosEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnNuevoUsuario = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnDesactivar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.tabCatalogos = new System.Windows.Forms.TabPage();
            this.lblNuevoCultivo = new System.Windows.Forms.Label();
            this.lblNombreCultivo = new System.Windows.Forms.Label();
            this.txtNombreCultivo = new System.Windows.Forms.TextBox();
            this.lblDiasCosecha = new System.Windows.Forms.Label();
            this.numDiasCosecha = new System.Windows.Forms.NumericUpDown();
            this.lblPrecioRef = new System.Windows.Forms.Label();
            this.numPrecioRef = new System.Windows.Forms.NumericUpDown();
            this.btnAgregarCultivo = new System.Windows.Forms.Button();
            this.btnCancelarCultivo = new System.Windows.Forms.Button();
            this.tabAnulados = new System.Windows.Forms.TabPage();
            this.lblAnulados = new System.Windows.Forms.Label();
            this.dgvAnulados = new System.Windows.Forms.DataGridView();
            this.colAnuladosTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAnuladosFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAnuladosParcela = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAnuladosAnuladoPor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblNotaAnulados = new System.Windows.Forms.Label();
            this.pnlCatalogos = new System.Windows.Forms.Panel();
            this.lblCatalogos = new System.Windows.Forms.Label();
            this.lblCultivos = new System.Windows.Forms.Label();
            this.dgvCultivos = new System.Windows.Forms.DataGridView();
            this.colCultivosCultivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCultivosDias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCultivosPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCultivosEditar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblInsumos = new System.Windows.Forms.Label();
            this.lstInsumos = new System.Windows.Forms.ListBox();
            this.lblComunidades = new System.Windows.Forms.Label();
            this.lblComunidad = new System.Windows.Forms.Label();
            this.btnIrEntregas = new System.Windows.Forms.Button();
            this.tabAdministracion.SuspendLayout();
            this.tabUsuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.tabCatalogos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiasCosecha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecioRef)).BeginInit();
            this.tabAnulados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnulados)).BeginInit();
            this.pnlCatalogos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCultivos)).BeginInit();
            this.SuspendLayout();
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(220)))), ((int)(((byte)(180)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(220)))), ((int)(((byte)(180)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            // 
            // tabAdministracion
            // 
            this.tabAdministracion.Controls.Add(this.tabUsuarios);
            this.tabAdministracion.Controls.Add(this.tabCatalogos);
            this.tabAdministracion.Controls.Add(this.tabAnulados);
            this.tabAdministracion.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabAdministracion.Location = new System.Drawing.Point(20, 14);
            this.tabAdministracion.Name = "tabAdministracion";
            this.tabAdministracion.SelectedIndex = 0;
            this.tabAdministracion.Size = new System.Drawing.Size(960, 530);
            this.tabAdministracion.TabIndex = 0;
            this.tabAdministracion.SelectedIndexChanged += new System.EventHandler(this.tabAdministracion_SelectedIndexChanged);
            // 
            // tabUsuarios
            // 
            this.tabUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.tabUsuarios.Controls.Add(this.btnEliminar);
            this.tabUsuarios.Controls.Add(this.btnDesactivar);
            this.tabUsuarios.Controls.Add(this.btnEditar);
            this.tabUsuarios.Controls.Add(this.btnNuevoUsuario);
            this.tabUsuarios.Controls.Add(this.dgvUsuarios);
            this.tabUsuarios.Controls.Add(this.lblUsuarios);
            this.tabUsuarios.Location = new System.Drawing.Point(4, 26);
            this.tabUsuarios.Name = "tabUsuarios";
            this.tabUsuarios.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsuarios.Size = new System.Drawing.Size(952, 500);
            this.tabUsuarios.TabIndex = 0;
            this.tabUsuarios.Text = "Usuarios";
            this.tabUsuarios.UseVisualStyleBackColor = false;
            // 
            // lblUsuarios
            // 
            this.lblUsuarios.AutoSize = true;
            this.lblUsuarios.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            this.lblUsuarios.Location = new System.Drawing.Point(14, 14);
            this.lblUsuarios.Name = "lblUsuarios";
            this.lblUsuarios.Size = new System.Drawing.Size(153, 19);
            this.lblUsuarios.TabIndex = 0;
            this.lblUsuarios.Text = "Usuarios registrados";
            // 
            // dgvUsuarios
            // 
            this.dgvUsuarios.AllowUserToAddRows = false;
            this.dgvUsuarios.AllowUserToDeleteRows = false;
            this.dgvUsuarios.AllowUserToResizeRows = false;
            this.dgvUsuarios.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUsuarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsuarios.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsuarios.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvUsuarios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUsuarios.ColumnHeadersHeight = 34;
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsuarios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUsuariosNombre,
            this.colUsuariosRol,
            this.colUsuariosDescripcion,
            this.colUsuariosEstado});
            this.dgvUsuarios.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvUsuarios.EnableHeadersVisualStyles = false;
            this.dgvUsuarios.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(210)))));
            this.dgvUsuarios.Location = new System.Drawing.Point(14, 44);
            this.dgvUsuarios.MultiSelect = false;
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.ReadOnly = true;
            this.dgvUsuarios.RowHeadersVisible = false;
            this.dgvUsuarios.RowTemplate.Height = 30;
            this.dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsuarios.Size = new System.Drawing.Size(920, 360);
            this.dgvUsuarios.TabIndex = 1;
            this.dgvUsuarios.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsuarios_CellDoubleClick);
            this.dgvUsuarios.SelectionChanged += new System.EventHandler(this.dgvUsuarios_SelectionChanged);
            // 
            // colUsuariosNombre
            // 
            this.colUsuariosNombre.FillWeight = 150F;
            this.colUsuariosNombre.HeaderText = "Nombre";
            this.colUsuariosNombre.MinimumWidth = 6;
            this.colUsuariosNombre.Name = "colUsuariosNombre";
            // 
            // colUsuariosRol
            // 
            this.colUsuariosRol.FillWeight = 95F;
            this.colUsuariosRol.HeaderText = "Rol";
            this.colUsuariosRol.MinimumWidth = 6;
            this.colUsuariosRol.Name = "colUsuariosRol";
            // 
            // colUsuariosDescripcion
            // 
            this.colUsuariosDescripcion.FillWeight = 160F;
            this.colUsuariosDescripcion.HeaderText = "Descripción";
            this.colUsuariosDescripcion.MinimumWidth = 6;
            this.colUsuariosDescripcion.Name = "colUsuariosDescripcion";
            // 
            // colUsuariosEstado
            // 
            this.colUsuariosEstado.FillWeight = 75F;
            this.colUsuariosEstado.HeaderText = "Estado";
            this.colUsuariosEstado.MinimumWidth = 6;
            this.colUsuariosEstado.Name = "colUsuariosEstado";
            // 
            // btnNuevoUsuario
            // 
            this.btnNuevoUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnNuevoUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevoUsuario.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnNuevoUsuario.FlatAppearance.BorderSize = 0;
            this.btnNuevoUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoUsuario.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNuevoUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNuevoUsuario.Location = new System.Drawing.Point(14, 420);
            this.btnNuevoUsuario.Name = "btnNuevoUsuario";
            this.btnNuevoUsuario.Size = new System.Drawing.Size(176, 40);
            this.btnNuevoUsuario.TabIndex = 2;
            this.btnNuevoUsuario.Text = "Nuevo usuario";
            this.btnNuevoUsuario.UseVisualStyleBackColor = false;
            this.btnNuevoUsuario.Click += new System.EventHandler(this.btnNuevoUsuario_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnEditar.Location = new System.Drawing.Point(206, 420);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(176, 40);
            this.btnEditar.TabIndex = 3;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnDesactivar
            // 
            this.btnDesactivar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnDesactivar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDesactivar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnDesactivar.FlatAppearance.BorderSize = 0;
            this.btnDesactivar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDesactivar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDesactivar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDesactivar.Location = new System.Drawing.Point(398, 420);
            this.btnDesactivar.Name = "btnDesactivar";
            this.btnDesactivar.Size = new System.Drawing.Size(176, 40);
            this.btnDesactivar.TabIndex = 4;
            this.btnDesactivar.Text = "Desactivar";
            this.btnDesactivar.UseVisualStyleBackColor = false;
            this.btnDesactivar.Click += new System.EventHandler(this.btnDesactivar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(42)))), ((int)(((byte)(25)))));
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(42)))), ((int)(((byte)(25)))));
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnEliminar.Location = new System.Drawing.Point(590, 420);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(176, 40);
            this.btnEliminar.TabIndex = 5;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // tabCatalogos
            // 
            this.tabCatalogos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.tabCatalogos.Controls.Add(this.pnlCatalogos);
            this.tabCatalogos.Controls.Add(this.btnCancelarCultivo);
            this.tabCatalogos.Controls.Add(this.btnAgregarCultivo);
            this.tabCatalogos.Controls.Add(this.numPrecioRef);
            this.tabCatalogos.Controls.Add(this.lblPrecioRef);
            this.tabCatalogos.Controls.Add(this.numDiasCosecha);
            this.tabCatalogos.Controls.Add(this.lblDiasCosecha);
            this.tabCatalogos.Controls.Add(this.txtNombreCultivo);
            this.tabCatalogos.Controls.Add(this.lblNombreCultivo);
            this.tabCatalogos.Controls.Add(this.lblNuevoCultivo);
            this.tabCatalogos.Location = new System.Drawing.Point(4, 26);
            this.tabCatalogos.Name = "tabCatalogos";
            this.tabCatalogos.Padding = new System.Windows.Forms.Padding(3);
            this.tabCatalogos.Size = new System.Drawing.Size(952, 500);
            this.tabCatalogos.TabIndex = 1;
            this.tabCatalogos.Text = "Catálogos";
            this.tabCatalogos.UseVisualStyleBackColor = false;
            // 
            // lblNuevoCultivo
            // 
            this.lblNuevoCultivo.AutoSize = true;
            this.lblNuevoCultivo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNuevoCultivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            this.lblNuevoCultivo.Location = new System.Drawing.Point(14, 14);
            this.lblNuevoCultivo.Name = "lblNuevoCultivo";
            this.lblNuevoCultivo.TabIndex = 0;
            this.lblNuevoCultivo.Text = "Agregar cultivo al catálogo";
            // 
            // lblNombreCultivo
            // 
            this.lblNombreCultivo.AutoSize = true;
            this.lblNombreCultivo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCultivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.lblNombreCultivo.Location = new System.Drawing.Point(16, 58);
            this.lblNombreCultivo.Name = "lblNombreCultivo";
            this.lblNombreCultivo.TabIndex = 1;
            this.lblNombreCultivo.Text = "Cultivo";
            // 
            // txtNombreCultivo
            // 
            this.txtNombreCultivo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombreCultivo.Location = new System.Drawing.Point(180, 54);
            this.txtNombreCultivo.MaxLength = 50;
            this.txtNombreCultivo.Name = "txtNombreCultivo";
            this.txtNombreCultivo.Size = new System.Drawing.Size(220, 27);
            this.txtNombreCultivo.TabIndex = 2;
            this.txtNombreCultivo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNombreCultivo_KeyPress);
            // 
            // lblDiasCosecha
            // 
            this.lblDiasCosecha.AutoSize = true;
            this.lblDiasCosecha.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiasCosecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.lblDiasCosecha.Location = new System.Drawing.Point(16, 100);
            this.lblDiasCosecha.Name = "lblDiasCosecha";
            this.lblDiasCosecha.TabIndex = 3;
            this.lblDiasCosecha.Text = "Días a cosecha";
            // 
            // numDiasCosecha
            // 
            this.numDiasCosecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numDiasCosecha.Location = new System.Drawing.Point(180, 96);
            this.numDiasCosecha.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numDiasCosecha.Name = "numDiasCosecha";
            this.numDiasCosecha.Size = new System.Drawing.Size(120, 25);
            this.numDiasCosecha.TabIndex = 4;
            this.numDiasCosecha.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPrecioRef
            // 
            this.lblPrecioRef.AutoSize = true;
            this.lblPrecioRef.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioRef.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.lblPrecioRef.Location = new System.Drawing.Point(16, 142);
            this.lblPrecioRef.Name = "lblPrecioRef";
            this.lblPrecioRef.TabIndex = 5;
            this.lblPrecioRef.Text = "Precio ref. (Bs/kg)";
            // 
            // numPrecioRef
            // 
            this.numPrecioRef.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPrecioRef.DecimalPlaces = 2;
            this.numPrecioRef.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numPrecioRef.Location = new System.Drawing.Point(180, 138);
            this.numPrecioRef.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numPrecioRef.Name = "numPrecioRef";
            this.numPrecioRef.Size = new System.Drawing.Size(120, 25);
            this.numPrecioRef.TabIndex = 6;
            this.numPrecioRef.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnAgregarCultivo
            // 
            this.btnAgregarCultivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnAgregarCultivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarCultivo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnAgregarCultivo.FlatAppearance.BorderSize = 0;
            this.btnAgregarCultivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarCultivo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarCultivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAgregarCultivo.Location = new System.Drawing.Point(180, 184);
            this.btnAgregarCultivo.Name = "btnAgregarCultivo";
            this.btnAgregarCultivo.Size = new System.Drawing.Size(120, 36);
            this.btnAgregarCultivo.TabIndex = 7;
            this.btnAgregarCultivo.Text = "Agregar";
            this.btnAgregarCultivo.UseVisualStyleBackColor = false;
            this.btnAgregarCultivo.Click += new System.EventHandler(this.btnAgregarCultivo_Click);
            // 
            // btnCancelarCultivo
            // 
            this.btnCancelarCultivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCancelarCultivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelarCultivo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(190)))));
            this.btnCancelarCultivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarCultivo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelarCultivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.btnCancelarCultivo.Location = new System.Drawing.Point(310, 184);
            this.btnCancelarCultivo.Name = "btnCancelarCultivo";
            this.btnCancelarCultivo.Size = new System.Drawing.Size(110, 36);
            this.btnCancelarCultivo.TabIndex = 8;
            this.btnCancelarCultivo.Text = "Cancelar";
            this.btnCancelarCultivo.UseVisualStyleBackColor = false;
            this.btnCancelarCultivo.Visible = false;
            this.btnCancelarCultivo.Click += new System.EventHandler(this.btnCancelarCultivo_Click);
            // 
            // tabAnulados
            // 
            this.tabAnulados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.tabAnulados.Controls.Add(this.btnIrEntregas);
            this.tabAnulados.Controls.Add(this.lblNotaAnulados);
            this.tabAnulados.Controls.Add(this.dgvAnulados);
            this.tabAnulados.Controls.Add(this.lblAnulados);
            this.tabAnulados.Location = new System.Drawing.Point(4, 26);
            this.tabAnulados.Name = "tabAnulados";
            this.tabAnulados.Padding = new System.Windows.Forms.Padding(3);
            this.tabAnulados.Size = new System.Drawing.Size(952, 500);
            this.tabAnulados.TabIndex = 2;
            this.tabAnulados.Text = "Registros anulados";
            this.tabAnulados.UseVisualStyleBackColor = false;
            // 
            // lblAnulados
            // 
            this.lblAnulados.AutoSize = true;
            this.lblAnulados.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnulados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            this.lblAnulados.Location = new System.Drawing.Point(14, 14);
            this.lblAnulados.Name = "lblAnulados";
            this.lblAnulados.TabIndex = 0;
            this.lblAnulados.Text = "Entregas anuladas";
            // 
            // dgvAnulados
            // 
            this.dgvAnulados.AllowUserToAddRows = false;
            this.dgvAnulados.AllowUserToDeleteRows = false;
            this.dgvAnulados.AllowUserToResizeRows = false;
            this.dgvAnulados.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvAnulados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAnulados.BackgroundColor = System.Drawing.Color.White;
            this.dgvAnulados.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvAnulados.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvAnulados.ColumnHeadersHeight = 34;
            this.dgvAnulados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAnulados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAnuladosTipo,
            this.colAnuladosFecha,
            this.colAnuladosParcela,
            this.colAnuladosAnuladoPor});
            this.dgvAnulados.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvAnulados.EnableHeadersVisualStyles = false;
            this.dgvAnulados.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(210)))));
            this.dgvAnulados.Location = new System.Drawing.Point(14, 44);
            this.dgvAnulados.MultiSelect = false;
            this.dgvAnulados.Name = "dgvAnulados";
            this.dgvAnulados.ReadOnly = true;
            this.dgvAnulados.RowHeadersVisible = false;
            this.dgvAnulados.RowTemplate.Height = 30;
            this.dgvAnulados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAnulados.Size = new System.Drawing.Size(920, 360);
            this.dgvAnulados.TabIndex = 1;
            // 
            // colAnuladosTipo
            // 
            this.colAnuladosTipo.FillWeight = 80F;
            this.colAnuladosTipo.HeaderText = "Tipo";
            this.colAnuladosTipo.MinimumWidth = 6;
            this.colAnuladosTipo.Name = "colAnuladosTipo";
            // 
            // colAnuladosFecha
            // 
            this.colAnuladosFecha.FillWeight = 90F;
            this.colAnuladosFecha.HeaderText = "Fecha";
            this.colAnuladosFecha.MinimumWidth = 6;
            this.colAnuladosFecha.Name = "colAnuladosFecha";
            // 
            // colAnuladosParcela
            // 
            this.colAnuladosParcela.FillWeight = 150F;
            this.colAnuladosParcela.HeaderText = "Parcela";
            this.colAnuladosParcela.MinimumWidth = 6;
            this.colAnuladosParcela.Name = "colAnuladosParcela";
            // 
            // colAnuladosAnuladoPor
            // 
            this.colAnuladosAnuladoPor.FillWeight = 120F;
            this.colAnuladosAnuladoPor.HeaderText = "Anulado por";
            this.colAnuladosAnuladoPor.MinimumWidth = 6;
            this.colAnuladosAnuladoPor.Name = "colAnuladosAnuladoPor";
            // 
            // lblNotaAnulados
            // 
            this.lblNotaAnulados.AutoSize = true;
            this.lblNotaAnulados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotaAnulados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblNotaAnulados.Location = new System.Drawing.Point(14, 416);
            this.lblNotaAnulados.Name = "lblNotaAnulados";
            this.lblNotaAnulados.TabIndex = 2;
            this.lblNotaAnulados.Text = "Las entregas anuladas no se borran: quedan como respaldo. Se anulan y se restauran en Entregas, en el Historial de entregas.";
            // 
            // btnIrEntregas
            // 
            this.btnIrEntregas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnIrEntregas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIrEntregas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(112)))), ((int)(((byte)(45)))));
            this.btnIrEntregas.FlatAppearance.BorderSize = 0;
            this.btnIrEntregas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIrEntregas.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIrEntregas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnIrEntregas.Location = new System.Drawing.Point(14, 444);
            this.btnIrEntregas.Name = "btnIrEntregas";
            this.btnIrEntregas.Size = new System.Drawing.Size(176, 40);
            this.btnIrEntregas.TabIndex = 3;
            this.btnIrEntregas.Text = "Ir a Entregas";
            this.btnIrEntregas.UseVisualStyleBackColor = false;
            this.btnIrEntregas.Click += new System.EventHandler(this.btnIrEntregas_Click);
            // 
            // pnlCatalogos
            // 
            this.pnlCatalogos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCatalogos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCatalogos.Controls.Add(this.lblComunidad);
            this.pnlCatalogos.Controls.Add(this.lblComunidades);
            this.pnlCatalogos.Controls.Add(this.lstInsumos);
            this.pnlCatalogos.Controls.Add(this.lblInsumos);
            this.pnlCatalogos.Controls.Add(this.dgvCultivos);
            this.pnlCatalogos.Controls.Add(this.lblCultivos);
            this.pnlCatalogos.Controls.Add(this.lblCatalogos);
            this.pnlCatalogos.Location = new System.Drawing.Point(460, 14);
            this.pnlCatalogos.Name = "pnlCatalogos";
            this.pnlCatalogos.Size = new System.Drawing.Size(476, 470);
            this.pnlCatalogos.TabIndex = 1;
            // 
            // lblCatalogos
            // 
            this.lblCatalogos.AutoSize = true;
            this.lblCatalogos.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCatalogos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(115)))), ((int)(((byte)(50)))));
            this.lblCatalogos.Location = new System.Drawing.Point(14, 10);
            this.lblCatalogos.Name = "lblCatalogos";
            this.lblCatalogos.Size = new System.Drawing.Size(96, 25);
            this.lblCatalogos.TabIndex = 0;
            this.lblCatalogos.Text = "Catálogos";
            // 
            // lblCultivos
            // 
            this.lblCultivos.AutoSize = true;
            this.lblCultivos.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCultivos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.lblCultivos.Location = new System.Drawing.Point(16, 50);
            this.lblCultivos.Name = "lblCultivos";
            this.lblCultivos.Size = new System.Drawing.Size(56, 18);
            this.lblCultivos.TabIndex = 1;
            this.lblCultivos.Text = "Cultivos";
            // 
            // dgvCultivos
            // 
            this.dgvCultivos.AllowUserToAddRows = false;
            this.dgvCultivos.AllowUserToDeleteRows = false;
            this.dgvCultivos.AllowUserToResizeRows = false;
            this.dgvCultivos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvCultivos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCultivos.BackgroundColor = System.Drawing.Color.White;
            this.dgvCultivos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvCultivos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvCultivos.ColumnHeadersHeight = 34;
            this.dgvCultivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCultivos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCultivosCultivo,
            this.colCultivosDias,
            this.colCultivosPrecio,
            this.colCultivosEditar});
            this.dgvCultivos.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvCultivos.EnableHeadersVisualStyles = false;
            this.dgvCultivos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(210)))));
            this.dgvCultivos.Location = new System.Drawing.Point(14, 74);
            this.dgvCultivos.MultiSelect = false;
            this.dgvCultivos.Name = "dgvCultivos";
            this.dgvCultivos.ReadOnly = true;
            this.dgvCultivos.RowHeadersVisible = false;
            this.dgvCultivos.RowTemplate.Height = 28;
            this.dgvCultivos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCultivos.Size = new System.Drawing.Size(446, 190);
            this.dgvCultivos.TabIndex = 2;
            this.dgvCultivos.TabStop = false;
            this.dgvCultivos.SelectionChanged += new System.EventHandler(this.dgvCultivos_SelectionChanged);
            this.dgvCultivos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCultivos_CellContentClick);
            // 
            // colCultivosCultivo
            // 
            this.colCultivosCultivo.FillWeight = 100F;
            this.colCultivosCultivo.HeaderText = "Cultivo";
            this.colCultivosCultivo.MinimumWidth = 6;
            this.colCultivosCultivo.Name = "colCultivosCultivo";
            // 
            // colCultivosDias
            // 
            this.colCultivosDias.FillWeight = 110F;
            this.colCultivosDias.HeaderText = "Días a cosecha";
            this.colCultivosDias.MinimumWidth = 6;
            this.colCultivosDias.Name = "colCultivosDias";
            // 
            // colCultivosPrecio
            // 
            this.colCultivosPrecio.FillWeight = 110F;
            this.colCultivosPrecio.HeaderText = "Precio (Bs/kg)";
            this.colCultivosPrecio.MinimumWidth = 6;
            this.colCultivosPrecio.Name = "colCultivosPrecio";
            // 
            // colCultivosEditar
            // 
            this.colCultivosEditar.FillWeight = 70F;
            this.colCultivosEditar.HeaderText = "";
            this.colCultivosEditar.MinimumWidth = 6;
            this.colCultivosEditar.Name = "colCultivosEditar";
            this.colCultivosEditar.Text = "Editar";
            this.colCultivosEditar.UseColumnTextForButtonValue = true;
            // 
            // lblInsumos
            // 
            this.lblInsumos.AutoSize = true;
            this.lblInsumos.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInsumos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.lblInsumos.Location = new System.Drawing.Point(16, 276);
            this.lblInsumos.Name = "lblInsumos";
            this.lblInsumos.Size = new System.Drawing.Size(58, 18);
            this.lblInsumos.TabIndex = 3;
            this.lblInsumos.Text = "Insumos";
            // 
            // lstInsumos
            // 
            this.lstInsumos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstInsumos.FormattingEnabled = true;
            this.lstInsumos.ItemHeight = 20;
            this.lstInsumos.Location = new System.Drawing.Point(14, 300);
            this.lstInsumos.Name = "lstInsumos";
            this.lstInsumos.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstInsumos.Size = new System.Drawing.Size(446, 80);
            this.lstInsumos.TabIndex = 4;
            this.lstInsumos.TabStop = false;
            // 
            // lblComunidades
            // 
            this.lblComunidades.AutoSize = true;
            this.lblComunidades.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComunidades.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.lblComunidades.Location = new System.Drawing.Point(16, 392);
            this.lblComunidades.Name = "lblComunidades";
            this.lblComunidades.Size = new System.Drawing.Size(78, 18);
            this.lblComunidades.TabIndex = 5;
            this.lblComunidades.Text = "Comunidad";
            // 
            // lblComunidad
            // 
            this.lblComunidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComunidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.lblComunidad.Location = new System.Drawing.Point(16, 416);
            this.lblComunidad.Name = "lblComunidad";
            this.lblComunidad.Size = new System.Drawing.Size(444, 24);
            this.lblComunidad.TabIndex = 6;
            this.lblComunidad.Text = "Melga";
            this.lblComunidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmAdministracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(1000, 560);
            this.Controls.Add(this.tabAdministracion);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAdministracion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Huertos Sumaj Pacha - Administración";
            this.Load += new System.EventHandler(this.FrmAdministracion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCultivos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnulados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecioRef)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiasCosecha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.tabAdministracion.ResumeLayout(false);
            this.tabUsuarios.ResumeLayout(false);
            this.tabUsuarios.PerformLayout();
            this.tabCatalogos.ResumeLayout(false);
            this.tabCatalogos.PerformLayout();
            this.tabAnulados.ResumeLayout(false);
            this.tabAnulados.PerformLayout();
            this.pnlCatalogos.ResumeLayout(false);
            this.pnlCatalogos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabAdministracion;
        private System.Windows.Forms.TabPage tabUsuarios;
        private System.Windows.Forms.Label lblUsuarios;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuariosNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuariosRol;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuariosDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuariosEstado;
        private System.Windows.Forms.Button btnNuevoUsuario;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnDesactivar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TabPage tabCatalogos;
        private System.Windows.Forms.Label lblNuevoCultivo;
        private System.Windows.Forms.Label lblNombreCultivo;
        private System.Windows.Forms.TextBox txtNombreCultivo;
        private System.Windows.Forms.Label lblDiasCosecha;
        private System.Windows.Forms.NumericUpDown numDiasCosecha;
        private System.Windows.Forms.Label lblPrecioRef;
        private System.Windows.Forms.NumericUpDown numPrecioRef;
        private System.Windows.Forms.Button btnAgregarCultivo;
        private System.Windows.Forms.Button btnCancelarCultivo;
        private System.Windows.Forms.TabPage tabAnulados;
        private System.Windows.Forms.Label lblAnulados;
        private System.Windows.Forms.DataGridView dgvAnulados;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnuladosTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnuladosFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnuladosParcela;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnuladosAnuladoPor;
        private System.Windows.Forms.Label lblNotaAnulados;
        private System.Windows.Forms.Panel pnlCatalogos;
        private System.Windows.Forms.Label lblCatalogos;
        private System.Windows.Forms.Label lblCultivos;
        private System.Windows.Forms.DataGridView dgvCultivos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCultivosCultivo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCultivosDias;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCultivosPrecio;
        private System.Windows.Forms.DataGridViewButtonColumn colCultivosEditar;
        private System.Windows.Forms.Label lblInsumos;
        private System.Windows.Forms.ListBox lstInsumos;
        private System.Windows.Forms.Label lblComunidades;
        private System.Windows.Forms.Label lblComunidad;
        private System.Windows.Forms.Button btnIrEntregas;
    }
}
