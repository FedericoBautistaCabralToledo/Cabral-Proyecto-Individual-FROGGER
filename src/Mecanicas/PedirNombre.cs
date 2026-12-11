using System.Collections.Generic;
using System.Text;
using Cabral_FROGGER.Datos;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Cabral_FROGGER.Mecanicas
{
    /// <summary>
    /// Pantalla inicial donde el jugador escribe su nombre.
    /// Recibe las letras que va tipeando (evento TextInput de la ventana),
    /// avisa cuando apreta Enter y muestra el ranking de los mejores puntajes.
    /// </summary>
    internal class PedirNombre
    {
        private const int MaxLetras = 15;
        private const int CantidadEnRanking = 5;

        private string nombre = "";

        /// <summary>True cuando el jugador confirmo su nombre con Enter.</summary>
        public bool Terminado { get; private set; }

        public string Nombre => nombre.Trim();

        /// <summary>Se llama cada vez que el jugador aprieta una tecla de texto.</summary>
        public void AlEscribir(char caracter, Keys tecla)
        {
            if (tecla == Keys.Enter)
            {
                // No se acepta un nombre vacio
                if (Nombre.Length > 0)
                    Terminado = true;
            }
            else if (tecla == Keys.Back)
            {
                if (nombre.Length > 0)
                    nombre = nombre.Substring(0, nombre.Length - 1);
            }
            else if (nombre.Length < MaxLetras && EsValido(caracter))
            {
                nombre += caracter;
            }
        }

        /// <summary>
        /// Solo letras, numeros, espacio y guion bajo, sin acentos ni enie:
        /// la fuente del juego no tiene esos caracteres y daria error al dibujarlos.
        /// </summary>
        private bool EsValido(char c)
        {
            bool esAscii = c >= ' ' && c <= '~';
            return esAscii && (char.IsLetterOrDigit(c) || c == '_' || c == ' ');
        }

        /// <param name="mensaje">Aviso bajo el nombre (usuario nuevo, bienvenida, etc.).</param>
        /// <param name="ranking">Usuarios ya ordenados de mayor a menor puntaje.</param>
        public void Draw(SpriteBatch spriteBatch, SpriteFont fuente, int ancho,
                         string mensaje, List<Usuario> ranking)
        {
            DibujarCentrado(spriteBatch, fuente, "Ingresa tu nombre", ancho, 70, Color.White);
            DibujarCentrado(spriteBatch, fuente, nombre + "_", ancho, 110, Color.Yellow);
            DibujarCentrado(spriteBatch, fuente, mensaje, ancho, 155, Color.LightGreen);
            DibujarCentrado(spriteBatch, fuente, "Enter para jugar", ancho, 195, Color.Gray);

            DibujarCentrado(spriteBatch, fuente, "Mejores puntajes", ancho, 270, Color.White);

            int cantidad = System.Math.Min(CantidadEnRanking, ranking.Count);
            for (int i = 0; i < cantidad; i++)
            {
                string linea = (i + 1) + ". " + ranking[i].Nombre + "  " + ranking[i].Puntaje;
                DibujarCentrado(spriteBatch, fuente, linea, ancho, 310 + i * 30, Color.LightGray);
            }
        }

        private void DibujarCentrado(SpriteBatch spriteBatch, SpriteFont fuente,
                                     string texto, int ancho, float y, Color color)
        {
            texto = Limpiar(texto);
            Vector2 tamano = fuente.MeasureString(texto);
            spriteBatch.DrawString(fuente, texto, new Vector2((ancho - tamano.X) / 2f, y), color);
        }

        // Reemplaza lo que la fuente no puede dibujar (por ejemplo, nombres cargados a mano en la base)
        private string Limpiar(string texto)
        {
            StringBuilder limpio = new StringBuilder();
            foreach (char c in texto)
                limpio.Append(c >= ' ' && c <= '~' ? c : '?');
            return limpio.ToString();
        }
    }
}