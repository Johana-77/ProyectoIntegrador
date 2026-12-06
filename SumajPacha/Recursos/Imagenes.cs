using System;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace SumajPacha.Presentacion
{
    // carga las imagenes de la carpeta Recursos
    // las imagenes van dentro del .exe (recurso incrustado), asi no se pierden si se copia el programa a otra compu
    public static class Imagenes
    {
        // devuelve la imagen con ese nombre de archivo, por ejemplo Imagenes.Cargar("fondo_login.png")
        // si no la encuentra devuelve null: la pantalla se ve sin esa imagen, pero el programa no se cae
        public static Image Cargar(string archivo)
        {
            Stream datos = Abrir(archivo);
            if (datos == null)
                return null;

            // el stream no se cierra porque la imagen lo sigue usando mientras se muestra
            return Image.FromStream(datos);
        }

        // icono de las ventanas (la hoja de Sumaj Pacha)
        public static Icon Icono()
        {
            Stream datos = Abrir("sumajpacha.ico");
            if (datos == null)
                return null;

            return new Icon(datos);
        }

        // busca el archivo dentro del .exe; en el .csproj cada imagen se guarda con el nombre "Recursos.archivo"
        private static Stream Abrir(string archivo)
        {
            return Assembly.GetExecutingAssembly().GetManifestResourceStream("Recursos." + archivo);
        }
    }
}
