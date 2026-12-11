using Cabral_FROGGER.Objetos;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Cabral_FROGGER.Mecanicas
{
    /// <summary>
    /// Lleva el puntaje: 100 puntos por cada carril nuevo que alcanza la rana
    /// y 1000 por llegar a la meta. Tambien dibuja el marcador en pantalla.
    /// </summary>
    internal class Puntaje
    {
        public int CarrilesPasados { get; private set; }
        public const int PuntosPorCarril = 100;
        public const int PuntosPorMeta = 1000;

        // Posicion del marcador (esquina superior izquierda)
        private static readonly Vector2 Posicion = new Vector2(8, 4);

        // Fila mas lejana a la que llego la rana en este intento.
        // Va bajando porque la meta esta arriba (fila 0).
        private int filaMasAlta;

        public int Total { get; private set; }

        public Puntaje(int filaInicio)
        {
            filaMasAlta = filaInicio;
        }

        /// <summary>
        /// Suma puntos solo cuando la rana llega a una fila mas adelantada
        /// que todas las anteriores: ir y volver no da puntos de mas.
        /// </summary>
        public void Actualizar(Rana rana)
        {
            if (rana.Fila < filaMasAlta)
            {
                int carrilesNuevos = filaMasAlta - rana.Fila;
                Total += CarrilesPasados += carrilesNuevos;
                filaMasAlta = rana.Fila;
            }
        }

        public void SumarMeta()
        {
            Total += CarrilesPasados += filaMasAlta;
        }

        /// <summary>Se llama cuando la rana vuelve al inicio (muerte o reinicio del juego).</summary>
        public void ReiniciarProgreso(int filaInicio)
        {
            filaMasAlta = filaInicio;
        }

        public void Draw(SpriteBatch spriteBatch, SpriteFont fuente)
        {
            string texto = "Puntaje: " + Total;

            // Sombra negra para que se lea sobre cualquier fondo
            spriteBatch.DrawString(fuente, texto, Posicion + new Vector2(1, 1), Color.Black);
            spriteBatch.DrawString(fuente, texto, Posicion, Color.White);
        }
    }
}