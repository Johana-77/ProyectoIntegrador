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

        // superficie mínima (aproximada, en m²) que se acepta para una parcela (R-23).
        // VALOR PROVISIONAL: confirmar con la ingeniera / la ONG; las parcelas registradas tienen 150 m²
        public const decimal SUPERFICIE_MINIMA_M2 = 10;

        // mínimo de plantines en una entrega: no se registra una entrega de 1 plantín (R-25).
        // VALOR PROVISIONAL: confirmar con la ingeniera / la ONG; en los datos cada entrega es de 40 plantines
        public const int PLANTINES_MINIMOS = 10;
    }
}
