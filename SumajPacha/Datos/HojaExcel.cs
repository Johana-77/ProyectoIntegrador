using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace SumajPacha.Presentacion
{
    // arma un archivo de Excel (.xlsx) de una hoja, con colores, bordes y formato de números (R-01, R-27).
    // un .xlsx es un .zip con archivos XML adentro (formato Office Open XML); .NET ya trae
    // System.IO.Compression para armar ese .zip, así que no hace falta instalar ninguna librería.
    // antes el reporte se exportaba como .csv, que es texto plano y Excel lo abría todo blanco
    public class HojaExcel
    {
        // estilos que se pueden usar en una celda; el número es su posición en <cellXfs> de ESTILOS
        public enum Estilo
        {
            Normal = 0,
            Titulo = 1,          // blanco sobre verde oscuro, grande
            Subtitulo = 2,       // gris en cursiva
            Seccion = 3,         // verde, subrayado con una línea verde
            Encabezado = 4,      // blanco sobre verde, centrado (títulos de las columnas)
            Texto = 5,           // fila blanca
            TextoAlterno = 6,    // fila verde clarito (filas intercaladas)
            Entero = 7,
            EnteroAlterno = 8,
            PorcentajeBien = 9,  // verde: sin alerta
            PorcentajeMedio = 10, // amarillo: alerta media
            PorcentajeAlto = 11, // rojo: alerta alta
            EstadoBien = 12,
            EstadoMedio = 13,
            EstadoAlto = 14,
            Etiqueta = 15,       // negrita sobre beige (nombres de los filtros)
            Total = 16,
            TotalEntero = 17,
            Nota = 18            // gris en cursiva, el texto puede ocupar varias líneas
        }

        private class Celda
        {
            public string Texto;     // null si la celda es un número
            public double Numero;
            public Estilo Estilo;
        }

        private readonly string nombreHoja;
        // fila -> (columna -> celda); ordenadas porque Excel exige las filas y las celdas en orden
        private readonly SortedDictionary<int, SortedDictionary<int, Celda>> filas = new SortedDictionary<int, SortedDictionary<int, Celda>>();
        private readonly SortedDictionary<int, double> anchos = new SortedDictionary<int, double>();
        private readonly Dictionary<int, double> altos = new Dictionary<int, double>();
        private readonly List<string> combinadas = new List<string>();

        public HojaExcel(string nombreHoja)
        {
            this.nombreHoja = nombreHoja;
        }

        // --- llenar la hoja (filas y columnas empiezan en 1, como en Excel) ---

        public void Texto(int fila, int columna, string texto, Estilo estilo)
        {
            Poner(fila, columna, new Celda { Texto = texto ?? "", Estilo = estilo });
        }

        public void Numero(int fila, int columna, double numero, Estilo estilo)
        {
            Poner(fila, columna, new Celda { Texto = null, Numero = numero, Estilo = estilo });
        }

        // une las celdas de una fila (por ejemplo el título de A a E); las celdas vacías del rango
        // toman el mismo estilo para que el color y los bordes se vean en todo el ancho
        public void Combinar(int fila, int columnaDesde, int columnaHasta)
        {
            Estilo estilo = Estilo.Normal;
            SortedDictionary<int, Celda> celdas;
            if (filas.TryGetValue(fila, out celdas) && celdas.ContainsKey(columnaDesde))
                estilo = celdas[columnaDesde].Estilo;

            for (int c = columnaDesde + 1; c <= columnaHasta; c++)
            {
                if (!filas.ContainsKey(fila) || !filas[fila].ContainsKey(c))
                    Texto(fila, c, "", estilo);
            }

            combinadas.Add(Referencia(fila, columnaDesde) + ":" + Referencia(fila, columnaHasta));
        }

        // ancho en caracteres, como en Excel
        public void AnchoColumna(int columna, double ancho)
        {
            anchos[columna] = ancho;
        }

        // alto en puntos, como en Excel
        public void AltoFila(int fila, double alto)
        {
            altos[fila] = alto;
        }

        private void Poner(int fila, int columna, Celda celda)
        {
            if (!filas.ContainsKey(fila))
                filas[fila] = new SortedDictionary<int, Celda>();
            filas[fila][columna] = celda;
        }

        // --- guardar el archivo ---

        // si el archivo está abierto en Excel, FileStream lanza IOException y la pantalla lo avisa
        public void Guardar(string ruta)
        {
            using (FileStream archivo = new FileStream(ruta, FileMode.Create))
            using (ZipArchive zip = new ZipArchive(archivo, ZipArchiveMode.Create))
            {
                Escribir(zip, "[Content_Types].xml", TIPOS);
                Escribir(zip, "_rels/.rels", RELACIONES);
                Escribir(zip, "xl/workbook.xml", LibroXml());
                Escribir(zip, "xl/_rels/workbook.xml.rels", RELACIONES_LIBRO);
                Escribir(zip, "xl/styles.xml", ESTILOS);
                Escribir(zip, "xl/worksheets/sheet1.xml", HojaXml());
            }
        }

        private static void Escribir(ZipArchive zip, string nombre, string contenido)
        {
            ZipArchiveEntry entrada = zip.CreateEntry(nombre);
            using (StreamWriter escritor = new StreamWriter(entrada.Open(), new UTF8Encoding(false)))
            {
                escritor.Write(contenido);
            }
        }

        private string LibroXml()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" "
                + "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
                + "<sheets><sheet name=\"" + Escapar(nombreHoja) + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets>"
                + "</workbook>";
        }

        private string HojaXml()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" "
                + "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");

            // al imprimir, todas las columnas entran en el ancho de una hoja (ver pageSetup al final)
            sb.Append("<sheetPr><pageSetUpPr fitToPage=\"1\"/></sheetPr>");

            // sin las líneas grises de la cuadrícula: solo se ven los bordes de las tablas
            sb.Append("<sheetViews><sheetView showGridLines=\"0\" workbookViewId=\"0\"/></sheetViews>");
            sb.Append("<sheetFormatPr defaultRowHeight=\"18\"/>");

            if (anchos.Count > 0)
            {
                sb.Append("<cols>");
                foreach (KeyValuePair<int, double> a in anchos)
                {
                    sb.Append("<col min=\"" + a.Key + "\" max=\"" + a.Key + "\" width=\""
                        + a.Value.ToString(CultureInfo.InvariantCulture) + "\" customWidth=\"1\"/>");
                }
                sb.Append("</cols>");
            }

            sb.Append("<sheetData>");
            foreach (KeyValuePair<int, SortedDictionary<int, Celda>> fila in filas)
            {
                sb.Append("<row r=\"" + fila.Key + "\"");
                double alto;
                if (altos.TryGetValue(fila.Key, out alto))
                    sb.Append(" ht=\"" + alto.ToString(CultureInfo.InvariantCulture) + "\" customHeight=\"1\"");
                sb.Append(">");

                foreach (KeyValuePair<int, Celda> c in fila.Value)
                {
                    string referencia = Referencia(fila.Key, c.Key);
                    int estilo = (int)c.Value.Estilo;
                    if (c.Value.Texto == null)
                    {
                        // los números se escriben con punto decimal, que es lo que Excel espera dentro del archivo
                        sb.Append("<c r=\"" + referencia + "\" s=\"" + estilo + "\"><v>"
                            + c.Value.Numero.ToString("R", CultureInfo.InvariantCulture) + "</v></c>");
                    }
                    else if (c.Value.Texto == "")
                    {
                        sb.Append("<c r=\"" + referencia + "\" s=\"" + estilo + "\"/>");
                    }
                    else
                    {
                        sb.Append("<c r=\"" + referencia + "\" s=\"" + estilo + "\" t=\"inlineStr\"><is><t xml:space=\"preserve\">"
                            + Escapar(c.Value.Texto) + "</t></is></c>");
                    }
                }
                sb.Append("</row>");
            }
            sb.Append("</sheetData>");

            if (combinadas.Count > 0)
            {
                sb.Append("<mergeCells count=\"" + combinadas.Count + "\">");
                foreach (string rango in combinadas)
                    sb.Append("<mergeCell ref=\"" + rango + "\"/>");
                sb.Append("</mergeCells>");
            }

            sb.Append("<pageMargins left=\"0.6\" right=\"0.6\" top=\"0.7\" bottom=\"0.7\" header=\"0.3\" footer=\"0.3\"/>");
            sb.Append("<pageSetup orientation=\"portrait\" fitToWidth=\"1\" fitToHeight=\"0\"/>");
            sb.Append("</worksheet>");
            return sb.ToString();
        }

        // fila 1, columna 1 -> "A1"; columna 27 -> "AA"
        private static string Referencia(int fila, int columna)
        {
            string letras = "";
            while (columna > 0)
            {
                int resto = (columna - 1) % 26;
                letras = (char)('A' + resto) + letras;
                columna = (columna - 1) / 26;
            }
            return letras + fila;
        }

        // caracteres especiales de XML (&, <, >, comillas) y se quitan los de control, que XML no acepta
        private static string Escapar(string texto)
        {
            StringBuilder limpio = new StringBuilder();
            foreach (char c in texto)
            {
                if (c >= ' ' || c == '\t' || c == '\n' || c == '\r')
                    limpio.Append(c);
            }
            return SecurityElement.Escape(limpio.ToString());
        }

        // --- partes fijas del archivo ---

        private const string TIPOS = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">
<Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>
<Default Extension=""xml"" ContentType=""application/xml""/>
<Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/>
<Override PartName=""/xl/worksheets/sheet1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>
<Override PartName=""/xl/styles.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml""/>
</Types>";

        private const string RELACIONES = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/>
</Relationships>";

        private const string RELACIONES_LIBRO = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet1.xml""/>
<Relationship Id=""rId2"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"" Target=""styles.xml""/>
</Relationships>";

        // colores del sistema: verde del menú (466F2D), verde de los encabezados (4F7332), verde clarito de las filas
        // alternas (F1F5E9) y los mismos colores de alerta del inicio (verde, amarillo y rojo).
        // el formato 164 muestra 89,4 % (el número se guarda como 89.375, no como 0.89375)
        private const string ESTILOS = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<styleSheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"">
<numFmts count=""1""><numFmt numFmtId=""164"" formatCode=""0.0&quot; %&quot;""/></numFmts>
<fonts count=""9"">
<font><sz val=""11""/><color rgb=""FF393939""/><name val=""Calibri""/><family val=""2""/></font>
<font><b/><sz val=""16""/><color rgb=""FFFFFFFF""/><name val=""Calibri""/><family val=""2""/></font>
<font><i/><sz val=""10""/><color rgb=""FF5F6B52""/><name val=""Calibri""/><family val=""2""/></font>
<font><b/><sz val=""12""/><color rgb=""FF466F2D""/><name val=""Calibri""/><family val=""2""/></font>
<font><b/><sz val=""11""/><color rgb=""FFFFFFFF""/><name val=""Calibri""/><family val=""2""/></font>
<font><b/><sz val=""11""/><color rgb=""FF393939""/><name val=""Calibri""/><family val=""2""/></font>
<font><b/><sz val=""11""/><color rgb=""FF3E7B31""/><name val=""Calibri""/><family val=""2""/></font>
<font><b/><sz val=""11""/><color rgb=""FF7A5200""/><name val=""Calibri""/><family val=""2""/></font>
<font><b/><sz val=""11""/><color rgb=""FFB02A19""/><name val=""Calibri""/><family val=""2""/></font>
</fonts>
<fills count=""10"">
<fill><patternFill patternType=""none""/></fill>
<fill><patternFill patternType=""gray125""/></fill>
<fill><patternFill patternType=""solid""><fgColor rgb=""FF466F2D""/><bgColor indexed=""64""/></patternFill></fill>
<fill><patternFill patternType=""solid""><fgColor rgb=""FF4F7332""/><bgColor indexed=""64""/></patternFill></fill>
<fill><patternFill patternType=""solid""><fgColor rgb=""FFFFFFFF""/><bgColor indexed=""64""/></patternFill></fill>
<fill><patternFill patternType=""solid""><fgColor rgb=""FFF1F5E9""/><bgColor indexed=""64""/></patternFill></fill>
<fill><patternFill patternType=""solid""><fgColor rgb=""FFE2EFDA""/><bgColor indexed=""64""/></patternFill></fill>
<fill><patternFill patternType=""solid""><fgColor rgb=""FFFFF3CD""/><bgColor indexed=""64""/></patternFill></fill>
<fill><patternFill patternType=""solid""><fgColor rgb=""FFFDE2DE""/><bgColor indexed=""64""/></patternFill></fill>
<fill><patternFill patternType=""solid""><fgColor rgb=""FFEAECDA""/><bgColor indexed=""64""/></patternFill></fill>
</fills>
<borders count=""3"">
<border><left/><right/><top/><bottom/><diagonal/></border>
<border><left style=""thin""><color rgb=""FFDCDCD2""/></left><right style=""thin""><color rgb=""FFDCDCD2""/></right><top style=""thin""><color rgb=""FFDCDCD2""/></top><bottom style=""thin""><color rgb=""FFDCDCD2""/></bottom><diagonal/></border>
<border><left/><right/><top/><bottom style=""medium""><color rgb=""FF466F2D""/></bottom><diagonal/></border>
</borders>
<cellStyleXfs count=""1""><xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0""/></cellStyleXfs>
<cellXfs count=""19"">
<xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0""/>
<xf numFmtId=""0"" fontId=""1"" fillId=""2"" borderId=""0"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyAlignment=""1""><alignment vertical=""center"" indent=""1""/></xf>
<xf numFmtId=""0"" fontId=""2"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1"" applyAlignment=""1""><alignment vertical=""center""/></xf>
<xf numFmtId=""0"" fontId=""3"" fillId=""0"" borderId=""2"" xfId=""0"" applyFont=""1"" applyBorder=""1"" applyAlignment=""1""><alignment vertical=""center""/></xf>
<xf numFmtId=""0"" fontId=""4"" fillId=""3"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center"" wrapText=""1""/></xf>
<xf numFmtId=""0"" fontId=""0"" fillId=""4"" borderId=""1"" xfId=""0"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment vertical=""center""/></xf>
<xf numFmtId=""0"" fontId=""0"" fillId=""5"" borderId=""1"" xfId=""0"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment vertical=""center""/></xf>
<xf numFmtId=""3"" fontId=""0"" fillId=""4"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>
<xf numFmtId=""3"" fontId=""0"" fillId=""5"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>
<xf numFmtId=""164"" fontId=""6"" fillId=""6"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>
<xf numFmtId=""164"" fontId=""7"" fillId=""7"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>
<xf numFmtId=""164"" fontId=""8"" fillId=""8"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>
<xf numFmtId=""0"" fontId=""6"" fillId=""6"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>
<xf numFmtId=""0"" fontId=""7"" fillId=""7"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>
<xf numFmtId=""0"" fontId=""8"" fillId=""8"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>
<xf numFmtId=""0"" fontId=""5"" fillId=""9"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment vertical=""center""/></xf>
<xf numFmtId=""0"" fontId=""5"" fillId=""9"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment vertical=""center""/></xf>
<xf numFmtId=""3"" fontId=""5"" fillId=""9"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>
<xf numFmtId=""0"" fontId=""2"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1"" applyAlignment=""1""><alignment vertical=""top"" wrapText=""1""/></xf>
</cellXfs>
<cellStyles count=""1""><cellStyle name=""Normal"" xfId=""0"" builtinId=""0""/></cellStyles>
</styleSheet>";
    }
}
