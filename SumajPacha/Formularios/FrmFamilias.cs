using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SumajPacha.Presentacion
{
    public partial class FrmFamilias : Form
    {
        public FrmFamilias()
        {
            InitializeComponent();
            this.Icon = Imagenes.Icono();   // icono de la hoja en la barra de la ventana
            FlechasOrden.Aplicar(dgvFamilias);   // flechas de ordenar visibles (R-07)
        }

        private void FrmFamilias_Load(object sender, EventArgs e)
        {
            MostrarFamilias(Datos.Familias);

            // ordenadas por apellido: al presionar una tecla la lista salta a la primera familia
            // cuyo apellido empieza con esa letra (y escribiendo rápido "Qu..." busca más preciso) (R-20)
            List<Familia> activas = new List<Familia>();
            foreach (Familia f in Datos.Familias)
            {
                if (f.Activa)
                    activas.Add(f);
            }
            activas.Sort((a, b) => string.Compare(a.Apellidos, b.Apellidos, StringComparison.CurrentCulture));
            foreach (Familia f in activas)
                cboFamilia.Items.Add(f);

            // el proyecto es siempre Sumaj Pacha: se muestra fijo y no se elige (R-21)
            txtProyecto.Text = Reglas.PROYECTO;

            // la superficie es aproximada y tiene un mínimo: el control no deja bajar de ahí (R-23)
            numSuperficie.Minimum = Reglas.SUPERFICIE_MINIMA_M2;

            // no se puede registrar una instalación en el futuro
            dtpInstalacion.Value = DateTime.Today;
            dtpInstalacion.MaxDate = DateTime.Today;
            // tampoco antes de que empiece el proyecto (2026): el calendario no deja elegir esas fechas (R-24)
            if (Datos.InicioProyecto <= DateTime.Today)
                dtpInstalacion.MinDate = Datos.InicioProyecto;
            LimpiarFormulario();

            // campos que hay que llenar para registrar la parcela (R-04)
            CamposObligatorios.Marcar(lblFamilia, lblTipo, lblSuperficie, lblRiego, lblFechaInstalacion);
            CamposObligatorios.Nota(lblFamilia, dtpInstalacion);
        }

        private void MostrarFamilias(List<Familia> lista)
        {
            dgvFamilias.Rows.Clear();
            foreach (Familia f in lista)
            {
                dgvFamilias.Rows.Add(f.Codigo, f.Nombres, f.Apellidos, f.Comunidad, f.Sexo, f.Edad, f.Miembros);
            }
            dgvFamilias.ClearSelection();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim().ToLower();

            // buscar sin escribir nada: se avisa qué escribir y se vuelve a mostrar la lista completa (R-18)
            if (texto == "")
            {
                MostrarFamilias(Datos.Familias);
                MessageBox.Show("Escriba qué familia quiere buscar: un nombre, un apellido, el código (F-03),\n"
                    + "mujer u hombre, una edad o un número de miembros.\n\n"
                    + "Mientras tanto se muestran todas las familias.",
                    "Buscar familia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBuscar.Focus();
                return;
            }

            // si se escribió un número se compara con la edad y con el número de miembros (R-19)
            int numero;
            bool esNumero = int.TryParse(texto, out numero);

            List<Familia> encontradas = new List<Familia>();
            foreach (Familia f in Datos.Familias)
            {
                if (f.Codigo.ToLower().Contains(texto)
                    || f.Nombres.ToLower().Contains(texto)
                    || f.Apellidos.ToLower().Contains(texto)
                    || f.Comunidad.ToLower().Contains(texto)
                    || CoincideSexo(f, texto)
                    || (esNumero && (f.Edad == numero || f.Miembros == numero)))
                {
                    encontradas.Add(f);
                }
            }

            MostrarFamilias(encontradas);

            if (encontradas.Count == 0)
            {
                MessageBox.Show("No se encontró ninguna familia con \"" + txtBuscar.Text.Trim() + "\".",
                    "Buscar familia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // sexo de la familia: se acepta "mujer", "mujeres", "hombre" u "hombres" (R-19)
        private bool CoincideSexo(Familia familia, string texto)
        {
            string sexo = familia.Sexo.ToLower();
            return texto == sexo || texto == sexo + "es";
        }

        // buscar también con la tecla Enter
        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnBuscar.PerformClick();
            }
        }

        // doble clic en una familia la elige para la nueva parcela
        private void dgvFamilias_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string codigo = dgvFamilias.Rows[e.RowIndex].Cells[colFamiliasCodigo.Index].Value.ToString();
            foreach (Familia f in cboFamilia.Items)
            {
                if (f.Codigo == codigo)
                {
                    cboFamilia.SelectedItem = f;
                    break;
                }
            }

            int cantidad = Datos.ParcelasDeFamilia(Datos.BuscarFamilia(codigo)).Count;
            if (cantidad > 0)
            {
                MessageBox.Show("Esta familia ya tiene " + cantidad + " parcela(s) registrada(s).\nPuede agregar otra si es necesario.",
                    "Nueva parcela", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            cboTipo.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboFamilia.SelectedIndex == -1)
            {
                Aviso("Seleccione la familia.", cboFamilia);
                return;
            }
            if (cboTipo.SelectedIndex == -1)
            {
                Aviso("Seleccione el tipo de parcela.", cboTipo);
                return;
            }
            if (numSuperficie.Value < Reglas.SUPERFICIE_MINIMA_M2)
            {
                Aviso("La superficie aproximada debe ser de al menos " + Reglas.SUPERFICIE_MINIMA_M2 + " m².", numSuperficie);
                return;
            }
            if (cboRiego.SelectedIndex == -1)
            {
                Aviso("Indique si la parcela tiene riego.", cboRiego);
                return;
            }

            if (dtpInstalacion.Value.Date < Datos.InicioProyecto)
            {
                Aviso("La fecha de instalación no puede ser anterior al inicio del proyecto ("
                    + Datos.InicioProyecto.ToString("dd/MM/yyyy") + ").", dtpInstalacion);
                return;
            }

            Parcela p = new Parcela();
            p.Familia = (Familia)cboFamilia.SelectedItem;
            p.Proyecto = Reglas.PROYECTO;
            p.Tipo = cboTipo.Text;
            p.Superficie = numSuperficie.Value;
            p.TieneRiego = cboRiego.Text == "Sí";
            p.FechaInstalacion = dtpInstalacion.Value.Date;
            p.Estado = "Sin visita";

            // el código (P-13, P-14...) lo da la base de datos al guardar
            try
            {
                Datos.RegistrarParcela(p);
            }
            catch (Exception ex)
            {
                Conexion.MostrarError("guardar la parcela", ex);
                return;
            }

            MessageBox.Show("Parcela " + p.Codigo + " registrada para la familia " + p.Familia.Apellidos + ".\n"
                + "Ya puede registrar la entrega de insumos para esta parcela.",
                "Nueva parcela", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarFormulario();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            cboFamilia.SelectedIndex = -1;
            cboTipo.SelectedIndex = -1;
            numSuperficie.Value = 150;
            cboRiego.SelectedItem = "Sí";   // pre-marcado: todas las parcelas registradas tienen riego (R-22)
            dtpInstalacion.Value = DateTime.Today;
        }

        private void Aviso(string mensaje, Control control)
        {
            MessageBox.Show(mensaje, "Nueva parcela", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }
    }
}
