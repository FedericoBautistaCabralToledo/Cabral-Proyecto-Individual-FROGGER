using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Cabral_FROGGER.Objetos
{

    /// Administra los carriles de la calle: crea un CarrilCalle por cada fila de calle,
    /// los actualiza, los dibuja y detecta choques con la rana.

    internal class Obstaculos
    {
        // Velocidad aleatoria de cada auto (pixeles por segundo)
        private const float VelocidadMinima = 90f;
        private const float VelocidadMaxima = 350f;

        // Cuantos autos tiene cada carril en total (esperando en la cola o circulando)
        private const int AutosPorCarril = 5;

        private readonly List<CarrilCalle> carriles = new List<CarrilCalle>();
        private readonly Random azar = new Random();
        private Texture2D[] variantes;

        /// Carga las 3 variantes del auto (Auto1, Auto2, Auto3).
        public void LoadContent(ContentManager content)
        {
            variantes = new Texture2D[3];
            for (int i = 0; i < variantes.Length; i++)
            {
                variantes[i] = content.Load<Texture2D>("Auto" + (i + 1));
            }
        }

        /// Crea un carril por cada fila de calle y le llena la cola de espera.
        public void Crear(Mapa mapa)
        {
            carriles.Clear();
            int numeroCarril = 0;

            for (int fila = 0; fila < mapa.Filas; fila++)
            {
                if (mapa.ObtenerTipo(new Point(0, fila)) != Mapa.Calle)
                    continue;

                // Los carriles alternan de direccion: derecha, izquierda, derecha...
                int direccion = (numeroCarril % 2 == 0) ? 1 : -1;
                CarrilCalle carril = new CarrilCalle(azar);

                for (int i = 0; i < AutosPorCarril; i++)
                {
                    float velocidad = direccion * (VelocidadMinima +
                        (float)azar.NextDouble() * (VelocidadMaxima - VelocidadMinima));
                    Texture2D textura = variantes[azar.Next(variantes.Length)];

                    carril.AgregarAEspera(new Obstaculo(textura, fila, velocidad));
                }

                carriles.Add(carril);
                numeroCarril++;
            }
        }

        public void Update(GameTime gameTime, Mapa mapa)
        {
            foreach (CarrilCalle carril in carriles)
            {
                carril.Update(gameTime, mapa.Ancho);
            }
        }

        /// True si algun auto toca a la rana.
        public bool Colisiona(Rana rana)
        {
            Rectangle cajaRana = rana.Hitbox;

            foreach (CarrilCalle carril in carriles)
            {
                if (carril.Colisiona(cajaRana))
                    return true;
            }
            return false;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (CarrilCalle carril in carriles)
            {
                carril.Draw(spriteBatch);
            }
        }
    }
}
