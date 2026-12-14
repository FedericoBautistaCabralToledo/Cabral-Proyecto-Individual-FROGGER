using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cabral_FROGGER.Datos
{
    /// Una fila de la tabla "usuarios".
    [Table("usuarios")]
    internal class Usuario
    {
        [Key, Column("id_usuario")]
        public int Id { get; set; }

        [Column("Nombre_Usuario")]
        public string Nombre { get; set; }

        /// Mejor puntaje (highscore) del usuario.
        [Column("Puntaje")]
        public int Puntaje { get; set; }

        /// Muertes acumuladas de todas sus partidas.
        [Column("Muertes")]
        public int Muertes { get; set; }
    }

    /// Una fila de la tabla "partidas": el resultado de una partida jugada.
    [Table("partidas")]
    internal class Partida
    {
        [Key, Column("id_partida")]
        public int Id { get; set; }

        [Column("id_usuario")]
        public int UsuarioId { get; set; }

        [Column("TiempoJugado")]
        public int TiempoJugado { get; set; }       // en segundos

        [Column("Fecha", TypeName = "date")]
        public DateTime Fecha { get; set; }

        [Column("Puntaje")]
        public int Puntaje { get; set; }

        [Column("Saltos")]
        public int Saltos { get; set; }

        [Column("Carriles")]
        public int Carriles { get; set; }

        [Column("Muertes")]
        public int Muertes { get; set; }
    }
}
