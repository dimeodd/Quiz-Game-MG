global using Microsoft.Xna.Framework;
global using Microsoft.Xna.Framework.Graphics;
global using BoundingBox = GuessWordMG.Engine.Objects.Collisions.BoundingBox;
using GuessWordMG.Engine;
using GuessWordMG.States.Splash;
using System;

namespace GuessWordMG;
public static class Program
{
    private const int WIDTH = 640;
    private const int HEIGHT = 480;

    [STAThread]
    static void Main(string[] args)
    {
        using (var game = new MainGame(WIDTH, HEIGHT, new SplashState()))
        {
            //game.IsFixedTimeStep = true;
            //game.TargetElapsedTime = TimeSpan.FromMilliseconds(1000f / 30);
            game.Run();

        }
    }
}
