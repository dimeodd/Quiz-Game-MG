using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Objects.Collisions
{
    public class Segment
    {
        public Vector2 P1 { get; set; }
        public Vector2 P2 { get; set; }

        public Segment(Vector2 p1, Vector2 p2)
        {
            P1 = p1;
            P2 = p2;
        }
    }
}
