using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Cabral_FROGGER.Objetos
{

    /// Un obstaculo individual (un auto). Se mueve en horizontal con una velocidad
    /// propia. El carril es quien decide cuando entra y cuando vuelve a la cola.

    internal class Obstaculo
    {
        private readonly Texture2D textura;
        private float x;                    // posicion en pixeles (float para movimiento suave)

        public int Fila { get; }            // carril (fila de la matriz)
        public float Velocidad { get; }     // pixeles por segundo; negativa = hacia la izquierda

        public Obstaculo(Texture2D textura, int fila, float velocidad)
        {
            this.textura = textura;
            Fila = fila;
            Velocidad = velocidad;
        }

        /// Caja de colision, un poco mas chica que la celda para que sea justa.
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

        /// Lo ubica justo afuera de la pantalla, del lado por el que va a entrar.
        public void Colocar(int anchoMapa)
        {
            x = Velocidad > 0 ? -Mapa.TamanoCelda : anchoMapa;
        }

        /// True cuando ya cruzo toda la pantalla y salio por el otro lado.
        public bool SalioDelMapa(int anchoMapa)
        {
            return Velocidad > 0 ? x > anchoMapa : x < -Mapa.TamanoCelda;
        }

        public void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            x += Velocidad * dt;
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
