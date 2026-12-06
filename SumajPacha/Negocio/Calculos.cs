namespace SumajPacha.Presentacion
{
    // calculos del modelo matematico (seccion 4 del documento tecnico)
    // supervivencia = plantas vivas / plantines entregados * 100
    public static class Calculos
    {
        public const double UMBRAL_MEDIO = 81; // menos de 81% es alerta media
        public const double UMBRAL_ALTO = 72; // menos de 72% es alerta alta
        public const int DIAS_ENTRE_VISITAS = 15; // cada cuantos dias se visita una parcela

        // kg de CO2 que se evitan por cada kg cosechado en el huerto (valor de referencia)
        public const double FACTOR_CO2 = 0.5;

        // CO2 evitado al usar abono organico en lugar de urea (H-14), igual que la consulta 7 de 03_consultas.sql:
        // CO2 = superficie con abono (m2) * 0,030 kg de urea por m2 * 0,20 kg de carbono por kg de urea * 44/12
        public const double UREA_POR_M2 = 0.030; // dosis de referencia de urea (kg/m2)
        public const double CARBONO_EN_UREA = 0.20; // fraccion de carbono de la urea
        public const double CO2_POR_CARBONO = 44.0 / 12.0; // kg de CO2 por kg de carbono

        // si no hay plantines entregados la supervivencia no esta definida (no se divide entre 0):
        // devuelve 0 y quien la usa revisa antes con HayDatos (H-12)
        public static double Supervivencia(int vivas, int entregados)
        {
            if (entregados <= 0)
                return 0;
            return vivas * 100.0 / entregados;
        }

        // true si hay plantines entregados y la supervivencia se puede calcular
        public static bool HayDatos(int entregados)
        {
            return entregados > 0;
        }

        public static string NivelAlerta(double supervivencia)
        {
            if (supervivencia < UMBRAL_ALTO)
                return "ALTO";
            if (supervivencia < UMBRAL_MEDIO)
                return "MEDIO";
            return "";
        }

        // umbral que corresponde a cada nivel de alerta: ALTO = 72 %, MEDIO = 81 % (H-11)
        public static double UmbralDe(string nivel)
        {
            if (nivel == "ALTO")
                return UMBRAL_ALTO;
            return UMBRAL_MEDIO;
        }

        // redondea a 2 decimales igual que SQL Server (80,625 -> 80,63), no al par como Math.Round (H-02)
        public static decimal Redondear(double valor)
        {
            return Math.Round((decimal)valor, 2, MidpointRounding.AwayFromZero);
        }

        // kg de CO2 que se evitan en la superficie que recibio abono organico
        public static double Co2Evitado(decimal superficieConAbono)
        {
            return (double)superficieConAbono * UREA_POR_M2 * CARBONO_EN_UREA * CO2_POR_CARBONO;
        }
    }
}
