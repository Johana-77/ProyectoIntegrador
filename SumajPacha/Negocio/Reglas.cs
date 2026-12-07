namespace SumajPacha.Presentacion
{
    // datos fijos del proyecto que usan las pantallas; si alguno cambia, se cambia solo aquí
    public static class Reglas
    {
        // el sistema es solo para el proyecto Sumaj Pacha, así que el proyecto de una parcela
        // ya no se elige de una lista (R-21). Es el nombre que está en la tabla PROYECTO
        public const string PROYECTO = "Sumaj Pacha";

        // por ahora la ONG trabaja el proyecto solo en Melga (Sacaba), por eso la comunidad
        // ya no se elige: se muestra fija (R-16). Es el nombre que está en la tabla COMUNIDAD
        public const string COMUNIDAD = "Melga";
    }
}
