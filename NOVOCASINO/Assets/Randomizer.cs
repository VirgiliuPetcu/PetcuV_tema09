using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NOVOCASINO.Assets
{
    public class Randomizer
    {


        Random rand;
        public Randomizer()
        {
            rand = new Random();
        }


        public Color RandomColor()
        {

            int red = rand.Next(0, 255);
            int green = rand.Next(0, 255);
            int blue = rand.Next(0, 255);
            return Color.FromArgb(red, green, blue);


        }
        public int RandomInt(int min, int max)
        {
            return rand.Next(min, max);
        }

    }
       
}
