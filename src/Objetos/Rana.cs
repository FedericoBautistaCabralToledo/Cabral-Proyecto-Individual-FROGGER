using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Cabral_FROGGER.Objetos
{
    /// <summary>
    /// La rana salta de a una celda por cada pulsacion de tecla.
    /// Su posicion horizontal se guarda en pixeles (X) para poder ser
    /// arrastrada por los troncos; la fila (Y) siempre es un numero de carril.
    /// </summary>
    internal class Rana
    {
        private readonly Texture2D textura;
        private KeyboardState tecladoAnterior;

        /// <summary>Posicion horizontal en pixeles (borde izquierdo de la rana).</summary>
        public float X { get; private set; }

        /// <summary>Fila de la matriz donde esta la rana.</summary>
        public int Fila { get; private set; }

        /// <summary>Cantidad de saltos dados (para las estadisticas).</summary>
        public int Saltos { get; private set; }

        /// <summary>Celda mas cercana (X = columna, Y = fila).</summary>
        public Point Celda => new Point((int)Math.Round(X / Mapa.TamanoCelda), Fila);

        /// <summary>Punto central de la rana, usado para saber si esta sobre un tronco.</summary>
        public Point Centro => new Point(
            (int)X + Mapa.TamanoCelda / 2,
            Fila * Mapa.TamanoCelda + Mapa.TamanoCelda / 2);

        /// <summary>Caja de colision de la rana (un poco mas chica que la celda).</summary>
        public Rectangle Hitbox
        {
            get
            {
                const int margen = 8;
                return new Rectangle(
                    (int)X + margen,
                    Fila * Mapa.TamanoCelda + margen,
                    Mapa.TamanoCelda - margen * 2,
                    Mapa.TamanoCelda - margen * 2);
            }
        }

        public Rana(Texture2D textura, Point celdaInicial)
        {
            this.textura = textura;
            Reiniciar(celdaInicial);
        }

        /// <summary>Devuelve la rana a una celda (por ejemplo al morir).</summary>
        public void Reiniciar(Point celdaInicial)
        {
            X = celdaInicial.X * Mapa.TamanoCelda;
            Fila = celdaInicial.Y;
        }

        public void Update(KeyboardState teclado, Mapa mapa)
        {
            if (Presionada(teclado, Keys.Up)) Mover(new Point(0, -1), mapa);
            else if (Presionada(teclado, Keys.Down)) Mover(new Point(0, 1), mapa);
            else if (Presionada(teclado, Keys.Left)) Mover(new Point(-1, 0), mapa);
            else if (Presionada(teclado, Keys.Right)) Mover(new Point(1, 0), mapa);

            tecladoAnterior = teclado;
        }

        /// <summary>True solo en el frame en que la tecla pasa de suelta a apretada.</summary>
        private bool Presionada(KeyboardState actual, Keys tecla)
        {
            return actual.IsKeyDown(tecla) && tecladoAnterior.IsKeyUp(tecla);
        }

        /// <summary>Salta una celda si el destino esta dentro del mapa.</summary>
        private void Mover(Point direccion, Mapa mapa)
        {
            int nuevaFila = Fila + direccion.Y;
            float nuevaX = X + direccion.X * Mapa.TamanoCelda;

            if (nuevaFila < 0 || nuevaFila >= mapa.Filas)
                return;
            if (nuevaX < 0 || nuevaX > mapa.Ancho - Mapa.TamanoCelda)
                return;

            Fila = nuevaFila;
            X = nuevaX;
            Saltos++;

            // En tierra firme la rana se vuelve a alinear con la grilla
            if (mapa.ObtenerTipo(new Point(0, Fila)) != Mapa.Agua)
                X = (float)Math.Round(X / Mapa.TamanoCelda) * Mapa.TamanoCelda;
        }

        /// <summary>Desplaza la rana (lo usa el tronco que la lleva).</summary>
        public void Transportar(float desplazamiento)
        {
            X += desplazamiento*2;
        }

        /// <summary>True si la rana fue arrastrada fuera de los bordes del mapa.</summary>
        public bool FueraDelMapa(Mapa mapa)
        {
            return X < -Mapa.TamanoCelda / 2f
                || X > mapa.Ancho - Mapa.TamanoCelda / 2f;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Rectangle destino = new Rectangle(
                (int)X, Fila * Mapa.TamanoCelda,
                Mapa.TamanoCelda, Mapa.TamanoCelda);

            spriteBatch.Draw(textura, destino, Color.White);
        }
    }
}