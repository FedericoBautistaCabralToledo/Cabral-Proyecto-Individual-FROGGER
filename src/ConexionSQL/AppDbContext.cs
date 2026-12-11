using Microsoft.EntityFrameworkCore;

namespace Cabral_FROGGER.Datos
{
    /// <summary>Representa la conexion con la base "frogger".</summary>
    internal class AppDbContext : DbContext
    {
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Partida> Partidas => Set<Partida>();

        // XAMPP: usuario root, sin contraseña, puerto 3306
        private const string connectionString =
            "Server=127.0.0.1;Port=3306;Database=frogger;User ID=root;Password=;";

        private static ServerVersion serverVersion;   // se detecta una sola vez

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (serverVersion == null)
                serverVersion = ServerVersion.AutoDetect(connectionString);

            optionsBuilder.UseMySql(connectionString, serverVersion);
        }
    }
}