using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Cabral_FROGGER.Objetos
{
    /// <summary>
    /// Representa el escenario como una matriz: cada fila es un carril
    /// y cada celda tiene un tipo (pasto, calle, agua o meta).
    /// </summary>
    internal class Mapa
    {
        // Tamaño en pixeles de cada celda (los PNG se escalan a este tamaño)
        public const int TamanoCelda = 32;

        // Tipos de celda (sirven como indice en el arreglo de texturas)
        public const int Pasto = 0;
        public const int Calle = 1;
        public const int Agua = 2;
        public const int Meta = 3;

        private const int CantidadColumnas = 20;

        // Tipo de cada fila, de arriba hacia abajo
        private static readonly int[] TipoPorFila =
        {
            Meta,                       // 0: llegada
            Agua, Agua, Agua,Agua, Agua, Agua,// 1-3: rio
            Pasto,                      // 4: descanso
            Calle, Calle, Calle, Calle,Calle, Calle, Calle, Calle, // 5-8: carretera
            Pasto, Pasto                // 9-10: inicio
        };

        private readonly int[,] celdas;
        private Texture2D[] texturas;

        public int Filas => celdas.GetLength(0);
        public int Columnas => celdas.GetLength(1);
        public int Ancho => Columnas * TamanoCelda;
        public int Alto => Filas * TamanoCelda;

        public Mapa()
        {
            celdas = new int[TipoPorFila.Length, CantidadColumnas];
            CargarCeldas();
        }

        /// <summary>Llena la matriz segun el tipo de cada fila.</summary>
        private void CargarCeldas()
        {
            for (int fila = 0; fila < Filas; fila++)
            {
                for (int col = 0; col < Columnas; col++)
                {
                    celdas[fila, col] = TipoPorFila[fila];
                }
            }
        }

        /// <summary>Carga los PNG desde el Content (nombres sin extension).</summary>
        public void LoadContent(ContentManager content)
        {
            texturas = new Texture2D[4];
            texturas[Pasto] = content.Load<Texture2D>("Pasto");
            texturas[Calle] = content.Load<Texture2D>("Calle");
            texturas[Agua] = content.Load<Texture2D>("Agua");
            texturas[Meta] = content.Load<Texture2D>("Meta");
        }

        /// <summary>Devuelve true si la celda existe dentro de la matriz.</summary>
        public bool EstaDentro(Point celda)
        {
            return celda.X >= 0 && celda.X < Columnas
                && celda.Y >= 0 && celda.Y < Filas;
        }

        /// <summary>Tipo de la celda indicada (columna = X, fila = Y).</summary>
        public int ObtenerTipo(Point celda)
        {
            return celdas[celda.Y, celda.X];
        }

        /// <summary>Celda donde empieza la rana: fila de abajo, columna central.</summary>
        public Point CeldaInicio()
        {
            return new Point(Columnas / 2, Filas - 1);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            for (int fila = 0; fila < Filas; fila++)
            {
                for (int col = 0; col < Columnas; col++)
                {
                    Rectangle destino = new Rectangle(
                        col * TamanoCelda, fila * TamanoCelda,
                        TamanoCelda, TamanoCelda);

                    spriteBatch.Draw(texturas[celdas[fila, col]], destino, Color.White);
                }
            }
        }
    }
}