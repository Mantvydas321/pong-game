using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong;

public class Paddle
{
	public const double Speed = 2;
	public const int Height = 180;
	public const int Width = 20;

	public double X { get; set; }
	public double Y { get; set; }

	protected Color _color;
	protected Texture2D _texture;
	protected int _screenWidth;
	protected int _screenHeight;


	public virtual void Update(GameTime gameTime, KeyboardState keyboardState, Ball ball)
	{
	}
	public void LoadContent(GraphicsDevice graphicsDevice)
	{
		Texture2D pongTexture = new Texture2D(graphicsDevice, 1, 1);
		Color[] colorData = { Color.White };
		pongTexture.SetData<Color>(colorData);
		_texture = pongTexture;
		_color = Color.White;
		_screenWidth = graphicsDevice.PresentationParameters.BackBufferWidth;
		_screenHeight = graphicsDevice.PresentationParameters.BackBufferHeight;
	}
	public void Draw(SpriteBatch spriteBatch)
	{
		Rectangle rect = new Rectangle((int)X,(int)Y, Width, Height);
		spriteBatch.Draw(_texture, rect, _color);
	}
}
