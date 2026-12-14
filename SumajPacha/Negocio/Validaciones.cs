namespace SumajPacha.Presentacion
{
    // reglas para revisar lo que se escribe en las pantallas antes de guardarlo
    public static class Validaciones
    {
        // en un nombre (de una persona o de un cultivo) van letras, con tildes y ñ, espacios
        // y los signos ' - . (por ejemplo "María-José" o "D'Arce"), pero no números (R-05)
        public static bool EsCaracterDeNombre(char c)
        {
            return char.IsLetter(c) || c == ' ' || c == '\'' || c == '-' || c == '.';
        }

        // revisa el texto completo, por si se pegó algo con números
        public static bool EsNombreValido(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            foreach (char c in texto)
            {
                if (!EsCaracterDeNombre(c))
                    return false;
            }
            return true;
        }
    }
}
