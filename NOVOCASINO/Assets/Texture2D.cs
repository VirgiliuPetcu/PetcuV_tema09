using OpenTK.Graphics.OpenGL;
using System;

using System.Drawing;
using System.Drawing.Imaging;
using System.IO;


namespace NOVOCASINO.Assets
{
    public class Texture2D
    {
        Bitmap image;
        int textureID;
        bool isLoaded = false;

        public Texture2D(string path) {
            Console.WriteLine(path);
            
      
            try {
                image = new Bitmap(Directory.GetCurrentDirectory()+ "\\..\\..\\" +  path);
                isLoaded = true;
            }
            catch (FileNotFoundException e) {
                Console.WriteLine("Invalid Path -> Failed to Load Image!\n");
                isLoaded = false;
            }
            catch (Exception e) {
                Console.WriteLine("Failed to Load Image!\n" + e.Message);
                isLoaded = false;
            }
            if (isLoaded) { 
                textureID = GL.GenTexture();
                GL.ActiveTexture(TextureUnit.Texture0);
                GL.BindTexture((TextureTarget)TextureTarget2d.Texture2D, textureID);
                BitmapData data = image.LockBits(new Rectangle(0, 0, image.Width, image.Height),
                    System.Drawing.Imaging.ImageLockMode.ReadOnly,
                    System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                GL.TexImage2D(TextureTarget.Texture2D,0,PixelInternalFormat.Rgba,image.Width,image.Height,0,OpenTK.Graphics.OpenGL.PixelFormat.Bgra,PixelType.UnsignedByte,data.Scan0);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToBorder);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToBorder);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureBorderColor, new float[]{ 173.0f/255f,216.0f/255f,230.0f/255f,1.0f});
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter,(int)TextureMinFilter.Nearest);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            }
        }

        public int GetID()
        {
            return textureID;
        }



    }
}
