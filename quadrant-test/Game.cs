// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        // Place your variables here:


        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetTitle("quad");
            Window.SetSize(600, 600);
            Window.TargetFPS = 60;
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.White);

            Draw.LineSize = 0;
            Draw.FillColor = Color.Green;
            if (Input.GetMouseX() < 300 && Input.GetMouseY() < 300)
            {
                Draw.Rectangle(new Vector2(0, 0), new Vector2(300, 300));
            }

            Draw.LineSize = 3;
            Draw.LineColor = Color.Black;
            Draw.LineSharp(new Vector2(300, 0), new Vector2(300, 600));
            Draw.LineSharp(new Vector2(0, 300), new Vector2(600, 300));


        }
    }

}
