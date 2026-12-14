using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SumajPacha.Presentacion
{
    // flechas para ordenar las tablas al hacer clic en el título de una columna (R-07)
    // Windows dibuja la flecha original con líneas grises y sobre el encabezado verde casi no se ve;
    // aquí se pinta el encabezado sin esa flecha y se dibuja un triángulo blanco relleno en su lugar
    public static class FlechasOrden
    {
        private static readonly Color colorFlecha = Color.White;   // mismo color que el texto del encabezado
        private const int ANCHO_FLECHA = 10;
        private const int ALTO_FLECHA = 6;
        private const int MARGEN_DERECHO = 8;

        // se llama una vez en el constructor de cada pantalla con sus tablas
        public static void Aplicar(params DataGridView[] tablas)
        {
            foreach (DataGridView tabla in tablas)
                tabla.CellPainting += PintarEncabezado;
        }

        private static void PintarEncabezado(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // solo los títulos de las columnas (fila -1), no las celdas
            if (e.RowIndex != -1 || e.ColumnIndex < 0)
                return;

            DataGridView tabla = (DataGridView)sender;
            SortOrder orden = tabla.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection;
            if (orden == SortOrder.None)
                return; // la columna no está ordenada: se pinta normal

            // todo el encabezado (fondo, borde y texto) menos la flecha original,
            // que Windows dibuja como parte del ContentBackground
            e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentBackground);

            int x = e.CellBounds.Right - ANCHO_FLECHA - MARGEN_DERECHO;
            int y = e.CellBounds.Top + (e.CellBounds.Height - ALTO_FLECHA) / 2;

            Point[] triangulo;
            if (orden == SortOrder.Ascending)
            {
                // ▲ de menor a mayor
                triangulo = new Point[]
                {
                    new Point(x, y + ALTO_FLECHA),
                    new Point(x + ANCHO_FLECHA, y + ALTO_FLECHA),
                    new Point(x + ANCHO_FLECHA / 2, y)
                };
            }
            else
            {
                // ▼ de mayor a menor
                triangulo = new Point[]
                {
                    new Point(x, y),
                    new Point(x + ANCHO_FLECHA, y),
                    new Point(x + ANCHO_FLECHA / 2, y + ALTO_FLECHA)
                };
            }

            SmoothingMode suavizadoAnterior = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush brocha = new SolidBrush(colorFlecha))
            {
                e.Graphics.FillPolygon(brocha, triangulo);
            }
            e.Graphics.SmoothingMode = suavizadoAnterior;

            e.Handled = true; // ya se pintó, Windows no vuelve a dibujar la celda
        }
    }
}
