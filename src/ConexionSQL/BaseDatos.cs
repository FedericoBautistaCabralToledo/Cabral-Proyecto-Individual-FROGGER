using System;
using System.Collections.Generic;
using System.Linq;

namespace Cabral_FROGGER.Datos
{
    /// <summary>
    /// Puente entre el juego y la base "frogger" (XAMPP).
    /// Si la base no esta disponible, el juego no se cae: se guarda el
    /// mensaje de error en "Ultimo" y se sigue jugando.
    /// </summary>
    internal static class BaseDatos
    {
        private static int usuarioId = 0;          // 0 = todavia no hay usuario activo
        private static int partidaId = 0;          // 0 = la partida actual todavia no se guardo
        private static int muertesYaSumadas = 0;   // muertes de esta partida ya sumadas al usuario

        /// <summary>Resultado de la ultima operacion (se puede mostrar en pantalla).</summary>
        public static string Ultimo = "La base no fue llamada todavia";

        /// <summary>Busca al usuario por nombre y, si no existe, lo crea.</summary>
        public static void IniciarSesion(string nombre)
        {
            partidaId = 0;
            muertesYaSumadas = 0;

            try
            {
                using (AppDbContext db = new AppDbContext())
                {
                    Usuario usuario = db.Usuarios.FirstOrDefault(u => u.Nombre == nombre);

                    if (usuario == null)
                    {
                        usuario = new Usuario { Nombre = nombre };
                        db.Usuarios.Add(usuario);
                        db.SaveChanges();
                    }

                    usuarioId = usuario.Id;
                }
                Ultimo = "BD OK: usuario " + nombre;
            }
            catch (Exception ex) { Error(ex); }
        }

        /// <summary>
        /// Guarda el avance de la partida actual. Se puede llamar muchas veces:
        /// la primera crea la fila en "partidas" y las siguientes la actualizan.
        /// Tambien actualiza el highscore y las muertes acumuladas del usuario.
        /// </summary>
        public static void GuardarPartida(int puntaje, int saltos, int carriles, int muertes, int segundos)
        {
            if (usuarioId == 0)
            {
                Ultimo = "BD: no hay usuario activo (partida no guardada)";
                return;
            }

            try
            {
                using (AppDbContext db = new AppDbContext())
                {
                    Partida partida = partidaId == 0 ? null : db.Partidas.Find(partidaId);

                    if (partida == null)
                    {
                        partida = new Partida { UsuarioId = usuarioId, Fecha = DateTime.Today };
                        db.Partidas.Add(partida);
                    }

                    partida.Puntaje = puntaje;
                    partida.Saltos = saltos;
                    partida.Carriles = carriles;
                    partida.Muertes = muertes;
                    partida.TiempoJugado = segundos;

                    Usuario usuario = db.Usuarios.Find(usuarioId);
                    if (usuario != null)
                    {
                        if (puntaje > usuario.Puntaje)
                            usuario.Puntaje = puntaje;
                        usuario.Muertes += muertes - muertesYaSumadas;
                    }

                    db.SaveChanges();
                    partidaId = partida.Id;
                }

                muertesYaSumadas = muertes;
                Ultimo = "BD OK: partida guardada (" + puntaje + " puntos)";
            }
            catch (Exception ex) { Error(ex); }
        }

        /// <summary>
        /// Devuelve todos los usuarios SIN ordenar: el ordenamiento (insercion o
        /// seleccion) lo hace el juego a mano, como pide la consigna.
        /// </summary>
        public static List<Usuario> ObtenerUsuarios()
        {
            try
            {
                using (AppDbContext db = new AppDbContext())
                {
                    return db.Usuarios.ToList();
                }
            }
            catch (Exception ex)
            {
                Error(ex);
                return new List<Usuario>();
            }
        }

        private static void Error(Exception ex)
        {
            Ultimo = "BD ERROR: " + ex.GetBaseException().Message;
        }
    }
}