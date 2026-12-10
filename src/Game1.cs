using Cabral_FROGGER.Objetos;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CabralFrogger
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        private Mapa mapa;
        private Rana rana;

        protected override void Initialize()
        {
            mapa = new Mapa();
            _graphics.PreferredBackBufferWidth = mapa.Ancho;   // 832
            _graphics.PreferredBackBufferHeight = mapa.Alto;   // 704
            _graphics.ApplyChanges();
            base.Initialize();
        }

        private Obstaculos obstaculos;

        private Troncos troncos;

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            mapa.LoadContent(Content);
            rana = new Rana(Content.Load<Texture2D>("Rana"), mapa.CeldaInicio());

            obstaculos = new Obstaculos();
            obstaculos.LoadContent(Content);
            obstaculos.Crear(mapa);

            troncos = new Troncos();
            troncos.LoadContent(Content);
            troncos.Crear(mapa);
        }

        protected override void Update(GameTime gameTime)
        {
            rana.Update(Keyboard.GetState(), mapa);

            bool viva = troncos.Update(gameTime, mapa, rana);
            obstaculos.Update(gameTime, mapa);

            if (!viva || obstaculos.Colisiona(rana))
                rana.Reiniciar(mapa.CeldaInicio());

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();
            mapa.Draw(_spriteBatch);
            troncos.Draw(_spriteBatch);      // sobre el agua
            obstaculos.Draw(_spriteBatch);
            rana.Draw(_spriteBatch);         // siempre encima de todo
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}