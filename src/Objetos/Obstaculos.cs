using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Cabral_FROGGER.Objetos
{

    /// Administra todos los obstaculos: los crea en las filas de calle,
    /// los actualiza, los dibuja y detecta choques con la rana.

    internal class Obstaculos
    {
        // Velocidad aleatoria de cada obstaculo (pixeles por segundo)
        private const float VelocidadMinima = 90f;
        private const float VelocidadMaxima = 350f;

        // Cuantos obstaculos hay por carril
        private const int ObstaculosPorCarril = 3;

        private readonly List<Obstaculo> lista = new List<Obstaculo>();
        private readonly Random azar = new Random();
        private Texture2D[] variantes;

        /// Carga las 3 variantes del obstaculo (obstaculo1, obstaculo2, obstaculo3).
        public void LoadContent(ContentManager content)
        {
            variantes = new Texture2D[3];
            for (int i = 0; i < variantes.Length; i++)
            {
                variantes[i] = content.Load<Texture2D>("Auto" + (i + 1));
            }
        }

        /// Crea los obstaculos en cada fila del mapa que sea calle.
        public void Crear(Mapa mapa)
        {
            lista.Clear();
            int carril = 0;

            for (int fila = 0; fila < mapa.Filas; fila++)
            {
                if (mapa.ObtenerTipo(new Point(0, fila)) != Mapa.Calle)
                    continue;

                // Los carriles alternan de direccion: derecha, izquierda, derecha...
                int direccion = (carril % 2 == 0) ? 1 : -1;
                int separacion = mapa.Ancho / ObstaculosPorCarril;

                for (int i = 0; i < ObstaculosPorCarril; i++)
                {
                    float x = i * separacion + azar.Next(0, Mapa.TamanoCelda);
                    float velocidad = direccion * (VelocidadMinima +
                        (float)azar.NextDouble() * (VelocidadMaxima - VelocidadMinima));
                    Texture2D textura = variantes[azar.Next(variantes.Length)];

                    lista.Add(new Obstaculo(textura, fila, x, velocidad));
                }

                carril++;
            }
        }

        public void Update(GameTime gameTime, Mapa mapa)
        {
            foreach (Obstaculo obstaculo in lista)
            {
                obstaculo.Update(gameTime, mapa.Ancho);
            }
        }

        /// True si algun obstaculo toca a la rana.
        public bool Colisiona(Rana rana)
        {
            Rectangle cajaRana = rana.Hitbox;

            foreach (Obstaculo obstaculo in lista)
            {
                if (obstaculo.Hitbox.Intersects(cajaRana))
                    return true;
            }
            return false;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (Obstaculo obstaculo in lista)
            {
                obstaculo.Draw(spriteBatch);
            }
        }
    }
}
