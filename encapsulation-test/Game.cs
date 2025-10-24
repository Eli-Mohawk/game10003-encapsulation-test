using encapsulation_test;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        Eyeball eye1 = new Eyeball();
        Eyeball eye2 = new Eyeball();

        // Eyeball[] eyeballs = new Eyeball[10]; // makes an array of Eyeball (10 is how many)

        public void Setup()
        {
            Window.SetTitle("Eyeballs");
            Window.SetSize(600, 600);
            Window.TargetFPS = 60;

            /* for (i = 0; i < eyeballS; i++) // spawns an eye from the array until its made all of them (10)
               {
                    
               }
            */


            eye1.pupilColor = Color.Blue;
            eye2.pupilColor = Color.Green;

            eye1.position = new Vector2(150, 150);
            eye2.position = new Vector2(300, 150);

            eye1.Setup();
            eye2.Setup();
        }

        public void Update()
        {
            Window.ClearBackground(Color.White);

            eye1.Update();
            eye2.Update();
        }
    }

}