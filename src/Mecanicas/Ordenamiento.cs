using System.Collections.Generic;

namespace Cabral_FROGGER.Datos
{
    /// <summary>
    /// Ordenamiento y busqueda hechos a mano (sin List.Sort ni OrderBy).
    /// </summary>
    internal static class Ordenamiento
    {
        /// <summary>
        /// Ordenamiento por INSERCION: deja la lista de mayor a menor puntaje.
        /// Cada usuario se "inserta" en el lugar que le toca dentro de la parte
        /// que ya esta ordenada.
        /// </summary>
        public static void OrdenarPorPuntaje(List<Usuario> lista)
        {
            for (int i = 1; i < lista.Count; i++)
            {
                Usuario actual = lista[i];
                int j = i - 1;

                // Corre hacia la derecha a los que tienen menos puntaje
                while (j >= 0 && lista[j].Puntaje < actual.Puntaje)
                {
                    lista[j + 1] = lista[j];
                    j--;
                }

                lista[j + 1] = actual;
            }
        }

        /// <summary>
        /// BUSQUEDA BINARIA: devuelve el puesto (1 = el mejor) que ocupa un puntaje
        /// en una lista ya ordenada de mayor a menor. Si hay empate, comparten puesto.
        /// </summary>
        public static int PosicionEnRanking(List<Usuario> ordenada, int puntaje)
        {
            // Busca el primer lugar donde el puntaje de la lista es menor o igual
            int izquierda = 0;
            int derecha = ordenada.Count;

            while (izquierda < derecha)
            {
                int medio = (izquierda + derecha) / 2;

                if (ordenada[medio].Puntaje > puntaje)
                    izquierda = medio + 1;      // el puesto esta mas a la derecha
                else
                    derecha = medio;            // el puesto esta en el medio o a la izquierda
            }

            // "izquierda" = cantidad de usuarios con mejor puntaje
            return izquierda + 1;
        }
    }
}