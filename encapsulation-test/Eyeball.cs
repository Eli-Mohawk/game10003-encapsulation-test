using MohawkGame2D;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace encapsulation_test
{
    public class Eyeball
    {
        public float radius = 50.0f;
        public Color pupilColor = Color.Black;
        public Vector2 position = new Vector2(0, 0);
        public bool isClosed = false;

        public void Setup()
        {

        }

        public void Update()
        {
            DrawEyeball();
        }

        void DrawEyeball()
        {
            Draw.LineSize = 1;
            Draw.LineColor = Color.Black;
            Draw.FillColor = Color.White;

            Draw.Circle(position, radius);

            if (isClosed)
            {
                Draw.Circle(position, radius);
                return;
            }

            Vector2 mouseDirection = Input.GetMousePosition() - position;

            float pupilRadius = radius / 2.0f;

            Draw.FillColor = pupilColor;

            if (mouseDirection.Length() > radius - pupilRadius)
            {
                Vector2 pupilPosition = (radius / 2.0f) * Vector2.Normalize(mouseDirection);

                pupilPosition += position;

                Draw.Circle(pupilPosition, pupilRadius);
            }
            else
            {
                Draw.Circle(Input.GetMousePosition(), pupilRadius);
            }

        }
    }
}
