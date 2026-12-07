namespace SumajPacha.Presentacion
{
    partial class FrmPrincipal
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            ssEstado = new StatusStrip();
            tslConexion = new ToolStripStatusLabel();
            tslEspacio = new ToolStripStatusLabel();
            tslUsuario = new ToolStripStatusLabel();
            pnlMenu = new Panel();
            pnlUsuario = new Panel();
            lblRolUsuario = new Label();
            lblNombreUsuario = new Label();
            lblIniciales = new Label();
            btnCerrarSesion = new Button();
            btnReportes = new Button();
            btnVisitas = new Button();
            btnEntregas = new Button();
            btnFamilias = new Button();
            lblSeguimiento = new Label();
            btnAdministracion = new Button();
            btnInicio = new Button();
            lblSubtitulo = new Label();
            lblSistema = new Label();
            picLogoMenu = new PictureBox();
            pnlContenido = new Panel();
            pnlInicio = new Panel();
            lblSaludo = new Label();
            lblFecha = new Label();
            pnlInd1 = new Panel();
            lblValorInd1 = new Label();
            lblTituloInd1 = new Label();
            pnlInd2 = new Panel();
            lblValorInd2 = new Label();
            lblTituloInd2 = new Label();
            pnlBarraFondo = new Panel();
            pnlMarca81 = new Panel();
            pnlBarraRelleno = new Panel();
            pnlInd3 = new Panel();
            lblUnidadInd3 = new Label();
            lblValorInd3 = new Label();
            lblTituloInd3 = new Label();
            pnlInd4 = new Panel();
            lblUnidadInd4 = new Label();
            lblValorInd4 = new Label();
            lblTituloInd4 = new Label();
            lblProximas = new Label();
            pnlAlerta = new Panel();
            lblAlerta = new Label();
            dgvProximasVisitas = new DataGridView();
            colProximasVisitasFamilia = new DataGridViewTextBoxColumn();
            colProximasVisitasParcela = new DataGridViewTextBoxColumn();
            colProximasVisitasFecha = new DataGridViewTextBoxColumn();
            ssEstado.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlUsuario.SuspendLayout();
            ((ISupportInitialize)picLogoMenu).BeginInit();
            pnlContenido.SuspendLayout();
            pnlInicio.SuspendLayout();
            pnlInd1.SuspendLayout();
            pnlInd2.SuspendLayout();
            pnlBarraFondo.SuspendLayout();
            pnlInd3.SuspendLayout();
            pnlInd4.SuspendLayout();
            pnlAlerta.SuspendLayout();
            ((ISupportInitialize)dgvProximasVisitas).BeginInit();
            SuspendLayout();
            // 
            // ssEstado
            // 
            ssEstado.BackColor = Color.FromArgb(233, 236, 222);
            ssEstado.Items.AddRange(new ToolStripItem[] { tslConexion, tslEspacio, tslUsuario });
            ssEstado.Location = new Point(0, 578);
            ssEstado.Name = "ssEstado";
            ssEstado.Size = new Size(1200, 22);
            ssEstado.TabIndex = 0;
            ssEstado.Text = "ssEstado";
            // 
            // tslConexion
            // 
            tslConexion.Name = "tslConexion";
            tslConexion.Size = new Size(292, 17);
            tslConexion.Text = "Conectado a SQL Server • Último respaldo: 18/11/2026";
            // 
            // tslEspacio
            // 
            tslEspacio.Name = "tslEspacio";
            tslEspacio.Size = new Size(719, 17);
            tslEspacio.Spring = true;
            // 
            // tslUsuario
            // 
            tslUsuario.Name = "tslUsuario";
            tslUsuario.Size = new Size(174, 17);
            tslUsuario.Text = "Usuario: admin (Administrador)";
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(70, 112, 45);
            pnlMenu.Controls.Add(pnlUsuario);
            pnlMenu.Controls.Add(btnCerrarSesion);
            pnlMenu.Controls.Add(btnReportes);
            pnlMenu.Controls.Add(btnVisitas);
            pnlMenu.Controls.Add(btnEntregas);
            pnlMenu.Controls.Add(btnFamilias);
            pnlMenu.Controls.Add(lblSeguimiento);
            pnlMenu.Controls.Add(btnAdministracion);
            pnlMenu.Controls.Add(btnInicio);
            pnlMenu.Controls.Add(lblSubtitulo);
            pnlMenu.Controls.Add(lblSistema);
            pnlMenu.Controls.Add(picLogoMenu);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 578);
            pnlMenu.TabIndex = 1;
            // 
            // pnlUsuario
            // 
            pnlUsuario.BackColor = Color.FromArgb(58, 94, 37);
            pnlUsuario.Controls.Add(lblRolUsuario);
            pnlUsuario.Controls.Add(lblNombreUsuario);
            pnlUsuario.Controls.Add(lblIniciales);
            pnlUsuario.Dock = DockStyle.Bottom;
            pnlUsuario.Location = new Point(0, 508);
            pnlUsuario.Name = "pnlUsuario";
            pnlUsuario.Size = new Size(200, 70);
            pnlUsuario.TabIndex = 11;
            // 
            // lblRolUsuario
            // 
            lblRolUsuario.AutoSize = true;
            lblRolUsuario.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRolUsuario.ForeColor = Color.FromArgb(200, 224, 180);
            lblRolUsuario.Location = new Point(61, 36);
            lblRolUsuario.Name = "lblRolUsuario";
            lblRolUsuario.Size = new Size(24, 13);
            lblRolUsuario.TabIndex = 2;
            lblRolUsuario.Text = "Rol";
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoEllipsis = true;
            lblNombreUsuario.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreUsuario.ForeColor = Color.FromArgb(255, 255, 255);
            lblNombreUsuario.Location = new Point(60, 16);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(134, 17);
            lblNombreUsuario.TabIndex = 1;
            lblNombreUsuario.Text = "Usuario";
            // 
            // lblIniciales
            // 
            lblIniciales.BackColor = Color.FromArgb(231, 169, 40);
            lblIniciales.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIniciales.ForeColor = Color.FromArgb(255, 255, 255);
            lblIniciales.Location = new Point(16, 17);
            lblIniciales.Name = "lblIniciales";
            lblIniciales.Size = new Size(36, 36);
            lblIniciales.TabIndex = 0;
            lblIniciales.Text = "U";
            lblIniciales.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.FromArgb(70, 112, 45);
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.FlatAppearance.BorderColor = Color.FromArgb(70, 112, 45);
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCerrarSesion.ForeColor = Color.FromArgb(255, 255, 255);
            btnCerrarSesion.Location = new Point(10, 378);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(180, 38);
            btnCerrarSesion.TabIndex = 7;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(70, 112, 45);
            btnReportes.Cursor = Cursors.Hand;
            btnReportes.FlatAppearance.BorderColor = Color.FromArgb(70, 112, 45);
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReportes.ForeColor = Color.FromArgb(255, 255, 255);
            btnReportes.Location = new Point(10, 332);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(180, 38);
            btnReportes.TabIndex = 6;
            btnReportes.Text = "Reportes";
            btnReportes.TextAlign = ContentAlignment.MiddleLeft;
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnVisitas
            // 
            btnVisitas.BackColor = Color.FromArgb(70, 112, 45);
            btnVisitas.Cursor = Cursors.Hand;
            btnVisitas.FlatAppearance.BorderColor = Color.FromArgb(70, 112, 45);
            btnVisitas.FlatAppearance.BorderSize = 0;
            btnVisitas.FlatStyle = FlatStyle.Flat;
            btnVisitas.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVisitas.ForeColor = Color.FromArgb(255, 255, 255);
            btnVisitas.Location = new Point(20, 282);
            btnVisitas.Name = "btnVisitas";
            btnVisitas.Size = new Size(170, 38);
            btnVisitas.TabIndex = 5;
            btnVisitas.Text = "Visitas";
            btnVisitas.TextAlign = ContentAlignment.MiddleLeft;
            btnVisitas.UseVisualStyleBackColor = false;
            btnVisitas.Click += btnVisitas_Click;
            // 
            // btnEntregas
            // 
            btnEntregas.BackColor = Color.FromArgb(70, 112, 45);
            btnEntregas.Cursor = Cursors.Hand;
            btnEntregas.FlatAppearance.BorderColor = Color.FromArgb(70, 112, 45);
            btnEntregas.FlatAppearance.BorderSize = 0;
            btnEntregas.FlatStyle = FlatStyle.Flat;
            btnEntregas.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEntregas.ForeColor = Color.FromArgb(255, 255, 255);
            btnEntregas.Location = new Point(20, 242);
            btnEntregas.Name = "btnEntregas";
            btnEntregas.Size = new Size(170, 38);
            btnEntregas.TabIndex = 4;
            btnEntregas.Text = "Entregas";
            btnEntregas.TextAlign = ContentAlignment.MiddleLeft;
            btnEntregas.UseVisualStyleBackColor = false;
            btnEntregas.Click += btnEntregas_Click;
            // 
            // btnFamilias
            // 
            btnFamilias.BackColor = Color.FromArgb(70, 112, 45);
            btnFamilias.Cursor = Cursors.Hand;
            btnFamilias.FlatAppearance.BorderColor = Color.FromArgb(70, 112, 45);
            btnFamilias.FlatAppearance.BorderSize = 0;
            btnFamilias.FlatStyle = FlatStyle.Flat;
            btnFamilias.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFamilias.ForeColor = Color.FromArgb(255, 255, 255);
            btnFamilias.Location = new Point(20, 202);
            btnFamilias.Name = "btnFamilias";
            btnFamilias.Size = new Size(170, 38);
            btnFamilias.TabIndex = 3;
            btnFamilias.Text = "Familias y parcelas";
            btnFamilias.TextAlign = ContentAlignment.MiddleLeft;
            btnFamilias.UseVisualStyleBackColor = false;
            btnFamilias.Click += btnFamilias_Click;
            // 
            // lblSeguimiento
            // 
            lblSeguimiento.AutoSize = true;
            lblSeguimiento.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSeguimiento.ForeColor = Color.FromArgb(255, 255, 255);
            lblSeguimiento.Location = new Point(20, 174);
            lblSeguimiento.Name = "lblSeguimiento";
            lblSeguimiento.Size = new Size(88, 19);
            lblSeguimiento.TabIndex = 2;
            lblSeguimiento.Text = "Seguimiento";
            // 
            // btnAdministracion
            // 
            btnAdministracion.BackColor = Color.FromArgb(70, 112, 45);
            btnAdministracion.Cursor = Cursors.Hand;
            btnAdministracion.FlatAppearance.BorderColor = Color.FromArgb(70, 112, 45);
            btnAdministracion.FlatAppearance.BorderSize = 0;
            btnAdministracion.FlatStyle = FlatStyle.Flat;
            btnAdministracion.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdministracion.ForeColor = Color.FromArgb(255, 255, 255);
            btnAdministracion.Location = new Point(10, 122);
            btnAdministracion.Name = "btnAdministracion";
            btnAdministracion.Size = new Size(180, 38);
            btnAdministracion.TabIndex = 1;
            btnAdministracion.Text = "Administración";
            btnAdministracion.TextAlign = ContentAlignment.MiddleLeft;
            btnAdministracion.UseVisualStyleBackColor = false;
            btnAdministracion.Click += btnAdministracion_Click;
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.FromArgb(110, 145, 80);
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.FlatAppearance.BorderColor = Color.FromArgb(110, 145, 80);
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInicio.ForeColor = Color.FromArgb(255, 255, 255);
            btnInicio.Location = new Point(10, 76);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(180, 38);
            btnInicio.TabIndex = 0;
            btnInicio.Text = "Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += btnInicio_Click;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 224, 180);
            lblSubtitulo.Location = new Point(59, 37);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(100, 13);
            lblSubtitulo.TabIndex = 10;
            lblSubtitulo.Text = "Huertos familiares";
            // 
            // lblSistema
            // 
            lblSistema.AutoSize = true;
            lblSistema.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSistema.ForeColor = Color.FromArgb(255, 255, 255);
            lblSistema.Location = new Point(58, 16);
            lblSistema.Name = "lblSistema";
            lblSistema.Size = new Size(97, 20);
            lblSistema.TabIndex = 9;
            lblSistema.Text = "Sumaj Pacha";
            // 
            // picLogoMenu
            // 
            picLogoMenu.Location = new Point(16, 18);
            picLogoMenu.Name = "picLogoMenu";
            picLogoMenu.Size = new Size(36, 36);
            picLogoMenu.SizeMode = PictureBoxSizeMode.Zoom;
            picLogoMenu.TabIndex = 8;
            picLogoMenu.TabStop = false;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(247, 244, 236);
            pnlContenido.Controls.Add(pnlInicio);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(200, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1000, 578);
            pnlContenido.TabIndex = 2;
            // 
            // pnlInicio
            // 
            pnlInicio.Controls.Add(dgvProximasVisitas);
            pnlInicio.Controls.Add(pnlAlerta);
            pnlInicio.Controls.Add(lblProximas);
            pnlInicio.Controls.Add(pnlInd4);
            pnlInicio.Controls.Add(pnlInd3);
            pnlInicio.Controls.Add(pnlInd2);
            pnlInicio.Controls.Add(pnlInd1);
            pnlInicio.Controls.Add(lblFecha);
            pnlInicio.Controls.Add(lblSaludo);
            pnlInicio.Dock = DockStyle.Fill;
            pnlInicio.Location = new Point(0, 0);
            pnlInicio.Name = "pnlInicio";
            pnlInicio.Size = new Size(1000, 578);
            pnlInicio.TabIndex = 0;
            // 
            // lblSaludo
            // 
            lblSaludo.AutoSize = true;
            lblSaludo.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSaludo.ForeColor = Color.FromArgb(79, 115, 50);
            lblSaludo.Location = new Point(24, 12);
            lblSaludo.Name = "lblSaludo";
            lblSaludo.Size = new Size(199, 30);
            lblSaludo.TabIndex = 2;
            lblSaludo.Text = "Hola, usuario · Rol";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = Color.FromArgb(107, 117, 101);
            lblFecha.Location = new Point(26, 46);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(97, 17);
            lblFecha.TabIndex = 10;
            lblFecha.Text = "Fecha de hoy";
            // 
            // pnlInd1
            // 
            pnlInd1.BackColor = Color.FromArgb(234, 236, 218);
            pnlInd1.Controls.Add(lblValorInd1);
            pnlInd1.Controls.Add(lblTituloInd1);
            pnlInd1.Location = new Point(24, 70);
            pnlInd1.Name = "pnlInd1";
            pnlInd1.Size = new Size(226, 145);
            pnlInd1.TabIndex = 3;
            // 
            // lblValorInd1
            // 
            lblValorInd1.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorInd1.ForeColor = Color.FromArgb(212, 104, 55);
            lblValorInd1.Location = new Point(0, 50);
            lblValorInd1.Name = "lblValorInd1";
            lblValorInd1.Size = new Size(226, 55);
            lblValorInd1.TabIndex = 1;
            lblValorInd1.Text = "35";
            lblValorInd1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloInd1
            // 
            lblTituloInd1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloInd1.ForeColor = Color.FromArgb(79, 115, 50);
            lblTituloInd1.Location = new Point(0, 10);
            lblTituloInd1.Name = "lblTituloInd1";
            lblTituloInd1.Size = new Size(226, 40);
            lblTituloInd1.TabIndex = 0;
            lblTituloInd1.Text = "Familias activas";
            lblTituloInd1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlInd2
            // 
            pnlInd2.BackColor = Color.FromArgb(234, 236, 218);
            pnlInd2.Controls.Add(pnlBarraFondo);
            pnlInd2.Controls.Add(lblValorInd2);
            pnlInd2.Controls.Add(lblTituloInd2);
            pnlInd2.Location = new Point(266, 70);
            pnlInd2.Name = "pnlInd2";
            pnlInd2.Size = new Size(226, 145);
            pnlInd2.TabIndex = 4;
            // 
            // lblValorInd2
            // 
            lblValorInd2.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorInd2.ForeColor = Color.FromArgb(212, 104, 55);
            lblValorInd2.Location = new Point(0, 50);
            lblValorInd2.Name = "lblValorInd2";
            lblValorInd2.Size = new Size(226, 55);
            lblValorInd2.TabIndex = 1;
            lblValorInd2.Text = "90 %";
            lblValorInd2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloInd2
            // 
            lblTituloInd2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloInd2.ForeColor = Color.FromArgb(79, 115, 50);
            lblTituloInd2.Location = new Point(0, 10);
            lblTituloInd2.Name = "lblTituloInd2";
            lblTituloInd2.Size = new Size(226, 40);
            lblTituloInd2.TabIndex = 0;
            lblTituloInd2.Text = "Supervivencia\r\nde plantines";
            lblTituloInd2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBarraFondo
            // 
            pnlBarraFondo.BackColor = Color.FromArgb(214, 219, 200);
            pnlBarraFondo.Controls.Add(pnlMarca81);
            pnlBarraFondo.Controls.Add(pnlBarraRelleno);
            pnlBarraFondo.Location = new Point(30, 116);
            pnlBarraFondo.Name = "pnlBarraFondo";
            pnlBarraFondo.Size = new Size(166, 10);
            pnlBarraFondo.TabIndex = 2;
            // 
            // pnlMarca81
            // 
            pnlMarca81.BackColor = Color.FromArgb(45, 58, 42);
            pnlMarca81.Location = new Point(134, 0);
            pnlMarca81.Name = "pnlMarca81";
            pnlMarca81.Size = new Size(2, 10);
            pnlMarca81.TabIndex = 0;
            // 
            // pnlBarraRelleno
            // 
            pnlBarraRelleno.BackColor = Color.FromArgb(76, 140, 58);
            pnlBarraRelleno.Location = new Point(0, 0);
            pnlBarraRelleno.Name = "pnlBarraRelleno";
            pnlBarraRelleno.Size = new Size(149, 10);
            pnlBarraRelleno.TabIndex = 1;
            // 
            // pnlInd3
            // 
            pnlInd3.BackColor = Color.FromArgb(234, 236, 218);
            pnlInd3.Controls.Add(lblUnidadInd3);
            pnlInd3.Controls.Add(lblValorInd3);
            pnlInd3.Controls.Add(lblTituloInd3);
            pnlInd3.Location = new Point(508, 70);
            pnlInd3.Name = "pnlInd3";
            pnlInd3.Size = new Size(226, 145);
            pnlInd3.TabIndex = 5;
            // 
            // lblUnidadInd3
            // 
            lblUnidadInd3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUnidadInd3.ForeColor = Color.FromArgb(212, 104, 55);
            lblUnidadInd3.Location = new Point(0, 108);
            lblUnidadInd3.Name = "lblUnidadInd3";
            lblUnidadInd3.Size = new Size(226, 26);
            lblUnidadInd3.TabIndex = 2;
            lblUnidadInd3.Text = "kg/m²";
            lblUnidadInd3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValorInd3
            // 
            lblValorInd3.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorInd3.ForeColor = Color.FromArgb(212, 104, 55);
            lblValorInd3.Location = new Point(0, 50);
            lblValorInd3.Name = "lblValorInd3";
            lblValorInd3.Size = new Size(226, 55);
            lblValorInd3.TabIndex = 1;
            lblValorInd3.Text = "1,8";
            lblValorInd3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloInd3
            // 
            lblTituloInd3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloInd3.ForeColor = Color.FromArgb(79, 115, 50);
            lblTituloInd3.Location = new Point(0, 10);
            lblTituloInd3.Name = "lblTituloInd3";
            lblTituloInd3.Size = new Size(226, 40);
            lblTituloInd3.TabIndex = 0;
            lblTituloInd3.Text = "Rendimiento";
            lblTituloInd3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlInd4
            // 
            pnlInd4.BackColor = Color.FromArgb(234, 236, 218);
            pnlInd4.Controls.Add(lblUnidadInd4);
            pnlInd4.Controls.Add(lblValorInd4);
            pnlInd4.Controls.Add(lblTituloInd4);
            pnlInd4.Location = new Point(750, 70);
            pnlInd4.Name = "pnlInd4";
            pnlInd4.Size = new Size(226, 145);
            pnlInd4.TabIndex = 6;
            // 
            // lblUnidadInd4
            // 
            lblUnidadInd4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUnidadInd4.ForeColor = Color.FromArgb(212, 104, 55);
            lblUnidadInd4.Location = new Point(0, 108);
            lblUnidadInd4.Name = "lblUnidadInd4";
            lblUnidadInd4.Size = new Size(226, 26);
            lblUnidadInd4.TabIndex = 2;
            lblUnidadInd4.Text = "kg por campaña";
            lblUnidadInd4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValorInd4
            // 
            lblValorInd4.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorInd4.ForeColor = Color.FromArgb(212, 104, 55);
            lblValorInd4.Location = new Point(0, 50);
            lblValorInd4.Name = "lblValorInd4";
            lblValorInd4.Size = new Size(226, 55);
            lblValorInd4.TabIndex = 1;
            lblValorInd4.Text = "115,5";
            lblValorInd4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloInd4
            // 
            lblTituloInd4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloInd4.ForeColor = Color.FromArgb(79, 115, 50);
            lblTituloInd4.Location = new Point(0, 10);
            lblTituloInd4.Name = "lblTituloInd4";
            lblTituloInd4.Size = new Size(226, 40);
            lblTituloInd4.TabIndex = 0;
            lblTituloInd4.Text = "CO₂ evitado";
            lblTituloInd4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProximas
            // 
            lblProximas.AutoSize = true;
            lblProximas.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProximas.ForeColor = Color.FromArgb(79, 115, 50);
            lblProximas.Location = new Point(24, 236);
            lblProximas.Name = "lblProximas";
            lblProximas.Size = new Size(133, 21);
            lblProximas.TabIndex = 7;
            lblProximas.Text = "Próximas visitas";
            // 
            // pnlAlerta
            // 
            pnlAlerta.BackColor = Color.FromArgb(255, 243, 205);
            pnlAlerta.BorderStyle = BorderStyle.FixedSingle;
            pnlAlerta.Controls.Add(lblAlerta);
            pnlAlerta.Location = new Point(220, 234);
            pnlAlerta.Name = "pnlAlerta";
            pnlAlerta.Size = new Size(756, 32);
            pnlAlerta.TabIndex = 8;
            // 
            // lblAlerta
            // 
            lblAlerta.Cursor = Cursors.Hand;
            lblAlerta.Dock = DockStyle.Fill;
            lblAlerta.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAlerta.ForeColor = Color.FromArgb(122, 82, 0);
            lblAlerta.Location = new Point(0, 0);
            lblAlerta.Name = "lblAlerta";
            lblAlerta.Size = new Size(754, 30);
            lblAlerta.TabIndex = 0;
            lblAlerta.Text = "⚠ Alerta MEDIO: parcela P-07 con 76,3 % de supervivencia (umbral 81 %)";
            lblAlerta.TextAlign = ContentAlignment.MiddleLeft;
            lblAlerta.Click += lblAlerta_Click;
            // 
            // dgvProximasVisitas
            // 
            dgvProximasVisitas.AllowUserToAddRows = false;
            dgvProximasVisitas.AllowUserToDeleteRows = false;
            dgvProximasVisitas.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(241, 245, 233);
            dgvProximasVisitas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvProximasVisitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProximasVisitas.BackgroundColor = Color.White;
            dgvProximasVisitas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(79, 115, 50);
            dataGridViewCellStyle5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(79, 115, 50);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvProximasVisitas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvProximasVisitas.ColumnHeadersHeight = 34;
            dgvProximasVisitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProximasVisitas.Columns.AddRange(new DataGridViewColumn[] { colProximasVisitasFamilia, colProximasVisitasParcela, colProximasVisitasFecha });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(57, 57, 57);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(200, 220, 180);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(57, 57, 57);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvProximasVisitas.DefaultCellStyle = dataGridViewCellStyle6;
            dgvProximasVisitas.EnableHeadersVisualStyles = false;
            dgvProximasVisitas.GridColor = Color.FromArgb(220, 220, 210);
            dgvProximasVisitas.Location = new Point(24, 278);
            dgvProximasVisitas.MultiSelect = false;
            dgvProximasVisitas.Name = "dgvProximasVisitas";
            dgvProximasVisitas.ReadOnly = true;
            dgvProximasVisitas.RowHeadersVisible = false;
            dgvProximasVisitas.RowTemplate.Height = 30;
            dgvProximasVisitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProximasVisitas.Size = new Size(952, 280);
            dgvProximasVisitas.TabIndex = 9;
            dgvProximasVisitas.CellDoubleClick += dgvProximasVisitas_CellDoubleClick;
            // 
            // colProximasVisitasFamilia
            // 
            colProximasVisitasFamilia.FillWeight = 180F;
            colProximasVisitasFamilia.HeaderText = "Familia";
            colProximasVisitasFamilia.MinimumWidth = 6;
            colProximasVisitasFamilia.Name = "colProximasVisitasFamilia";
            colProximasVisitasFamilia.ReadOnly = true;
            // 
            // colProximasVisitasParcela
            // 
            colProximasVisitasParcela.FillWeight = 90F;
            colProximasVisitasParcela.HeaderText = "Parcela";
            colProximasVisitasParcela.MinimumWidth = 6;
            colProximasVisitasParcela.Name = "colProximasVisitasParcela";
            colProximasVisitasParcela.ReadOnly = true;
            // 
            // colProximasVisitasFecha
            // 
            colProximasVisitasFecha.FillWeight = 110F;
            colProximasVisitasFecha.HeaderText = "Fecha de visita";
            colProximasVisitasFecha.MinimumWidth = 6;
            colProximasVisitasFecha.Name = "colProximasVisitasFecha";
            colProximasVisitasFecha.ReadOnly = true;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 244, 236);
            ClientSize = new Size(1200, 600);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Controls.Add(ssEstado);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Huertos Sumaj Pacha";
            FormClosing += FrmPrincipal_FormClosing;
            Load += FrmPrincipal_Load;
            ssEstado.ResumeLayout(false);
            ssEstado.PerformLayout();
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlUsuario.ResumeLayout(false);
            pnlUsuario.PerformLayout();
            ((ISupportInitialize)picLogoMenu).EndInit();
            pnlContenido.ResumeLayout(false);
            pnlInicio.ResumeLayout(false);
            pnlInicio.PerformLayout();
            pnlInd1.ResumeLayout(false);
            pnlInd2.ResumeLayout(false);
            pnlBarraFondo.ResumeLayout(false);
            pnlInd3.ResumeLayout(false);
            pnlInd4.ResumeLayout(false);
            pnlAlerta.ResumeLayout(false);
            ((ISupportInitialize)dgvProximasVisitas).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip ssEstado;
        private System.Windows.Forms.ToolStripStatusLabel tslConexion;
        private System.Windows.Forms.ToolStripStatusLabel tslEspacio;
        private System.Windows.Forms.ToolStripStatusLabel tslUsuario;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.PictureBox picLogoMenu;
        private System.Windows.Forms.Label lblSistema;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Button btnAdministracion;
        private System.Windows.Forms.Label lblSeguimiento;
        private System.Windows.Forms.Button btnFamilias;
        private System.Windows.Forms.Button btnEntregas;
        private System.Windows.Forms.Button btnVisitas;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Panel pnlUsuario;
        private System.Windows.Forms.Label lblIniciales;
        private System.Windows.Forms.Label lblNombreUsuario;
        private System.Windows.Forms.Label lblRolUsuario;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlInicio;
        private System.Windows.Forms.Label lblSaludo;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Panel pnlInd1;
        private System.Windows.Forms.Label lblTituloInd1;
        private System.Windows.Forms.Label lblValorInd1;
        private System.Windows.Forms.Panel pnlInd2;
        private System.Windows.Forms.Panel pnlBarraFondo;
        private System.Windows.Forms.Panel pnlMarca81;
        private System.Windows.Forms.Panel pnlBarraRelleno;
        private System.Windows.Forms.Label lblTituloInd2;
        private System.Windows.Forms.Label lblValorInd2;
        private System.Windows.Forms.Panel pnlInd3;
        private System.Windows.Forms.Label lblTituloInd3;
        private System.Windows.Forms.Label lblValorInd3;
        private System.Windows.Forms.Label lblUnidadInd3;
        private System.Windows.Forms.Panel pnlInd4;
        private System.Windows.Forms.Label lblTituloInd4;
        private System.Windows.Forms.Label lblValorInd4;
        private System.Windows.Forms.Label lblUnidadInd4;
        private System.Windows.Forms.Label lblProximas;
        private System.Windows.Forms.Panel pnlAlerta;
        private System.Windows.Forms.Label lblAlerta;
        private System.Windows.Forms.DataGridView dgvProximasVisitas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProximasVisitasFamilia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProximasVisitasParcela;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProximasVisitasFecha;
    }
}
