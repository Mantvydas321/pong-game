using Microsoft.VisualBasic.Devices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pong;

public class PlayerPaddle : Paddle
{
	public override void Update(GameTime gameTime, KeyboardState keyboardState, Ball ball)
	{
		if (keyboardState.IsKeyDown(Keys.Down) && Y + Height < _screenHeight)
		{
			Y = Y + Speed;
		}
		else if (keyboardState.IsKeyDown(Keys.Up) && Y > 0)
		{
			Y = Y - Speed;
		}
		
	}
}
