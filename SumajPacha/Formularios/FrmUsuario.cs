using System;
using System.Drawing;
using System.Windows.Forms;

namespace SumajPacha.Presentacion
{
    // sirve para crear un usuario nuevo o editar uno que ya existe
    public partial class FrmUsuario : Form
    {
        private Usuario usuario; // null cuando es nuevo

        public FrmUsuario(Usuario usuarioAEditar)
        {
            InitializeComponent();
            this.Icon = Imagenes.Icono();   // icono de la hoja en la barra de la ventana
            usuario = usuarioAEditar;
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            if (usuario == null)
            {
                this.Text = "Nuevo usuario";
                lblTitulo.Text = "Nuevo usuario";
                lblNota.Visible = false;
            }
            else
            {
                this.Text = "Editar usuario";
                lblTitulo.Text = "Editar usuario: " + usuario.NombreUsuario;   // se ve a quién se está editando (R-08)
                txtNombre.Text = usuario.Nombre;
                txtUsuario.Text = usuario.NombreUsuario;

                // el usuario es único y no se edita: queda en gris y solo se puede leer (R-09)
                txtUsuario.ReadOnly = true;
                txtUsuario.TabStop = false;
                txtUsuario.BackColor = Color.FromArgb(235, 235, 235);
                cboRol.SelectedItem = usuario.Rol;
                txtDescripcion.Text = usuario.Descripcion;
                lblNota.Visible = true;

                // quien tiene la sesión iniciada no puede cambiar su propio rol:
                // si se quitara el de Administrador perdería el acceso en ese momento (R-08)
                if (usuario == Sesion.UsuarioActual)
                    cboRol.Enabled = false;
            }

            // campos obligatorios (R-04): la contraseña solo lo es al crear; al editar se puede dejar vacía
            // y el nombre de usuario ya no se cambia
            if (usuario == null)
                CamposObligatorios.Marcar(lblNombre, lblUsuario, lblContrasena, lblRol);
            else
                CamposObligatorios.Marcar(lblNombre, lblRol);
            CamposObligatorios.Nota(lblNombre, txtDescripcion);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string nombreUsuario = txtUsuario.Text.Trim().ToLower();
            string contrasena = txtContrasena.Text;

            if (nombre == "")
            {
                Aviso("Escriba el nombre completo.", txtNombre);
                return;
            }
            // por si se pegó un texto con números (R-05)
            if (!Validaciones.EsNombreValido(nombre))
            {
                Aviso("El nombre completo solo puede tener letras y espacios, sin números.", txtNombre);
                return;
            }
            if (nombreUsuario == "")
            {
                Aviso("Escriba el nombre de usuario.", txtUsuario);
                return;
            }
            if (nombreUsuario.Contains(" "))
            {
                Aviso("El nombre de usuario no debe tener espacios.", txtUsuario);
                return;
            }

            // el nombre de usuario no se puede repetir (al editar no cambia, así que solo se revisa al crear) (R-09)
            Usuario existente = Datos.BuscarUsuario(nombreUsuario);
            if (usuario == null && existente != null)
            {
                Aviso("Ya existe un usuario con el nombre \"" + nombreUsuario + "\".", txtUsuario);
                return;
            }

            // al crear la contraseña es obligatoria, al editar es opcional
            if (usuario == null && contrasena == "")
            {
                Aviso("Escriba una contraseña.", txtContrasena);
                return;
            }
            if (contrasena != "" && contrasena.Length < 4)
            {
                Aviso("La contraseña debe tener al menos 4 caracteres.", txtContrasena);
                return;
            }
            if (cboRol.SelectedIndex == -1)
            {
                Aviso("Seleccione el rol.", cboRol);
                return;
            }

            try
            {
                if (usuario == null)
                {
                    Usuario nuevo = new Usuario();
                    nuevo.Nombre = nombre;
                    nuevo.NombreUsuario = nombreUsuario;
                    nuevo.Contrasena = Seguridad.ObtenerHash(contrasena);
                    nuevo.Rol = cboRol.Text;
                    nuevo.Descripcion = txtDescripcion.Text.Trim();
                    nuevo.Activo = true;
                    Datos.RegistrarUsuario(nuevo);
                }
                else
                {
                    // si no escribió contraseña nueva, se queda la anterior
                    string hash = usuario.Contrasena;
                    if (contrasena != "")
                        hash = Seguridad.ObtenerHash(contrasena);
                    Datos.ActualizarUsuario(usuario, nombre, hash, cboRol.Text, txtDescripcion.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                Conexion.MostrarError("guardar el usuario", ex);
                return;
            }

            MessageBox.Show("Usuario guardado correctamente.", this.Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // el nombre de la persona no lleva números: esas teclas no se escriben (R-05)
        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            // las teclas de control (borrar, Ctrl+C, Ctrl+V...) sí se dejan pasar
            if (!char.IsControl(e.KeyChar) && !Validaciones.EsCaracterDeNombre(e.KeyChar))
                e.Handled = true;
        }

        private void Aviso(string mensaje, Control control)
        {
            MessageBox.Show(mensaje, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }
    }
}
