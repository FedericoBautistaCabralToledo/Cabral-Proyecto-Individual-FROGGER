using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Cabral_FROGGER.Objetos
{
    /// <summary>
    /// Un carril de la calle. Usa una COLA (Queue) con los autos que esperan
    /// para entrar: cada cierto tiempo saca el primero (Dequeue) y lo pone en la calle,
    /// y cuando un auto sale de la pantalla vuelve al final de la cola (Enqueue).
    /// </summary>
    internal class CarrilCalle
    {
        // Cada cuantos segundos entra un auto nuevo (se sortea entre estos valores)
        private const float IntervaloMinimo = 0.8f;
        private const float IntervaloMaximo = 2.5f;

        private readonly Queue<Obstaculo> enEspera = new Queue<Obstaculo>();
        private readonly List<Obstaculo> enCalle = new List<Obstaculo>();
        private readonly Random azar;

        private float temporizador;
        private float intervalo;

        public CarrilCalle(Random azar)
        {
            this.azar = azar;
            SortearIntervalo();
        }

        /// <summary>Pone un auto al final de la cola de espera.</summary>
        public void AgregarAEspera(Obstaculo auto)
        {
            enEspera.Enqueue(auto);
        }

        public void Update(GameTime gameTime, int anchoMapa)
        {
            temporizador += (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Si ya paso el tiempo y hay autos esperando, entra el primero de la fila
            if (temporizador >= intervalo && enEspera.Count > 0)
            {
                Obstaculo siguiente = enEspera.Dequeue();
                siguiente.Colocar(anchoMapa);
                enCalle.Add(siguiente);

                temporizador = 0f;
                SortearIntervalo();
            }

            // Se recorre al reves para poder sacar autos de la lista sin problemas
            for (int i = enCalle.Count - 1; i >= 0; i--)
            {
                Obstaculo auto = enCalle[i];
                auto.Update(gameTime);

                if (auto.SalioDelMapa(anchoMapa))
                {
                    enCalle.RemoveAt(i);
                    enEspera.Enqueue(auto);     // vuelve al final de la cola para reciclarse
                }
            }
        }

        /// <summary>True si algun auto de este carril toca la caja indicada.</summary>
        public bool Colisiona(Rectangle caja)
        {
            foreach (Obstaculo auto in enCalle)
            {
                if (auto.Hitbox.Intersects(caja))
                    return true;
            }
            return false;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (Obstaculo auto in enCalle)
            {
                auto.Draw(spriteBatch);
            }
        }

        private void SortearIntervalo()
        {
            intervalo = IntervaloMinimo +
                (float)azar.NextDouble() * (IntervaloMaximo - IntervaloMinimo);
        }
    }
}