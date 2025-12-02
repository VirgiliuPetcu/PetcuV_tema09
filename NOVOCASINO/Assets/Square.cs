using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Collections.Generic;

namespace NOVOCASINO.Assets
{
    public class Square
    {
        private Color culoare;
        List<Vector3> coordlst;
        Texture2D texture = null;

        
        public int TextureIndex { get; set; } = 0; 
        public Coord2d[] CurrentCoords { get; set; } 

        public Square(Vector3 position, Color color, Texture2D texture)
        {
            Initialize();
            SetColor(color);
            this.texture = texture;
            Translate(position);
        }

        private void Initialize()
        {
            coordlst = new List<Vector3>();
            coordlst.Add(new Vector3(0, 0, 0));
            coordlst.Add(new Vector3(1, 0, 0));
            coordlst.Add(new Vector3(0, 1, 0));
            coordlst.Add(new Vector3(1, 1, 0));
        }

        public void SetColor(Color color) { culoare = color; }

        public void Translate(Vector3 vector)
        {
            for (int i = 0; i < coordlst.Count; i++) coordlst[i] += vector;
        }

        
        public void Draw()
        {
            if (texture != null && CurrentCoords != null)
            {
                GL.Color4(1.0f, 1.0f, 1.0f, 1.0f);
                GL.BindTexture(TextureTarget.Texture2D, texture.GetID());
                GL.Begin(PrimitiveType.Triangles);

                // Use the stored property CurrentCoords
                GL.TexCoord2(CurrentCoords[0].x, CurrentCoords[0].y); GL.Vertex3(coordlst[0]);
                GL.TexCoord2(CurrentCoords[1].x, CurrentCoords[1].y); GL.Vertex3(coordlst[1]);
                GL.TexCoord2(CurrentCoords[2].x, CurrentCoords[2].y); GL.Vertex3(coordlst[2]);

                GL.TexCoord2(CurrentCoords[3].x, CurrentCoords[3].y); GL.Vertex3(coordlst[3]);
                GL.TexCoord2(CurrentCoords[1].x, CurrentCoords[1].y); GL.Vertex3(coordlst[1]);
                GL.TexCoord2(CurrentCoords[2].x, CurrentCoords[2].y); GL.Vertex3(coordlst[2]);
                GL.End();
            }
        }
    }
}