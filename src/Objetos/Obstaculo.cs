using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Cabral_FROGGER.Objetos
{
    /// <summary>
    /// Un obstaculo individual. Se mueve en horizontal por su carril
    /// con una velocidad propia y reaparece del otro lado al salir de la pantalla.
    /// </summary>
    internal class Obstaculo
    {
        private readonly Texture2D textura;
        private float x;                    // posicion en pixeles (float para movimiento suave)

        public int Fila { get; }            // carril (fila de la matriz)
        public float Velocidad { get; }     // pixeles por segundo; negativa = hacia la izquierda

        public Obstaculo(Texture2D textura, int fila, float x, float velocidad)
        {
            this.textura = textura;
            Fila = fila;
            this.x = x;
            Velocidad = velocidad;
        }

        /// <summary>Caja de colision, un poco mas chica que la celda para que sea justa.</summary>
        public Rectangle Hitbox
        {
            get
            {
                const int margen = 8;
                return new Rectangle(
                    (int)x + margen,
                    Fila * Mapa.TamanoCelda + margen,
                    Mapa.TamanoCelda - margen * 2,
                    Mapa.TamanoCelda - margen * 2);
            }
        }

        public void Update(GameTime gameTime, int anchoMapa)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            x += Velocidad * dt;

            // Si se sale por un lado, reaparece por el otro
            if (Velocidad > 0 && x > anchoMapa)
                x = -Mapa.TamanoCelda;
            else if (Velocidad < 0 && x < -Mapa.TamanoCelda)
                x = anchoMapa;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Rectangle destino = new Rectangle(
                (int)x, Fila * Mapa.TamanoCelda,
                Mapa.TamanoCelda, Mapa.TamanoCelda);

            // Se asume que el PNG mira hacia la derecha: se espeja si va hacia la izquierda
            SpriteEffects efecto = Velocidad < 0
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;

            spriteBatch.Draw(textura, destino, null, Color.White, 0f, Vector2.Zero, efecto, 0f);
        }
    }
}