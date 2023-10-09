using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Pong;

public class Game1 : Game
{
	private GraphicsDeviceManager _graphics;
	private SpriteBatch _spriteBatch;

	private int _screenWidth;
	private int _screenHeight;
	private PlayerPaddle _paddleLeft = new PlayerPaddle();
	private AiPaddle _paddleRight = new AiPaddle();
	private Ball _ball = new Ball();
	private int _scoreP1;
	private int _scoreP2;
	private SpriteFont font;

	public Game1()
	{
		_graphics = new GraphicsDeviceManager(this);
		Content.RootDirectory = "Content";
		IsMouseVisible = true;
	}

	protected override void Initialize()
	{
		_screenWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
		_screenHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;
		
		_paddleLeft.X = 20;
		_paddleLeft.Y = 100;
		
		_paddleRight.X = _screenWidth - 40;
		_paddleRight.Y = 100;

		_ball.Initilize(_screenWidth, _screenHeight);

		_scoreP1 = 0;
		_scoreP2 = 0;

		base.Initialize();
	}

	protected override void LoadContent()
	{
		_spriteBatch = new SpriteBatch(GraphicsDevice);
		_paddleLeft.LoadContent(GraphicsDevice);
		_paddleRight.LoadContent(GraphicsDevice);
		_ball.LoadContent(GraphicsDevice);

		font = Content.Load<SpriteFont>("Font");

	}

	protected override void Update(GameTime gameTime)
	{
		KeyboardState keyBoardState = Keyboard.GetState();
		if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyBoardState.IsKeyDown(Keys.Escape))
			Exit();
		_paddleLeft.Update(gameTime, keyBoardState, _ball);
		_paddleRight.Update(gameTime, keyBoardState, _ball);
		_ball.Update(gameTime, _paddleLeft, _paddleRight, ref _scoreP1, ref _scoreP2);

		base.Update(gameTime);

	}

	protected override void Draw(GameTime gameTime)
	{
		GraphicsDevice.Clear(Color.Black);
		_spriteBatch.Begin();
		_paddleRight.Draw(_spriteBatch);
		_paddleLeft.Draw(_spriteBatch);
		_ball.Draw(_spriteBatch);
		_spriteBatch.DrawString(font, $"{_scoreP1} - {_scoreP2}" , new Vector2(380, 20), Color.Red);
		_spriteBatch.End();


		base.Draw(gameTime);
	}
}