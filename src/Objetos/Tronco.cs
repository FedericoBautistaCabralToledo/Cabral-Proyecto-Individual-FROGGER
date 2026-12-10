using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Cabral_FROGGER.Objetos
{
    /// <summary>
    /// Un tronco que flota en el agua. Se mueve en horizontal y, si la rana
    /// esta encima, la lleva con el. Al salir de la pantalla reaparece del otro lado.
    /// </summary>
    internal class Tronco
    {
        private readonly Texture2D textura;
        private float x;                    // posicion en pixeles

        public int Fila { get; }            // carril (fila de la matriz)
        public int LargoCeldas { get; }     // cuantas celdas de ancho ocupa
        public float Velocidad { get; }     // pixeles por segundo; negativa = hacia la izquierda

        private int AnchoPixeles => LargoCeldas * Mapa.TamanoCelda;

        public Tronco(Texture2D textura, int fila, int largoCeldas, float x, float velocidad)
        {
            this.textura = textura;
            Fila = fila;
            LargoCeldas = largoCeldas;
            this.x = x;
            Velocidad = velocidad;
        }

        /// <summary>Zona del tronco sobre la que la rana puede pararse.</summary>
        public Rectangle Hitbox => new Rectangle(
            (int)x, Fila * Mapa.TamanoCelda, AnchoPixeles, Mapa.TamanoCelda);

        public void Update(GameTime gameTime, int anchoMapa)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            x += Velocidad * dt * 2;

            // Si se sale por un lado, reaparece por el otro
            if (Velocidad > 0 && x > anchoMapa)
                x = -AnchoPixeles;
            else if (Velocidad < 0 && x < -AnchoPixeles)
                x = anchoMapa;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(textura, Hitbox, Color.White);
        }
    }
}