// ... (imports)

using NOVOCASINO.Assets;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace NOVOCASINO
{
    public partial class Form1 : Form
    {
        
        Coord2d[] coordinatesPlum = {
    new Coord2d(0.0f,  1.0f),   // Top-Left
    new Coord2d(0.33f, 1.0f),   // Top-Right
    new Coord2d(0.0f,  0.66f),  // Bottom-Left
    new Coord2d(0.33f, 0.66f)   // Bottom-Right
};

       
        Coord2d[] coordinatesDiamond = {
    new Coord2d(0.33f, 1.0f),
    new Coord2d(0.66f, 1.0f),
    new Coord2d(0.33f, 0.66f),
    new Coord2d(0.66f, 0.66f)
};

       
        Coord2d[] coordinatesBell = {
    new Coord2d(0.66f, 1.0f),
    new Coord2d(1.0f,  1.0f),
    new Coord2d(0.66f, 0.66f),
    new Coord2d(1.0f,  0.66f)
};


     
        Coord2d[] coordinatesWaterMelon = {
    new Coord2d(0.0f,  0.66f),
    new Coord2d(0.33f, 0.66f),
    new Coord2d(0.0f,  0.33f),
    new Coord2d(0.33f, 0.33f)
};

     
        Coord2d[] coordinatesSeven = {
    new Coord2d(0.33f, 0.66f),
    new Coord2d(0.66f, 0.66f),
    new Coord2d(0.33f, 0.33f),
    new Coord2d(0.66f, 0.33f)
};

     
        Coord2d[] coordinatesCherry = {
    new Coord2d(0.66f, 0.66f),
    new Coord2d(1.0f,  0.66f),
    new Coord2d(0.66f, 0.33f),
    new Coord2d(1.0f,  0.33f)
};


        
        Coord2d[] coordinatesLemon = {
    new Coord2d(0.0f,  0.33f),
    new Coord2d(0.33f, 0.33f),
    new Coord2d(0.0f,  0.0f),
    new Coord2d(0.33f, 0.0f)
};

        
        Coord2d[] coordinatesQuad = {
    new Coord2d(0.33f, 0.33f),
    new Coord2d(0.66f, 0.33f),
    new Coord2d(0.33f, 0.0f),
    new Coord2d(0.66f, 0.0f)
};

        
        Coord2d[] coordinatesHorseShoe = {
    new Coord2d(0.66f, 0.33f),
    new Coord2d(1.0f,  0.33f),
    new Coord2d(0.66f, 0.0f),
    new Coord2d(1.0f,  0.0f)
};

        Camera3DIsometric camera;
        List<Square> squares;
        Grid grid;
        Texture2D texture;
        List<Coord2d[]> coordList;
        Timer shuffleTimer;
        int shuffleCount;

       
        Randomizer rand = new Randomizer();

        public Form1()
        {
            InitializeComponent();

            GlControl1.Load += GlControl1_Load;
            GlControl1.Paint += GlControl1_Paint;

            shuffleTimer = new Timer();
            shuffleTimer.Interval = 100;
            shuffleTimer.Tick += ShuffleTimer_Tick;

            camera = new Camera3DIsometric(new Vector3(0, 2, -10), new Vector3(0, 0, 0), new Vector3(0, 1, 0));
            squares = new List<Square>();
            grid = new Grid();
            coordList = InitializeCordinates();
        }

        private List<Coord2d[]> InitializeCordinates()
        {
            List<Coord2d[]> list = new List<Coord2d[]>
                {
                coordinatesPlum,
                coordinatesDiamond,
                coordinatesBell,
                coordinatesWaterMelon,
                coordinatesSeven,
                coordinatesCherry,
                coordinatesLemon,
                coordinatesQuad,
                coordinatesHorseShoe
            };
            return list;
        }

        private void GlControl1_Load(object sender, EventArgs e)
        {
            GlControl1.MakeCurrent();
            GL.Enable(EnableCap.Texture2D);
            GL.ClearColor(Color.Black);
            GL.Enable(EnableCap.DepthTest);

            texture = new Texture2D("Textures\\Texture.jpg");

           
            for (int i = 0; i < 3; i++)
            {
                
                float xPos = (i - 1) * 2;
                var sq = new Square(new Vector3(xPos, 0, 0), Color.Red, texture);

               
                sq.CurrentCoords = coordList[0];
                sq.TextureIndex = 0;

                squares.Add(sq);
            }
        }

        private void GlControl1_Paint(Object sender, PaintEventArgs e)
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

          
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView((float)Math.PI / 4, (float)GlControl1.Width / (float)GlControl1.Height, 1, 255);
            Matrix4 LookAt = Matrix4.LookAt(camera.GetEye(), camera.GetTarget(), camera.GetUp());
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            GL.LoadMatrix(ref perspective);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();
            GL.LoadMatrix(ref LookAt);
            GL.Viewport(0, 0, GlControl1.Width, GlControl1.Height);

            grid.Draw();

           
            foreach (var square in squares)
            {
                square.Draw();
            }

            GlControl1.SwapBuffers();
        }

        private void ButonSlot_Click(object sender, EventArgs e)
        {
            label1.ForeColor = System.Drawing.Color.Black;
            label1.Text = "Asteapta!";
            shuffleCount = 0;
            shuffleTimer.Start();
        }

        private void ShuffleTimer_Tick(object sender, EventArgs e)
        {
            shuffleCount++;

            
            foreach (var square in squares)
            {
                int index = rand.RandomInt(0, coordList.Count - 1);

                
                square.TextureIndex = index;
                square.CurrentCoords = coordList[index];
            }

           
            GlControl1.Invalidate();

            if (shuffleCount > 10)
            {
                shuffleTimer.Stop();

                
                bool equal = true;
                int firstValue = squares[0].TextureIndex;

              
                for (int i = 1; i < squares.Count; i++)
                {
                    if (squares[i].TextureIndex != firstValue)
                    {
                        equal = false;
                        break;
                    }
                }

                if (equal)
                {
                    label1.ForeColor = System.Drawing.Color.Green;
                    label1.Text = "Ai Castigat!";
                }
                else
                {
                    label1.ForeColor = System.Drawing.Color.Red;
                    label1.Text = "Ai Pierdut!";
                }
            }
        }
    }
}