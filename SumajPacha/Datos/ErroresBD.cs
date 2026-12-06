using System;
using Microsoft.Data.SqlClient;

namespace SumajPacha.Presentacion
{
    // traduce los errores de SQL Server a mensajes claros para el personal de la ONG (E-07)
    // la usa Conexion.MostrarError, que es lo que llaman todas las pantallas en su catch al guardar,
    // así el mensaje es el mismo en todo el sistema y el programa no se cierra
    public static class ErroresBD
    {
        public static string MensajeAmigable(Exception ex)
        {
            // las validaciones propias del sistema (por ejemplo, un cultivo que no está en el catálogo)
            // ya vienen con un mensaje en español
            SqlException sql = ex as SqlException;
            if (sql == null)
                return ex.Message;

            switch (sql.Number)
            {
                case 547: // clave foránea o restricción CHECK
                    return "El dato no cumple una regla de la base de datos (por ejemplo, la cantidad debe ser mayor que 0 "
                        + "y la fecha no puede ser futura). Revise los valores e intente de nuevo.";

                case 2627: // restricción UNIQUE o clave primaria
                case 2601: // índice único
                    return "Ese registro ya existe. Revise que no esté repetido.";

                case 50000: // RAISERROR de los disparadores: no se borran entregas ni visitas
                    return sql.Message;

                case 4060: // la base SumajPachaDB no existe en el servidor
                    return "No se encontró la base SumajPachaDB. Ejecute los scripts 01 y 02 de la carpeta database.";

                case -2: // tiempo de espera agotado
                case -1: // no se encontró la instancia del servidor
                case 2: // el servicio no responde
                case 53: // no se encontró el servidor en la red
                    return "No se pudo conectar con SumajPachaDB. Verifique que el servicio SQL Server (SQLEXPRESS) esté iniciado.";

                default:
                    // no se muestran detalles técnicos a la persona usuaria; el código sirve para buscar la causa
                    return "Error de base de datos (código " + sql.Number + "). Avise al administrador.";
            }
        }
    }
}
