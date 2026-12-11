using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Cabral_FROGGER.Datos;

namespace Cabral_FROGGER.Mecanicas
{
    /// <summary>
    /// Guarda y carga los usuarios en un archivo JSON.
    /// El archivo queda en la carpeta del juego: bin\Debug\net9.0-windows\usuarios.json
    /// </summary>
    internal static class Guardado
    {
        private static readonly string Ruta =
            Path.Combine(AppContext.BaseDirectory, "usuarios.json");

        /// <summary>Guarda la lista tal cual llega (hay que ordenarla antes).</summary>
        public static void Guardar(List<Usuario> usuariosOrdenados)
        {
            try
            {
                JsonSerializerOptions opciones = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(Ruta, JsonSerializer.Serialize(usuariosOrdenados, opciones));
            }
            catch (Exception)
            {
                // Si no se puede escribir el archivo, el juego sigue igual
            }
        }

        /// <summary>Lee los usuarios guardados. Si no hay archivo, devuelve una lista vacia.</summary>
        public static List<Usuario> Cargar()
        {
            try
            {
                if (!File.Exists(Ruta))
                    return new List<Usuario>();

                List<Usuario> usuarios =
                    JsonSerializer.Deserialize<List<Usuario>>(File.ReadAllText(Ruta));
                return usuarios ?? new List<Usuario>();
            }
            catch (Exception)
            {
                return new List<Usuario>();
            }
        }
    }
}