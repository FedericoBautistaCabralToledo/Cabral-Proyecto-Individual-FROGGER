using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Cabral_FROGGER.Objetos
{
    /// <summary>
    /// Administra los troncos del rio: los crea en las filas de agua, los mueve,
    /// lleva a la rana cuando esta encima y detecta si cae al agua.
    /// </summary>
    internal class Troncos
    {
        // Velocidad aleatoria de cada carril del rio (pixeles por segundo)
        private const float VelocidadMinima = 50f;
        private const float VelocidadMaxima = 130f;

        private const int TroncosPorCarril = 3;
        private const int LargoMinimo = 2;   // en celdas
        private const int LargoMaximo = 3;   // en celdas

        private readonly List<Tronco> lista = new List<Tronco>();
        private readonly Random azar = new Random();
        private Texture2D textura;

        public void LoadContent(ContentManager content)
        {
            textura = content.Load<Texture2D>("tronco");
        }

        /// <summary>Crea los troncos en cada fila del mapa que sea agua.</summary>
        public void Crear(Mapa mapa)
        {
            lista.Clear();
            int carril = 0;

            for (int fila = 0; fila < mapa.Filas; fila++)
            {
                if (mapa.ObtenerTipo(new Point(0, fila)) != Mapa.Agua)
                    continue;

                // Los carriles alternan de direccion
                int direccion = (carril % 2 == 0) ? 1 : -1;

                // Un carril entero comparte velocidad: asi los troncos nunca se
                // pisan ni se abren huecos imposibles de cruzar
                float velocidad = direccion * (VelocidadMinima +
                    (float)azar.NextDouble() * (VelocidadMaxima - VelocidadMinima));

                int separacion = mapa.Ancho / TroncosPorCarril;
                int desfase = azar.Next(0, Mapa.TamanoCelda);

                for (int i = 0; i < TroncosPorCarril; i++)
                {
                    int largo = azar.Next(LargoMinimo, LargoMaximo + 1);
                    float x = i * separacion + desfase;

                    lista.Add(new Tronco(textura, fila, largo, x, velocidad));
                }

                carril++;
            }
        }

        /// <summary>
        /// Mueve los troncos y lleva a la rana si esta sobre uno.
        /// Devuelve false si la rana cayo al agua o fue arrastrada fuera del mapa.
        /// </summary>
        public bool Update(GameTime gameTime, Mapa mapa, Rana rana)
        {
            bool enAgua = mapa.ObtenerTipo(new Point(0, rana.Fila)) == Mapa.Agua;

            // Primero se mira que tronco hay debajo de la rana, antes de moverlos
            Tronco bajoLaRana = enAgua ? ObtenerBajo(rana) : null;

            foreach (Tronco tronco in lista)
            {
                tronco.Update(gameTime, mapa.Ancho);
            }

            if (!enAgua)
                return true;        // tierra firme: no pasa nada

            if (bajoLaRana == null)
                return false;       // agua sin tronco: la rana se ahoga

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            rana.Transportar(bajoLaRana.Velocidad * dt);

            return !rana.FueraDelMapa(mapa);
        }

        /// <summary>Devuelve el tronco que tiene el centro de la rana encima, o null.</summary>
        private Tronco ObtenerBajo(Rana rana)
        {
            Point centro = rana.Centro;

            foreach (Tronco tronco in lista)
            {
                if (tronco.Hitbox.Contains(centro))
                    return tronco;
            }
            return null;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (Tronco tronco in lista)
            {
                tronco.Draw(spriteBatch);
            }
        }
    }
}