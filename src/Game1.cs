using System.Collections.Generic;
using System.Diagnostics;
using Cabral_FROGGER.Datos;
using Cabral_FROGGER.Mecanicas;
using Cabral_FROGGER.Objetos;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CabralFrogger
{
    public class Game1 : Game
    {
        private enum Estado { PidiendoNombre, Jugando }

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Mapa mapa;
        private Rana rana;
        private Obstaculos obstaculos;
        private Troncos troncos;
        private Puntaje puntaje;
        private SpriteFont fuente;

        private Estado estado = Estado.PidiendoNombre;
        private PedirNombre pedirNombre = new PedirNombre();

        // Usuarios de la base: ranking ordenado por puntaje y arbol para buscar por nombre
        private List<Usuario> ranking = new List<Usuario>();
        private ArbolUsuarios arbol = new ArbolUsuarios();

        // Estadisticas de la partida
        private Stopwatch cronometro = new Stopwatch();
        private int muertes;
        private int totalGuardado;   // puntaje que ya esta guardado en la base

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            // Las letras tipeadas van a la pantalla de nombre
            Window.TextInput += (s, e) =>
            {
                if (estado == Estado.PidiendoNombre)
                    pedirNombre.AlEscribir(e.Character, e.Key);
            };

            // Al cerrar el juego (Escape o la X de la ventana) se guarda todo
            Exiting += (s, e) =>
            {
                GuardarProgreso();
                ActualizarArchivo();
            };
        }

        protected override void Initialize()
        {
            mapa = new Mapa();
            _graphics.PreferredBackBufferWidth = mapa.Ancho;
            _graphics.PreferredBackBufferHeight = mapa.Alto;
            _graphics.ApplyChanges();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            fuente = Content.Load<SpriteFont>("Fuente");

            mapa.LoadContent(Content);
            rana = new Rana(Content.Load<Texture2D>("Rana"), mapa.CeldaInicio());

            obstaculos = new Obstaculos();
            obstaculos.LoadContent(Content);
            obstaculos.Crear(mapa);

            troncos = new Troncos();
            troncos.LoadContent(Content);
            troncos.Crear(mapa);

            puntaje = new Puntaje(rana.Fila);

            CargarUsuarios();
        }

        /// <summary>
        /// Trae los usuarios de la base (o del archivo, si la base no responde),
        /// arma el ranking ordenado y genera el arbol de busqueda.
        /// </summary>
        private void CargarUsuarios()
        {
            List<Usuario> usuarios = BaseDatos.ObtenerUsuarios();

            if (usuarios.Count == 0)
                usuarios = Guardado.Cargar();

            ranking = new List<Usuario>(usuarios);
            Ordenamiento.OrdenarPorPuntaje(ranking);

            arbol = new ArbolUsuarios();
            foreach (Usuario usuario in usuarios)
                arbol.Insertar(usuario);
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (estado == Estado.PidiendoNombre)
            {
                if (pedirNombre.Terminado)
                    EmpezarPartida();

                base.Update(gameTime);
                return;
            }

            rana.Update(Keyboard.GetState(), mapa);

            bool viva = troncos.Update(gameTime, mapa, rana);
            obstaculos.Update(gameTime, mapa);

            if (!viva || obstaculos.Colisiona(rana))
            {
                // Murio: vuelve al inicio y el puntaje recuerda hasta donde habia llegado
                muertes++;
                rana.Reiniciar(mapa.CeldaInicio());
                GuardarProgreso();
            }
            else if (mapa.ObtenerTipo(new Point(0, rana.Fila)) == Mapa.Meta)
            {
                // Llego a la meta: bonus y el juego arranca de nuevo
                puntaje.SumarMeta();
                GuardarProgreso();
                ReiniciarJuego();
            }
            else
            {
                puntaje.Actualizar(rana);

                // Si gano puntos (paso un carril nuevo), se guarda el avance
                if (puntaje.Total != totalGuardado)
                    GuardarProgreso();
            }

            base.Update(gameTime);
        }

        /// <summary>Registra al usuario en la base y arranca el cronometro.</summary>
        private void EmpezarPartida()
        {
            BaseDatos.IniciarSesion(pedirNombre.Nombre);
            Window.Title = BaseDatos.Ultimo;   // muestra si la base respondio bien

            cronometro.Start();
            estado = Estado.Jugando;
        }

        /// <summary>Deja todo como al principio, conservando el puntaje acumulado.</summary>
        private void ReiniciarJuego()
        {
            rana.Reiniciar(mapa.CeldaInicio());
            obstaculos.Crear(mapa);
            troncos.Crear(mapa);
            puntaje.ReiniciarProgreso(rana.Fila);
        }

        /// <summary>
        /// Guarda el avance de la partida en la base. Se llama al ganar puntos,
        /// al morir, al llegar a la meta y al cerrar el juego, asi no se pierde
        /// nada aunque se corte la ejecucion de golpe.
        /// </summary>
        private void GuardarProgreso()
        {
            if (estado != Estado.Jugando)
                return;

            BaseDatos.GuardarPartida(
                puntaje.Total,
                rana.Saltos,
                puntaje.CarrilesPasados,
                muertes,
                (int)cronometro.Elapsed.TotalSeconds);

            totalGuardado = puntaje.Total;
            Window.Title = BaseDatos.Ultimo;   // si hay un error, se ve en el titulo
        }

        /// <summary>Deja el archivo de usuarios actualizado y ordenado por puntaje.</summary>
        private void ActualizarArchivo()
        {
            if (estado != Estado.Jugando)
                return;

            List<Usuario> usuarios = BaseDatos.ObtenerUsuarios();
            if (usuarios.Count > 0)
            {
                Ordenamiento.OrdenarPorPuntaje(usuarios);
                Guardado.Guardar(usuarios);
            }
        }

        /// <summary>Mensaje de la pantalla de nombre: usa el arbol para buscar al usuario.</summary>
        private string MensajeNombre()
        {
            if (pedirNombre.Nombre.Length == 0)
                return "";

            Usuario usuario = arbol.Buscar(pedirNombre.Nombre);
            if (usuario == null)
                return "Usuario nuevo";

            int puesto = Ordenamiento.PosicionEnRanking(ranking, usuario.Puntaje);
            return "Bienvenido de nuevo - Puesto " + puesto + " - Record " + usuario.Puntaje;
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();

            if (estado == Estado.PidiendoNombre)
            {
                pedirNombre.Draw(_spriteBatch, fuente, mapa.Ancho, MensajeNombre(), ranking);
            }
            else
            {
                mapa.Draw(_spriteBatch);
                troncos.Draw(_spriteBatch);      // sobre el agua
                obstaculos.Draw(_spriteBatch);
                rana.Draw(_spriteBatch);         // encima de todo lo del escenario
                puntaje.Draw(_spriteBatch, fuente);
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}