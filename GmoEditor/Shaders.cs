using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK;
using OpenTK.Graphics.OpenGL4;

namespace GmoEditor
{
    public class Shader
    {
        private int ProgramId;
        private Dictionary<string, int> Variables;
        public Shader(string name)
        {
            string Dir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Resources\\Shaders\\";

            string vertexSource = File.ReadAllText($"{Dir}{name}.vs");
            string fragmentSource = File.ReadAllText($"{Dir}{name}.fs");

            int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fragmentShader, fragmentSource);
            GL.CompileShader(fragmentShader);
            int vertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vertexShader, vertexSource);
            GL.CompileShader(vertexShader);
            ProgramId = GL.CreateProgram();
            GL.AttachShader(ProgramId, vertexShader);
            GL.AttachShader(ProgramId, fragmentShader);
            GL.LinkProgram(ProgramId);
            GL.ValidateProgram(ProgramId);
            GL.BindFragDataLocation(ProgramId, 0, "finalColor");
            GL.DeleteShader(fragmentShader);
            GL.DeleteShader(vertexShader);
            Variables = new Dictionary<string, int>();
        }
        public void Add(string name)
        {
            Variables.Add(name, GL.GetUniformLocation(ProgramId, name));
        }
        public void Set(string name, Matrix4 m)
        {
            GL.UniformMatrix4(Variables[name], false, ref m);
        }
        public void Set(string name, Matrix4[] m)
        {
            GL.UniformMatrix4(Variables[name], m.Length, false, ref m[0].Row0.X);
        }
        public void Set(string name, int i)
        {
            GL.Uniform1(Variables[name], i);
        }
        public void Set(string name, int[] i)
        {
            GL.Uniform1(Variables[name], i.Length, i);
        }
        public void Set(string name, float f)
        {
            GL.Uniform1(Variables[name], f);
        }
        public void Set(string name, float[] f)
        {
            GL.Uniform1(Variables[name], f.Length, f);
        }
        public void Set(string name, Vector4 v)
        {
            GL.Uniform4(Variables[name], ref v);
        }
        public void Set(string name, Vector3 v)
        {
            GL.Uniform3(Variables[name], ref v);
        }
        public void Set(string name, Vector2 v)
        {
            GL.Uniform2(Variables[name], ref v);
        }
        public void Bind()
        {
            GL.UseProgram(ProgramId);
        }
    }
}
