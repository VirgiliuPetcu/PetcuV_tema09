using OpenTK;
using OpenTK.Graphics.OpenGL;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NOVOCASINO.Assets
{
    public class Grid
    {
        private Color color;
        private bool visibility;

        private readonly Color GridColor = Color.WhiteSmoke;
        private const int GridStep = 10;
        private const int Units = 50;
        private const int Point_offset = GridStep * Units;
        private const int Micro_offset = 1;
        private int lineWidth = 2;

        public Grid()
        {
            color = GridColor;
            visibility = true;

        }


        public void ToggelVisibility()
        {
            visibility = !visibility;
        }

        public void Draw()
        {
            if (visibility)
            {

                GL.Begin(PrimitiveType.Lines);
                GL.LineWidth(lineWidth);
                GL.Color3(color);
                for (int i = -1 * GridStep * Units; i <= GridStep * Units; i += GridStep)
                {

                    GL.Vertex3(i + Micro_offset, 0, Point_offset);
                    GL.Vertex3(i + Micro_offset, 0, -1 * Point_offset);
                    GL.Vertex3(Point_offset, 0, i + Micro_offset);
                    GL.Vertex3(-1 * Point_offset, 0, i + Micro_offset);

                }

                GL.End();

            }



        }


    }
}
