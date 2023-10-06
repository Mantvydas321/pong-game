using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong;

public class AiPaddle : Paddle
{
	public override void Update(GameTime gameTime, KeyboardState keyboardState, Ball ball)
	{
		if (Y + Paddle.Height / 2 > ball.Y + Ball.Height / 2 && Y > 0)
		{
			Y = Y - Speed;
		}
		else if (Y + Paddle.Height / 2 < ball.Y + Ball.Height / 2 && Y + Height < _screenHeight)
		{
			Y = Y + Speed;
		}

	}
}
