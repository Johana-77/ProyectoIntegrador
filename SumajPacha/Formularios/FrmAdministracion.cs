using System;
using System.Drawing;
using System.Windows.Forms;

namespace SumajPacha.Presentacion
{
    public partial class FrmAdministracion : Form
    {
        private readonly Color colorBoton = Color.FromArgb(70, 112, 45);
        private readonly Color colorBotonInactivo = Color.FromArgb(205, 208, 198);   // igual que en Visitas
        private readonly Color colorBotonEliminar = Color.FromArgb(176, 42, 25);     // rojo: la acción no se deshace

        private Cultivo cultivoEnEdicion = null;   // cultivo que se está editando; null cuando se agrega uno nuevo (R-14)

        // avisa a la ventana principal que se quiere ir a Entregas para anular o restaurar (R-15)
        public event EventHandler IrAEntregas;

        public FrmAdministracion()
        {
            InitializeComponent();
            this.Icon = Imagenes.Icono();   // icono de la hoja en la barra de la ventana
            FlechasOrden.Aplicar(dgvUsuarios, dgvCultivos, dgvAnulados);   // flechas de ordenar visibles (R-07)
        }

        private void FrmAdministracion_Load(object sender, EventArgs e)
        {
            MostrarUsuarios();
            MostrarCatalogos();
            MostrarAnulados();

            // al mostrarse, la tabla elige sola la primera fila; esa selección se quita apenas se ve la pantalla (R-08)
            BeginInvoke(new Action(() => dgvUsuarios.ClearSelection()));

            // campos obligatorios para agregar un cultivo al catálogo (R-04)
            CamposObligatorios.Marcar(lblNombreCultivo, lblDiasCosecha, lblPrecioRef);
            CamposObligatorios.Nota(lblNombreCultivo, btnAgregarCultivo);

            // solo el administrador puede manejar los usuarios
            if (!Sesion.EsAdministrador())
            {
                btnNuevoUsuario.Enabled = false;
                btnEditar.Enabled = false;
                btnDesactivar.Enabled = false;
            }
        }

        // --- usuarios ---

        // llena la tabla; si se indica un usuario, queda seleccionado (por ejemplo el que se acaba de editar)
        private void MostrarUsuarios(Usuario seleccionar = null)
        {
            dgvUsuarios.Rows.Clear();
            foreach (Usuario u in Datos.Usuarios)
            {
                string estado = u.Activo ? "Activo" : "Inactivo";
                int fila = dgvUsuarios.Rows.Add(u.Nombre, u.Rol, u.Descripcion, estado);
                dgvUsuarios.Rows[fila].Tag = u;
                if (!u.Activo)
                    dgvUsuarios.Rows[fila].DefaultCellStyle.ForeColor = Color.Gray;
            }

            // antes la primera fila quedaba elegida sola y "Editar" abría ese usuario aunque no se hubiera
            // elegido ninguno; ahora se empieza sin selección y los botones se activan al elegir uno (R-08)
            dgvUsuarios.ClearSelection();
            foreach (DataGridViewRow fila in dgvUsuarios.Rows)
            {
                if (seleccionar != null && fila.Tag == seleccionar)
                {
                    fila.Selected = true;
                    dgvUsuarios.CurrentCell = fila.Cells[0];
                }
            }
            ActualizarBotonesUsuario();
        }

        // usuario de la fila elegida; null si no hay ninguna elegida
        private Usuario UsuarioSeleccionado()
        {
            if (dgvUsuarios.SelectedRows.Count == 0)
                return null;
            return (Usuario)dgvUsuarios.SelectedRows[0].Tag;
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarBotonesUsuario();
        }

        // Editar y Desactivar solo se pueden usar con un usuario elegido (R-08)
        private void ActualizarBotonesUsuario()
        {
            Usuario u = UsuarioSeleccionado();
            bool hayUsuario = u != null && Sesion.EsAdministrador();

            HabilitarBoton(btnEditar, hayUsuario, colorBoton);
            HabilitarBoton(btnDesactivar, hayUsuario, colorBoton);
            HabilitarBoton(btnEliminar, hayUsuario, colorBotonEliminar);

            if (u != null && !u.Activo)
                btnDesactivar.Text = "Activar";
            else
                btnDesactivar.Text = "Desactivar";
        }

        // un botón desactivado se ve gris para que se note que todavía no se puede usar
        private void HabilitarBoton(Button boton, bool habilitado, Color colorActivo)
        {
            boton.Enabled = habilitado;
            boton.BackColor = habilitado ? colorActivo : colorBotonInactivo;
            boton.FlatAppearance.BorderColor = boton.BackColor;
        }

        // doble clic en un usuario lo abre para editarlo (R-08)
        private void dgvUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && btnEditar.Enabled)
                btnEditar.PerformClick();
        }

        private void btnNuevoUsuario_Click(object sender, EventArgs e)
        {
            FrmUsuario frm = new FrmUsuario(null);
            // esta pantalla ahora va dentro de la ventana principal (R-03): el dueño del cuadro
            // de diálogo tiene que ser la ventana principal, que es la de nivel superior
            if (frm.ShowDialog(this.TopLevelControl) == DialogResult.OK)
                MostrarUsuarios(Datos.Usuarios[Datos.Usuarios.Count - 1]);   // queda elegido el usuario nuevo
            frm.Dispose();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Usuario u = UsuarioSeleccionado();
            if (u == null)
            {
                MessageBox.Show("Seleccione el usuario que quiere editar.", "Editar usuario",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FrmUsuario frm = new FrmUsuario(u);
            if (frm.ShowDialog(this.TopLevelControl) == DialogResult.OK)
                MostrarUsuarios(u);   // se ven los cambios y el usuario sigue elegido
            frm.Dispose();
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            Usuario u = UsuarioSeleccionado();
            if (u == null)
            {
                MessageBox.Show("Seleccione un usuario.", "Usuarios",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (u == Sesion.UsuarioActual)
            {
                MessageBox.Show("No puede desactivar su propio usuario.", "Usuarios",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string accion = u.Activo ? "desactivar" : "activar";
            DialogResult r = MessageBox.Show("¿Desea " + accion + " al usuario " + u.Nombre + "?", "Usuarios",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                try
                {
                    Datos.CambiarEstadoUsuario(u, !u.Activo);
                }
                catch (Exception ex)
                {
                    Conexion.MostrarError(accion + " el usuario", ex);
                    return;
                }
                MostrarUsuarios(u);
            }
        }

        // borra un usuario creado por error, igual que se puede desactivar (R-10).
        // si ya registró o anuló entregas o visitas no se borra: el historial tiene que seguir diciendo
        // quién hizo cada registro; en ese caso se ofrece desactivarlo
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Usuario u = UsuarioSeleccionado();
            if (u == null)
                return; // sin usuario elegido el botón está desactivado

            if (u == Sesion.UsuarioActual)
            {
                MessageBox.Show("No puede eliminar su propio usuario.", "Eliminar usuario",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int registros;
            try
            {
                registros = Datos.RegistrosDelUsuario(u);
            }
            catch (Exception ex)
            {
                Conexion.MostrarError("revisar los registros del usuario", ex);
                return;
            }

            if (registros > 0)
            {
                MessageBox.Show("No se puede eliminar a " + u.Nombre + " porque tiene " + registros
                    + " registro(s) de entregas o visitas a su nombre, y el historial debe conservar quién los hizo.\n\n"
                    + "Si ya no trabaja en el proyecto, use \"Desactivar\": no podrá iniciar sesión y sus registros se conservan.",
                    "Eliminar usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult r = MessageBox.Show("¿Eliminar al usuario " + u.Nombre + " (" + u.NombreUsuario + ")?\n\n"
                + "Esta acción no se puede deshacer.", "Eliminar usuario",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (r != DialogResult.Yes)
                return;

            try
            {
                Datos.EliminarUsuario(u);
            }
            catch (Exception ex)
            {
                Conexion.MostrarError("eliminar el usuario", ex);
                return;
            }

            MostrarUsuarios();
            MessageBox.Show("Usuario eliminado.", "Eliminar usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- catálogos ---

        private void MostrarCatalogos()
        {
            dgvCultivos.Rows.Clear();
            foreach (Cultivo c in Datos.Cultivos)
            {
                int fila = dgvCultivos.Rows.Add(c.Nombre, c.DiasCosecha, c.PrecioReferencia.ToString("0.00"));
                dgvCultivos.Rows[fila].Tag = c;
            }
            dgvCultivos.ClearSelection();

            lstInsumos.Items.Clear();
            foreach (Insumo i in Datos.Insumos)
                lstInsumos.Items.Add(i.Nombre);

            // la comunidad ya no es una lista para elegir: el proyecto trabaja solo en Melga (R-16)
            lblComunidad.Text = Reglas.COMUNIDAD + " (Sacaba) · única comunidad del proyecto";
        }

        // el catálogo es para consultar: las filas no quedan marcadas al hacer clic (R-11)
        // (los colores de selección son los mismos de la fila y además se quita la selección)
        private void dgvCultivos_SelectionChanged(object sender, EventArgs e)
        {
            dgvCultivos.ClearSelection();
        }

        // botón Editar de cada cultivo del catálogo (R-14)
        private void dgvCultivos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colCultivosEditar.Index)
                return;

            EditarCultivo((Cultivo)dgvCultivos.Rows[e.RowIndex].Tag);
        }

        // el formulario de la izquierda pasa a modo edición con los datos del cultivo
        private void EditarCultivo(Cultivo cultivo)
        {
            cultivoEnEdicion = cultivo;
            lblNuevoCultivo.Text = "Editar cultivo";
            txtNombreCultivo.Text = cultivo.Nombre;

            // el nombre no se edita: identifica al cultivo en sus plantines, las entregas y las visitas
            txtNombreCultivo.ReadOnly = true;
            txtNombreCultivo.BackColor = Color.FromArgb(235, 235, 235);

            // Math.Min por si en la base hay un valor más alto que el máximo del control
            numDiasCosecha.Value = Math.Min(numDiasCosecha.Maximum, cultivo.DiasCosecha);
            numPrecioRef.Value = Math.Min(numPrecioRef.Maximum, cultivo.PrecioReferencia);

            btnAgregarCultivo.Text = "Guardar";
            btnCancelarCultivo.Visible = true;
            numDiasCosecha.Focus();
        }

        // deja el formulario listo para agregar un cultivo nuevo
        private void LimpiarFormularioCultivo()
        {
            cultivoEnEdicion = null;
            lblNuevoCultivo.Text = "Agregar cultivo al catálogo";
            txtNombreCultivo.ReadOnly = false;
            txtNombreCultivo.BackColor = SystemColors.Window;
            txtNombreCultivo.Clear();
            numDiasCosecha.Value = 0;
            numPrecioRef.Value = 0;
            btnAgregarCultivo.Text = "Agregar";
            btnCancelarCultivo.Visible = false;
        }

        private void btnCancelarCultivo_Click(object sender, EventArgs e)
        {
            LimpiarFormularioCultivo();
        }

        private void btnAgregarCultivo_Click(object sender, EventArgs e)
        {
            if (cultivoEnEdicion != null)
            {
                GuardarCambiosCultivo();
                return;
            }

            string nombre = txtNombreCultivo.Text.Trim().ToLower();

            if (nombre == "")
            {
                Aviso("Escriba el nombre del cultivo.", txtNombreCultivo);
                return;
            }
            // un cultivo se escribe con letras, no con números (por si se pegó un texto) (R-13)
            if (!Validaciones.EsNombreValido(nombre))
            {
                Aviso("El nombre del cultivo solo puede tener letras y espacios, sin números.", txtNombreCultivo);
                return;
            }
            if (Datos.BuscarCultivo(nombre) != null)
            {
                Aviso("El cultivo \"" + nombre + "\" ya está en el catálogo.", txtNombreCultivo);
                return;
            }
            if (numDiasCosecha.Value <= 0)
            {
                Aviso("Indique los días a cosecha.", numDiasCosecha);
                return;
            }
            if (numPrecioRef.Value <= 0)
            {
                Aviso("Indique el precio de referencia en Bs/kg.", numPrecioRef);
                return;
            }

            Cultivo c = new Cultivo();
            c.Nombre = nombre;
            c.DiasCosecha = (int)numDiasCosecha.Value;
            c.PrecioReferencia = numPrecioRef.Value;

            try
            {
                Datos.RegistrarCultivo(c);
            }
            catch (Exception ex)
            {
                Conexion.MostrarError("guardar el cultivo", ex);
                return;
            }

            MostrarCatalogos();
            MessageBox.Show("Cultivo agregado. Ya aparece como \"Plantines de " + nombre + "\" en Entregas.",
                "Catálogos", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarFormularioCultivo();
        }

        // guarda los días a cosecha y el precio del cultivo que se está editando (R-14)
        private void GuardarCambiosCultivo()
        {
            if (numDiasCosecha.Value <= 0)
            {
                Aviso("Indique los días a cosecha.", numDiasCosecha);
                return;
            }
            if (numPrecioRef.Value <= 0)
            {
                Aviso("Indique el precio de referencia en Bs/kg.", numPrecioRef);
                return;
            }

            try
            {
                Datos.ActualizarCultivo(cultivoEnEdicion, (int)numDiasCosecha.Value, numPrecioRef.Value);
            }
            catch (Exception ex)
            {
                Conexion.MostrarError("guardar los cambios del cultivo", ex);
                return;
            }

            string nombre = cultivoEnEdicion.Nombre;
            MostrarCatalogos();
            LimpiarFormularioCultivo();
            MessageBox.Show("Se guardaron los cambios del cultivo \"" + nombre + "\".",
                "Catálogos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- registros anulados ---

        private void MostrarAnulados()
        {
            dgvAnulados.Rows.Clear();
            foreach (Entrega en in Datos.Entregas)
            {
                if (!en.Anulada)
                    continue;

                // si se anuló directo en SQL Server no se sabe quién fue
                string quien = en.AnuladaPor;
                if (quien == null)
                    quien = "—";

                dgvAnulados.Rows.Add("Entrega de " + en.Insumo.ToLower(), en.Fecha.ToString("dd/MM/yyyy"),
                    en.Parcela.Codigo, quien);
            }
            dgvAnulados.ClearSelection();
        }

        // en Administración no se anula nada: el botón lleva a Entregas, donde está la columna Anular (R-15)
        private void btnIrEntregas_Click(object sender, EventArgs e)
        {
            if (IrAEntregas != null)
                IrAEntregas(this, EventArgs.Empty);
        }

        private void tabAdministracion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabAdministracion.SelectedTab == tabAnulados)
                MostrarAnulados();
        }

        // el nombre del cultivo no lleva números: esas teclas no se escriben (R-13)
        private void txtNombreCultivo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !Validaciones.EsCaracterDeNombre(e.KeyChar))
                e.Handled = true;
        }

        private void Aviso(string mensaje, Control control)
        {
            MessageBox.Show(mensaje, "Administración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }
    }
}
