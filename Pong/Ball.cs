using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Pong;

public class Ball
{
	public const int Height = 15;
	public const int Width = 15;
	public const double Speed = 4.0;

	public double X { get; set; }
	public double Y { get; set; }
	private double _vx;
	private double _vy;
	public bool _alive;

	protected Color _color;
	protected Texture2D _texture;
	protected int _screenWidth;
	protected int _screenHeight;

	public void Initilize(int screenWidth, int screenHeight)
	{
		_screenWidth = screenWidth;
		_screenHeight = screenHeight;

		Reset();
	}

	private void Reset()
	{
		X = _screenWidth / 2;
		Y = _screenHeight / 2;

		double angle = Math.PI;
		_vx = Math.Cos(angle) * Speed;
		_vy = Math.Sin(angle) * Speed;
	}
	public void Update(GameTime gameTime, Paddle leftPaddle, Paddle rightPaddle, ref int scoreP1, ref int scoreP2)
	{
		X = _vx + X;
		Y = _vy + Y;

		if(Y + Height > _screenHeight)
		{
			_vy = -_vy;
		}
		if(X + Width > _screenWidth)
		{
			Reset();
			scoreP1++;
		}
		if(Y < 0) 
		{
			_vy = -_vy;
		}
        if (X < 0)
		{
			Reset();
			scoreP2++;
		}

		if(X < leftPaddle.X + Paddle.Width && Y + Height > leftPaddle.Y && Y < leftPaddle.Y + Paddle.Height && _vx < 0)
		{
			double centerPaddle = leftPaddle.Y + Paddle.Height / 2;
			double centerBall = Y + Height / 2;
			double delta = (centerPaddle - centerBall) / (Paddle.Height / 2);
			double angle = delta * Math.PI / 4;
			if(angle < 0)
			{
				angle += Math.PI * 2;

			}
			_vx = Math.Cos(angle) * Speed;
			_vy = -Math.Sin(angle) * Speed;
		}

		if (X + Width > rightPaddle.X && Y + Height > rightPaddle.Y && Y < rightPaddle.Y + Paddle.Height && _vx > 0)
		{
			double centerPaddle = rightPaddle.Y + Paddle.Height / 2;
			double centerBall = Y + Height / 2;
			double delta = (centerPaddle - centerBall) / (Paddle.Height / 2);
			double angle = delta * Math.PI / 4;
			if (angle < 0)
			{
				angle += Math.PI * 2;

			}
			_vx = -Math.Cos(angle) * Speed;
			_vy = -Math.Sin(angle) * Speed;
		}

	}
	public void LoadContent(GraphicsDevice graphicsDevice)
	{
		Texture2D pongTexture = new Texture2D(graphicsDevice, 1, 1);
		Color[] colorData = { Color.White };
		pongTexture.SetData<Color>(colorData);
		_texture = pongTexture;
		_color = Color.White;
	}
	public void Draw(SpriteBatch spriteBatch)
	{
		Rectangle rect = new Rectangle((int)X, (int)Y, Width, Height);
		spriteBatch.Draw(_texture, rect, _color);
	}
}
