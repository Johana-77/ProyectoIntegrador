using System.Drawing;
using System.Windows.Forms;

namespace SumajPacha.Presentacion
{
    // marca con un * rojo los campos que hay que llenar o elegir obligatoriamente (R-04),
    // así se sabe antes de guardar qué datos pide el sistema
    public static class CamposObligatorios
    {
        private static readonly Color colorAsterisco = Color.FromArgb(198, 40, 40);   // el rojo de la alerta alta
        private static readonly Color colorNota = Color.FromArgb(120, 120, 120);      // gris de las notas

        // pone un * rojo justo a la derecha de la etiqueta de cada campo obligatorio.
        // se llama en el Load de la pantalla, cuando las etiquetas ya tienen su tamaño final
        public static void Marcar(params Label[] etiquetas)
        {
            foreach (Label etiqueta in etiquetas)
            {
                Label asterisco = new Label();
                asterisco.Name = etiqueta.Name + "Obligatorio";
                asterisco.Text = "*";
                asterisco.AutoSize = true;
                asterisco.BackColor = Color.Transparent;
                asterisco.ForeColor = colorAsterisco;
                asterisco.Font = new Font(etiqueta.Font, FontStyle.Bold);
                // PreferredWidth es el ancho que ocupa el texto; -4 junta un poco el * al texto
                asterisco.Location = new Point(etiqueta.Left + etiqueta.PreferredWidth - 4, etiqueta.Top);
                etiqueta.Parent.Controls.Add(asterisco);
                asterisco.BringToFront();
            }
        }

        // nota "* Campos obligatorios" que explica el asterisco: alineada con un control y debajo de otro
        public static void Nota(Control alineadoCon, Control debajoDe)
        {
            Label nota = new Label();
            nota.Name = "lblNotaObligatorios";
            nota.Text = "* Campos obligatorios";
            nota.AutoSize = true;
            nota.BackColor = Color.Transparent;
            nota.ForeColor = colorNota;
            nota.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            nota.Location = new Point(alineadoCon.Left, debajoDe.Bottom + 12);
            debajoDe.Parent.Controls.Add(nota);
        }
    }
}
