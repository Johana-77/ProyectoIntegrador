using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SumajPacha.Presentacion
{
    public partial class FrmPrincipal : Form
    {
        // colores del menú
        private readonly Color colorMenu = Color.FromArgb(70, 112, 45);
        private readonly Color colorMenuActivo = Color.FromArgb(247, 244, 236);   // crema, igual que el fondo
        private readonly Color colorTextoActivo = Color.FromArgb(62, 123, 49);    // verde de los iconos activos

        private Button botonActivo = null;   // boton del menu que esta seleccionado

        // pantalla que se esta mostrando dentro de la ventana (null cuando se ve el inicio) (R-03)
        private Form pantallaActual = null;

        private Parcela parcelaEnAlerta = null;

        public bool SesionCerrada { get; private set; }

        public FrmPrincipal()
        {
            InitializeComponent();
            this.Icon = Imagenes.Icono();   // icono de la hoja en la barra de la ventana
            FlechasOrden.Aplicar(dgvProximasVisitas);   // flechas de ordenar visibles (R-07)
            CargarIconosMenu();
            MarcarBoton(btnInicio);   // al abrir, Inicio aparece seleccionado
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblFecha.Text = FechaDeHoy();
            tslConexion.Text = "Sesión iniciada: " + Sesion.Inicio.ToString("dd/MM/yyyy HH:mm");
            MostrarDatosDelUsuario();

            ConfigurarMenuSegunRol();
            CargarResumen();
        }

        // saludo, barra de estado y tarjeta del usuario; se vuelve a llamar al navegar
        // por si el administrador editó su propio nombre en Administración (R-08)
        private void MostrarDatosDelUsuario()
        {
            Usuario u = Sesion.UsuarioActual;
            lblSaludo.Text = SaludoSegunHora() + ", " + u.PrimerNombre();
            tslUsuario.Text = "Usuario: " + u.NombreUsuario + " (" + u.Rol + ")";

            // tarjeta del usuario abajo del menu
            lblIniciales.Text = u.Iniciales();
            lblNombreUsuario.Text = u.Nombre;
            lblRolUsuario.Text = u.Rol;
        }

        // buenos dias hasta las 12, buenas tardes hasta las 19 y despues buenas noches
        private string SaludoSegunHora()
        {
            int hora = DateTime.Now.Hour;
            if (hora < 12)
                return "Buenos días";
            if (hora < 19)
                return "Buenas tardes";
            return "Buenas noches";
        }

        // fecha en español, ej: "Domingo, 6 de diciembre de 2026"
        private string FechaDeHoy()
        {
            CultureInfo espanol = new CultureInfo("es-BO");
            string texto = DateTime.Today.ToString("dddd, d 'de' MMMM 'de' yyyy", espanol);
            return texto.Substring(0, 1).ToUpper() + texto.Substring(1);
        }

        // --- panel de inicio ---

        private void CargarResumen()
        {
            CargarIndicadores();
            CargarAlerta();
            CargarProximasVisitas();
        }

        private void CargarIndicadores()
        {
            int familiasActivas = 0;
            foreach (Familia f in Datos.Familias)
            {
                if (f.Activa)
                    familiasActivas++;
            }
            lblValorInd1.Text = familiasActivas.ToString();

            // supervivencia general con la última visita de cada parcela
            int entregados = 0;
            int vivas = 0;
            decimal superficie = 0;
            foreach (Parcela p in Datos.Parcelas)
            {
                superficie += p.Superficie;
                Visita ultima = Datos.UltimaVisita(p);
                if (ultima != null)
                {
                    entregados += ultima.TotalEntregados();
                    vivas += ultima.TotalVivas();
                }
            }
            double supervivencia = Calculos.Supervivencia(vivas, entregados);
            bool hayDatos = Calculos.HayDatos(entregados);

            // sin visitas todavía no hay supervivencia que mostrar: se muestra una raya y no 0 % (H-12)
            if (hayDatos)
                lblValorInd2.Text = supervivencia.ToString("0") + " %";
            else
                lblValorInd2.Text = "—";
            MostrarBarraSupervivencia(supervivencia, hayDatos);

            // todo lo cosechado en la campaña
            decimal kgCosechados = 0;
            foreach (Visita v in Datos.Visitas)
                kgCosechados += v.TotalKg();

            decimal rendimiento = 0;
            if (superficie > 0)
                rendimiento = kgCosechados / superficie;
            lblValorInd3.Text = rendimiento.ToString("0.000");

            // CO2 evitado con el modelo de la sección 4.1: urea que reemplaza el abono orgánico (H-14)
            double co2 = Calculos.Co2Evitado(Datos.SuperficieConAbonoOrganico());
            lblValorInd4.Text = co2.ToString("0.0");
        }

        // la barra se llena segun el porcentaje y toma el color de la alerta
        private void MostrarBarraSupervivencia(double supervivencia, bool hayDatos)
        {
            // la rayita oscura marca el umbral (81 %): desde ahi ya no hay alerta
            pnlMarca81.Left = (int)(pnlBarraFondo.Width * Calculos.UMBRAL_MEDIO / 100);

            // sin visitas no se puede calcular: barra vacia y numero en gris
            if (!hayDatos)
            {
                pnlBarraRelleno.Width = 0;
                lblValorInd2.ForeColor = Color.Gray;
                return;
            }

            double porcentaje = Math.Min(supervivencia, 100);   // por si un dato pasa de 100
            pnlBarraRelleno.Width = (int)(pnlBarraFondo.Width * porcentaje / 100);

            // mismos niveles del modelo: menos de 72 alta, menos de 81 media, 81 o mas sin alerta
            Color color;
            string nivel = Calculos.NivelAlerta(supervivencia);
            if (nivel == "ALTO")
                color = Color.FromArgb(198, 40, 40);     // rojo
            else if (nivel == "MEDIO")
                color = Color.FromArgb(230, 145, 30);    // naranja
            else
                color = Color.FromArgb(76, 140, 58);     // verde

            pnlBarraRelleno.BackColor = color;
            lblValorInd2.ForeColor = color;
        }

        private void CargarAlerta()
        {
            parcelaEnAlerta = null;
            double peor = 100;
            int parcelasEnAlerta = 0;

            foreach (Parcela p in Datos.Parcelas)
            {
                Visita ultima = Datos.UltimaVisita(p);
                // sin plantines entregados la supervivencia no está definida y no cuenta como alerta (H-12)
                if (ultima == null || !Calculos.HayDatos(ultima.TotalEntregados()))
                    continue;

                double s = ultima.Supervivencia();
                if (s < Calculos.UMBRAL_MEDIO)
                {
                    parcelasEnAlerta++;
                    if (s < peor)
                    {
                        peor = s;
                        parcelaEnAlerta = p;
                    }
                }
            }

            if (parcelaEnAlerta == null)
            {
                pnlAlerta.BackColor = Color.FromArgb(226, 239, 218);
                lblAlerta.ForeColor = Color.FromArgb(70, 112, 45);
                lblAlerta.Text = "✓ Todas las parcelas están sobre el umbral de supervivencia (81 %)";
                lblAlerta.Cursor = Cursors.Default;
                return;
            }

            string nivel = Calculos.NivelAlerta(peor);
            if (nivel == "ALTO")
            {
                pnlAlerta.BackColor = Color.FromArgb(253, 226, 222);
                lblAlerta.ForeColor = Color.FromArgb(176, 42, 25);
            }
            else
            {
                pnlAlerta.BackColor = Color.FromArgb(255, 243, 205);
                lblAlerta.ForeColor = Color.FromArgb(122, 82, 0);
            }

            // el umbral que se muestra es el del nivel: 72 % para ALTO y 81 % para MEDIO (H-11)
            if (parcelasEnAlerta == 1)
            {
                lblAlerta.Text = "⚠ Alerta " + nivel + ": parcela " + parcelaEnAlerta.Codigo + " con "
                    + peor.ToString("0.0") + " % de supervivencia (umbral " + Calculos.UmbralDe(nivel) + " %)";
            }
            else
            {
                lblAlerta.Text = "⚠ Alerta " + nivel + ": " + parcelaEnAlerta.Codigo + " con "
                    + peor.ToString("0.0") + " % y " + (parcelasEnAlerta - 1) + " parcela(s) más bajo el 81 %";
            }
            lblAlerta.Cursor = Cursors.Hand;
        }

        private void CargarProximasVisitas()
        {
            dgvProximasVisitas.Rows.Clear();

            // se ordenan por fecha, las más cercanas primero
            List<Parcela> parcelas = new List<Parcela>();
            foreach (Parcela p in Datos.Parcelas)
            {
                if (p.Familia.Activa)
                    parcelas.Add(p);
            }
            parcelas.Sort((a, b) => Datos.ProximaVisita(a).CompareTo(Datos.ProximaVisita(b)));

            foreach (Parcela p in parcelas)
            {
                DateTime fecha = Datos.ProximaVisita(p);
                string texto = fecha.ToString("dd/MM/yyyy");
                if (fecha < DateTime.Today)
                    texto += "  (atrasada)";
                else if (fecha == DateTime.Today)
                    texto += "  (hoy)";

                int fila = dgvProximasVisitas.Rows.Add(p.Familia.NombreCompleto(), p.Codigo, texto);
                if (fecha < DateTime.Today)
                    dgvProximasVisitas.Rows[fila].DefaultCellStyle.ForeColor = Color.FromArgb(212, 104, 55);
            }
            dgvProximasVisitas.ClearSelection();
        }

        // --- menú ---

        // logo de la hoja arriba del menu y un icono blanco en cada boton
        private void CargarIconosMenu()
        {
            picLogoMenu.Image = Imagenes.Cargar("logo_36.png");

            PonerIcono(btnInicio, "icono_inicio.png");
            PonerIcono(btnAdministracion, "icono_administracion.png");
            PonerIcono(btnFamilias, "icono_familias.png");
            PonerIcono(btnEntregas, "icono_entregas.png");
            PonerIcono(btnVisitas, "icono_visitas.png");
            PonerIcono(btnReportes, "icono_reportes.png");
            PonerIcono(btnCerrarSesion, "icono_cerrar.png");
        }

        // --- opciones del menú según el rol (R-29) ---

        private const int ESPACIO_MENU = 6;            // separación entre una opción y la siguiente
        private const int ESPACIO_ANTES_SECCION = 12;  // aire antes del título "Seguimiento"

        // cada rol ve solo las opciones a las que tiene acceso y los botones se acomodan sin dejar huecos:
        // Administrador ve todo, Técnico todo menos Administración y Consulta solo Inicio y Reportes
        private void ConfigurarMenuSegunRol()
        {
            bool esAdministrador = Sesion.EsAdministrador();
            bool registra = !Sesion.EsConsulta();   // el rol Consulta no registra nada

            int y = btnInicio.Top;
            y = ColocarEnMenu(btnInicio, true, y);
            y = ColocarEnMenu(btnAdministracion, esAdministrador, y);

            // la sección Seguimiento solo tiene sentido si el rol puede registrar
            if (registra)
                y += ESPACIO_ANTES_SECCION;
            y = ColocarEnMenu(lblSeguimiento, registra, y);
            y = ColocarEnMenu(btnFamilias, registra, y);
            y = ColocarEnMenu(btnEntregas, registra, y);
            y = ColocarEnMenu(btnVisitas, registra, y);

            y = ColocarEnMenu(btnReportes, true, y);
            ColocarEnMenu(btnCerrarSesion, true, y);
        }

        // muestra u oculta una opción del menú; si se ve, la pone a la altura y.
        // devuelve la altura donde va la siguiente opción
        private int ColocarEnMenu(Control opcion, bool visible, int y)
        {
            opcion.Visible = visible;
            if (!visible)
                return y;

            opcion.Top = y;
            return opcion.Bottom + ESPACIO_MENU;
        }

        // pone el icono a la izquierda y el texto justo despues
        private void PonerIcono(Button boton, string archivo)
        {
            boton.Image = Imagenes.Cargar(archivo);
            boton.Tag = archivo;   // se guarda el nombre del icono para cambiarlo al verde
            boton.ImageAlign = ContentAlignment.MiddleLeft;
            boton.TextImageRelation = TextImageRelation.ImageBeforeText;
            boton.Padding = new Padding(10, 0, 0, 0);
        }

        // el boton elegido queda crema con letra e icono verde; el anterior vuelve a ser normal
        private void MarcarBoton(Button boton)
        {
            if (botonActivo != null)
            {
                botonActivo.BackColor = colorMenu;
                botonActivo.FlatAppearance.BorderColor = colorMenu;
                botonActivo.ForeColor = Color.White;
                botonActivo.Image = Imagenes.Cargar(botonActivo.Tag.ToString());
            }

            boton.BackColor = colorMenuActivo;
            boton.FlatAppearance.BorderColor = colorMenuActivo;
            boton.ForeColor = colorTextoActivo;
            boton.Image = Imagenes.Cargar(boton.Tag.ToString().Replace(".png", "_activo.png"));
            botonActivo = boton;
        }

        // la pantalla se abre dentro del panel de contenido, en la misma ventana (R-03):
        // antes cada opcion del menu abria una ventana nueva y en la barra de tareas se juntaban varias
        private void AbrirFormulario(Form formulario, Button boton)
        {
            CerrarPantallaActual();
            MarcarBoton(boton);
            MostrarDatosDelUsuario();

            formulario.TopLevel = false;                        // deja de ser una ventana aparte
            formulario.FormBorderStyle = FormBorderStyle.None;  // sin barra de titulo propia
            formulario.Dock = DockStyle.Fill;                   // ocupa todo el panel de contenido

            pnlInicio.Visible = false;
            pnlContenido.Controls.Add(formulario);
            pantallaActual = formulario;
            this.Text = formulario.Text;   // el titulo de la ventana dice en que pantalla se esta
            formulario.Show();
        }

        // quita la pantalla abierta y libera su memoria
        private void CerrarPantallaActual()
        {
            if (pantallaActual == null)
                return;

            pnlContenido.Controls.Remove(pantallaActual);
            pantallaActual.Dispose();
            pantallaActual = null;
        }

        // vuelve al inicio y actualiza el resumen con lo que se registró en las otras pantallas
        private void MostrarInicio()
        {
            CerrarPantallaActual();
            MarcarBoton(btnInicio);
            MostrarDatosDelUsuario();
            this.Text = "Huertos Sumaj Pacha";
            pnlInicio.Visible = true;
            CargarResumen();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            MostrarInicio();
        }

        // el rol Consulta solo ve el inicio y los reportes, no registra nada.
        // sus botones ya no se muestran en el menú (R-29), pero se revisa igual porque
        // a Visitas también se llega con doble clic en el inicio
        private bool SoloConsulta()
        {
            if (!Sesion.EsConsulta())
                return false;

            MessageBox.Show("Su rol (Consulta) solo puede ver el inicio y los reportes.", "Acceso restringido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        private void btnAdministracion_Click(object sender, EventArgs e)
        {
            // solo el administrador entra a Administracion (para los demás el botón está oculto, R-29)
            if (!Sesion.EsAdministrador())
            {
                MessageBox.Show("Su rol no tiene acceso a Administración.", "Acceso restringido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmAdministracion administracion = new FrmAdministracion();
            // desde "Registros anulados" se puede ir directo a Entregas (R-15).
            // BeginInvoke espera a que termine el clic, porque abrir Entregas cierra la pantalla de Administración
            administracion.IrAEntregas += (s, ev) => BeginInvoke(new Action(() => AbrirFormulario(new FrmEntregas(), btnEntregas)));
            AbrirFormulario(administracion, btnAdministracion);
        }

        private void btnFamilias_Click(object sender, EventArgs e)
        {
            if (SoloConsulta())
                return;
            AbrirFormulario(new FrmFamilias(), btnFamilias);
        }

        private void btnEntregas_Click(object sender, EventArgs e)
        {
            if (SoloConsulta())
                return;
            AbrirFormulario(new FrmEntregas(), btnEntregas);
        }

        private void btnVisitas_Click(object sender, EventArgs e)
        {
            if (SoloConsulta())
                return;
            AbrirFormulario(new FrmVisitas(), btnVisitas);
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmReportes(), btnReportes);
        }

        // doble clic en una próxima visita abre la visita técnica de esa parcela
        private void dgvProximasVisitas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || SoloConsulta())
                return;
            string codigo = dgvProximasVisitas.Rows[e.RowIndex].Cells[colProximasVisitasParcela.Index].Value.ToString();
            AbrirFormulario(new FrmVisitas(codigo), btnVisitas);
        }

        private void lblAlerta_Click(object sender, EventArgs e)
        {
            if (parcelaEnAlerta != null && !SoloConsulta())
                AbrirFormulario(new FrmVisitas(parcelaEnAlerta.Codigo), btnVisitas);
        }

        // --- salir ---

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Desea cerrar la sesión?", "Cerrar sesión",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                SesionCerrada = true;
                Sesion.Cerrar();
                this.Close();
            }
        }

        private void FrmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SesionCerrada)
                return;

            DialogResult r = MessageBox.Show("¿Desea salir del sistema?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No)
                e.Cancel = true;
        }
    }
}
