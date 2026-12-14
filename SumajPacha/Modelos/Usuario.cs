namespace SumajPacha.Presentacion
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string NombreUsuario { get; set; }
        public string Contrasena { get; set; } // se guarda el hash, no la contraseña
        public string Rol { get; set; } // Administrador, Técnico o Consulta
        public string Descripcion { get; set; } // descripción del puesto; en la tabla USUARIO es la columna cargo (R-06)
        public bool Activo { get; set; }

        public string PrimerNombre()
        {
            return Nombre.Split(' ')[0];
        }

        // primera letra de las dos primeras palabras del nombre, ej: "Usuario Administrador" -> "UA"
        public string Iniciales()
        {
            if (string.IsNullOrWhiteSpace(Nombre))
                return "?";

            string[] partes = Nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length == 1)
                return partes[0].Substring(0, 1).ToUpper();

            return (partes[0].Substring(0, 1) + partes[1].Substring(0, 1)).ToUpper();
        }
    }
}