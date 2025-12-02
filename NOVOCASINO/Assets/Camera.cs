using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NOVOCASINO.Assets
{
    public class Camera3DIsometric
    {
        private Vector3 eye;
        private Vector3 target;
        private Vector3 up;
        private Vector2 rotation;

        private const int MOVE_STEP = 1;
        public Camera3DIsometric(Vector3 eye, Vector3 target, Vector3 up)
        {
            this.eye = eye;
            this.target = target;
            this.up = up;
        }
        public Camera3DIsometric(float eyeX, float eyeY, float eyeZ, float targetX, float targetY, float targetZ, float upX, float upY, float upZ)
        {
            eye = new Vector3(eyeX, eyeY, eyeZ);
            target = new Vector3(targetX, targetY, targetZ);
            up = new Vector3(upX, upY, upZ);
        }
        public void SetCameraPos()
        {
            Matrix4 camera = Matrix4.LookAt(eye, target, up);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref camera);
        }

        public void MoveForward()
        {
            eye.Z -= MOVE_STEP;
            target.Z -= MOVE_STEP;
            SetCameraPos();
        }
        public void MoveBackward()
        {
            eye.Z += MOVE_STEP;
            target.Z += MOVE_STEP;
            SetCameraPos();
        }
        public void MoveLeft()
        {
            eye.X -= MOVE_STEP;
            target.X -= MOVE_STEP;
            SetCameraPos();
        }
        public void MoveRight()
        {
            eye.X += MOVE_STEP;
            target.X += MOVE_STEP;
            SetCameraPos();
        }
        public void MoveUp()
        {
            eye.Y += MOVE_STEP;
            target.Y += MOVE_STEP;
            SetCameraPos();
        }
        public void MoveDown()
        {
            eye.Y -= MOVE_STEP;
            target.Y -= MOVE_STEP;
            SetCameraPos();
        }
        public Vector3 GetEye()
        {
            return eye;

        }
        public Vector3 GetTarget()
        {
            return target;
        }
        public Vector3 GetUp()
        {
            return up;
        }
    }
}
