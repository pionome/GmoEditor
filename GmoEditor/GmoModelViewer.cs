using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using PiosGmoLibrary;
using PiosGmoLibrary.GmoChunks;
using static PiosGmoLibrary.GmoEnums;
using static GmoEditor.GmoTree;
using System.Drawing.Imaging;
using System.Diagnostics;
using SN = System.Numerics;
using static GmoEditor.GmoTree.GmoModelTree;
using static PiosGmoLibrary.Functions;

namespace GmoEditor
{
    public class GmoModelViewer
    {
        private GLControl Control;
        private List<Mesh> Model;
        private List<Mesh> Current;
        private List<Mesh> MaterialPreviewMeshes;
        private static List<Texture> Textures = new();
        private static Shader ShaderProgram = new("shader");
        private static TrackBar AnimBar;
        private static Label FrameLbl;
        public GmoModelViewer(GLControl control, TrackBar animBar, Label frameLbl, string Resources, Color bgColor)
        {
            _BgColor = bgColor;
            AnimBar = animBar;
            AnimBar.ValueChanged += AnimBar_ValueChanged;
            FrameLbl = frameLbl;

            ShaderProgram.Add("projection");
            ShaderProgram.Add("view");
            ShaderProgram.Add("diffuse");
            ShaderProgram.Add("diffuseColor");
            ShaderProgram.Add("isTextured");
            ShaderProgram.Add("special");
            ShaderProgram.Add("onlyTexture");
            ShaderProgram.Add("ignoreTransparency");
            ShaderProgram.Add("ignoreLighting");
            //ShaderProgram.AddUniform("specular");
            //ShaderProgram.AddUniform("emission");
            ShaderProgram.Add("ambientColor");
            //ShaderProgram.AddUniform("reflection");
            //ShaderProgram.AddUniform("refraction");
            //ShaderProgram.AddUniform("bump");
            ShaderProgram.Add("texOffset");
            ShaderProgram.Add("texScale");


            ShaderProgram.Add("parentMatrix");

            ShaderProgram.Add("hasRigging");
            ShaderProgram.Add("boneMatrices");
            ShaderProgram.Add("inverseBindMatrices");

            ShaderProgram.Bind();

            Debug.WriteLine("GL_VERSION: " + GL.GetString(StringName.Version));
            Debug.WriteLine("GL_SHADING_LANGAUGE_VERSION: " + GL.GetString(StringName.ShadingLanguageVersion));
            Debug.WriteLine("GL_RENDERER: " + GL.GetString(StringName.Renderer));
            Debug.WriteLine("GL_VENDOR: " + GL.GetString(StringName.Vendor));
            Control = control;
#pragma warning disable CS8622 // Nullability of reference types in type of parameter doesn't match the target delegate (possibly because of nullability attributes).
            Control.Paint += ModelViewerPaint;
            Control.Resize += ModelViewerResize;
            Control.PreviewKeyDown += OnPreviewKeyDown;
            Control.KeyDown += OnKeyDown;
            Control.MouseWheel += OnMouseScroll;
            Control.MouseMove += OnMouseMove;
#pragma warning restore CS8622 // Nullability of reference types in type of parameter doesn't match the target delegate (possibly because of nullability attributes).

            ignoreLighting = false;
            ignoreTransparency = false;
            Camera = new();
            RotateModels = true;
            Model = new();
            Bones = new();
            Current = new();
            Materials = new();
            MaterialPreviewMeshes = new();
            Textures = new();
            ModelBoundingSphere = new();
            CurrentBoundingSphere = new();
            AnimationTimer.Tick += AnimationTimer_Tick;
            LoadMaterialPreview(Resources);
            GL.ClearColor(_BgColor);
            GL.FrontFace(FrontFaceDirection.Ccw);
            GL.CullFace(CullFaceMode.Back);
            GL.Enable(EnableCap.CullFace);
            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.Blend);
            GL.DepthFunc(DepthFunction.Less);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            GL.PointSize(2.5f);

            GL.Viewport(0, 0, control.Width, control.Height);
        }

        private void AnimBar_ValueChanged(object? sender, EventArgs e)
        {
            CurrentFrame = AnimBar.Value;
            FrameLbl.Text = $"{CurrentFrame} / {Motions[CurrentMotion].End}";
            Control.Invalidate();
        }

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            if (CurrentMotion == -1)
            {
                AnimationPlaying = false;
                AnimationTimer.Stop();
                return;
            }
            AdvanceFrame();
        }

        public bool ModelLoaded = false;
        private int _ignoreTransparency;
        public bool ignoreTransparency
        {
            get { return _ignoreTransparency == 1; }
            set
            {
                _ignoreTransparency = value ? 1 : 0;
                ShaderProgram.Set("ignoreTransparency", _ignoreTransparency);
            }
        }
        public bool ignoreTextures = false;
        public bool Point = false;
        private int _ignoreLighting;
        public bool ignoreLighting
        {
            get { return _ignoreLighting == 1; }
            set
            {
                _ignoreLighting = value ? 1 : 0;
                ShaderProgram.Set("ignoreLighting", _ignoreLighting);
            }
        }
        public bool DisplayBones = false;
        public bool ForceNoCulling = false;
        public bool OnlyBones = false;
        public bool OnlyModel = false;
        private static int CurrentTextureId;
        private List<Bone> Bones;
        private List<Material> Materials;
        public string CurrentMaterial = string.Empty;
        public string CurrentTexture = string.Empty;
        private string? CurrentBone;
        private float CurrentFrame = 0;
        private int CurrentMotion = -1;
        private bool AnimationPlaying = false;
        private System.Windows.Forms.Timer AnimationTimer = new();
        private List<Motion> Motions = new();
        private BoundingSphere ModelBoundingSphere;
        private BoundingSphere CurrentBoundingSphere;
        private BoundingSphere MaterialPreviewBoundingSphere;
        private Camera Camera;
        private Point LastMousePosition;
        private Vector3 Translate = Vector3.Zero;
        private Vector3 Rotate = Vector3.Zero;
        private Vector3 Offset = Vector3.Zero;
        private Color _BgColor = Color.DeepSkyBlue;
        private bool TextureView = false;
        public float TexScale = 1;
        public Vector3 TexPos = Vector3.Zero;
        public bool SwapGim = false;
        public Color BgColor
        {
            get { return _BgColor; }
            set
            {
                _BgColor = value;
                GL.ClearColor(_BgColor);
                Control.Invalidate();
            }
        }
        private bool _Wireframe;
        public bool Wireframe
        {
            get { return _Wireframe; }
            set
            {
                _Wireframe = value;
                if (value)
                    GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Line);
                else
                    GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Fill);
            }
        }
        private bool _RotateModels = true;
        public bool RotateModels
        {
            get { return _RotateModels; }
            set
            {
                if (_RotateModels != value)
                {
                    Translate = Vector3.Zero;
                    Rotate = Vector3.Zero;
                    if (value)
                        Camera.Forward = -Vector3.UnitZ;
                    else
                    {
                        Camera.Forward = Vector3.UnitZ;
                    }
                    _RotateModels = value;
                    Control.Invalidate();
                }
            }
        }
        
        public void AdvanceFrame()
        {
            CurrentFrame++;
            if (CurrentFrame > Motions[CurrentMotion].End)
                CurrentFrame = Motions[CurrentMotion].Start;
            FrameLbl.Text = $"{CurrentFrame} / {Motions[CurrentMotion].End}";
            AnimBar.Value = (int)CurrentFrame;
            Control.Invalidate();
        }
        public void RetreatFrame()
        {
            CurrentFrame--;
            if (CurrentFrame < Motions[CurrentMotion].Start)
                CurrentFrame = Motions[CurrentMotion].End;
            FrameLbl.Text = $"{CurrentFrame} / {Motions[CurrentMotion].End}";
            AnimBar.Value = (int)CurrentFrame;
            Control.Invalidate();
        }
        private void ModelViewerResize(Object sender, EventArgs e)
        {
            GL.Viewport(0, 0, Control.Width, Control.Height);
        }
        private static int GenVbo(Vertex[] Vertices)
        {
            int vbo = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, 4 * 20 * Vertices.Length, Vertices, BufferUsageHint.StaticDraw);
            return vbo;
        }
        private static int GenIbo(ushort[] Indices)
        {
            int ibo = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ibo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, sizeof(ushort) * Indices.Length, Indices, BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 4 * 20, 0);
            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 4 * 20, 4 * 3);
            GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, 4 * 20, 4 * 6);
            GL.VertexAttribPointer(3, 4, VertexAttribPointerType.Float, false, 4 * 20, 4 * 8);
            GL.VertexAttribPointer(4, 4, VertexAttribPointerType.Float, false, 4 * 20, 4 * 12);
            GL.VertexAttribPointer(5, 4, VertexAttribPointerType.Float, false, 4 * 20, 4 * 16);
            return ibo;
        }
        public void Reset(bool disableModel = false)
        {
            if (disableModel)
                DisableModel();
            else
                EnableModel();
            DisableOnlyBones();
            ClearCurrent();
            CurrentBone = String.Empty;
            CurrentMaterial = String.Empty;
            DisableTexture();
        }
        private void ClearModel()
        {
            foreach (Mesh mesh in Model)
            {
                mesh.Dispose();
            }
            Model.Clear();
        }
        private void ClearCurrent()
        {
            GL.Finish();
            foreach (Mesh mesh in Current)
            {
                mesh.Dispose();
            }
            Current = new List<Mesh>();
        }
        private void ClearTextures()
        {
            foreach (Texture texture in Textures)
            {
                texture.Dispose();
            }
            Textures.Clear();
        }
        public static BoundingSphere GetBoundingSphere(Vertex[] Vertices)
        {
            Vector3 min = new(999,999,999);
            Vector3 max = new(-999,-999,-999);

            for (int i = 0; i < Vertices.Length; i++)
            {
                if (Vertices[i].Position.X > max.X)
                    max.X = Vertices[i].Position.X;
                if (Vertices[i].Position.X < min.X)
                    min.X = Vertices[i].Position.X;
                if (Vertices[i].Position.Y > max.Y)
                    max.Y = Vertices[i].Position.Y;
                if (Vertices[i].Position.Y < min.Y)
                    min.Y = Vertices[i].Position.Y;
                if (Vertices[i].Position.Z > max.Z)
                    max.Z = Vertices[i].Position.Z;
                if (Vertices[i].Position.Z < min.Z)
                    min.Z = Vertices[i].Position.Z;
            }

            return new BoundingSphere(min,max);
        }
        public Vector3 GetCameraTranslation(BoundingSphere bs)
        {
            Offset = new(0, -bs.Center.Y, 0);
            if (RotateModels)
                return new Vector3(0, bs.Center.Y * 0.333f, -bs.Radius * 1.5f);
            else
                return new Vector3(0, bs.Center.Y * 0.333f, bs.Radius * 1.5f);
        }
        public void SetCurrentBoundingSphere()
        {
            if (Current.Count > 0)
            {
                CurrentBoundingSphere = Current[0].Bounding;
                for (int i = 1; i < Current.Count; i++)
                    CurrentBoundingSphere.Merge(Current[i].Bounding);
            }
            else
                CurrentBoundingSphere = new();
        }
        public void SetArraysList(List<GmoTreeArrays> ArraysList)
        {
            Reset(true);

            foreach (GmoTreeArrays Arrays in ArraysList)
            {
                LoadArrays(Arrays);
            }
            SetCurrentBoundingSphere();
            Control.Invalidate();
        }
        public void SetDrawArrays(GmoTreeDrawArrays DrawArrays)
        {
            if (DrawArrays.Arrays != null)
            {
                Reset(true);
                GmoArrays arrays = DrawArrays.Arrays.arrays;
                Vertex[] Vertices = new Vertex[arrays.Vertices.Count];
                ushort[] Indices = DrawArrays.DrawArrays.IndicesAsList.ToArray();
                GmoPrimMode prim = (DrawArrays.DrawArrays.PrimMode & ~GmoPrimMode.SEQUENTIAL);

                if (prim == GmoPrimMode.TRIANGLE_STRIP)
                {
                    List<ushort> NewIndices = new();
                    ushort[][] OldIndices = DrawArrays.DrawArrays.GetIndicesAsNonSequential();
                    for (int b = 0; b < DrawArrays.DrawArrays.PrimitiveCount; b++)
                    {
                        ushort vert1 = OldIndices[b][0];
                        ushort vert2 = OldIndices[b][1];
                        for (int index2 = 2; index2 < OldIndices[b].Length; ++index2)
                        {
                            ushort vert3 = OldIndices[b][index2];
                            if (index2 % 2 == 0)
                            {
                                NewIndices.Add(vert1);
                                NewIndices.Add(vert2);
                                NewIndices.Add(vert3);
                            }
                            else
                            {
                                NewIndices.Add(vert1);
                                NewIndices.Add(vert3);
                                NewIndices.Add(vert2);
                            }
                            vert1 = vert2;
                            vert2 = vert3;
                        }
                    }

                    Indices = NewIndices.ToArray();
                    prim = GmoPrimMode.TRIANGLES;
                }
                else if (prim == GmoPrimMode.TRIANGLE_FAN)
                {
                    List<ushort> NewIndices = new();
                    short Index = 0;
                    for (int i = 0; i < DrawArrays.DrawArrays.PrimitiveCount; i++)
                    {
                        ushort pivot = Indices[Index];
                        Index++;
                        for (int h = 2; h < DrawArrays.DrawArrays.VertexCount; h++)
                        {
                            NewIndices.Add(pivot);
                            NewIndices.Add(Indices[Index]);
                            Index++;
                            NewIndices.Add(Indices[Index]);
                        }
                        Index++;
                    }
                    Indices = NewIndices.ToArray();
                    prim = GmoPrimMode.TRIANGLES;
                }
                for (int h = 0; h < Vertices.Length; h++)
                {
                    Vertex vtx = new();
                    vtx.Position = new(arrays.Vertices[h].Position.X, arrays.Vertices[h].Position.Y, arrays.Vertices[h].Position.Z);

                    if ((arrays.Format & GmoArrayFormat.NORMAL_FLOAT) != 0)
                        vtx.Normal = new(arrays.Vertices[h].Normal.X, arrays.Vertices[h].Normal.Y, arrays.Vertices[h].Normal.Z);

                    if ((arrays.Format & GmoArrayFormat.TEXTURE_FLOAT) != 0)
                        vtx.UV = new(arrays.Vertices[h].UV.X, arrays.Vertices[h].UV.Y);

                    if ((arrays.Format & GmoArrayFormat.COLOR_PF8888) != 0)
                    {
                        Color4 c = new(arrays.Vertices[h].Color.R, arrays.Vertices[h].Color.G, arrays.Vertices[h].Color.B, arrays.Vertices[h].Color.A);
                        vtx.Color = new(c.R,c.G,c.B,c.A);
                    }
                    else
                        vtx.Color = new(1, 1, 1, 1);

                    float[] Weights = new float[8];
                    for (int w = 0; w < 8; w++)
                        Weights[w] = 0;
                    if ((arrays.Format & GmoArrayFormat.WEIGHT_FLOAT) != 0)
                    {
                        for (int ww = 0; ww < arrays.WeightCount; ww++)
                            Weights[ww] = arrays.Vertices[h].Weight[ww];
                    }
                    vtx.Rigging1 = new(Weights[0], Weights[1], Weights[2], Weights[3]);
                    vtx.Rigging2 = new(Weights[4], Weights[5], Weights[6], Weights[7]);


                    Vertices[h] = vtx;
                }

                int vbo = GenVbo(Vertices);
                int ibo = GenIbo(Indices);
                BoundingSphere bs = GetBoundingSphere(Vertices);
                Current.Add(new Mesh(vbo, ibo, Vertices.Length, Indices.Length, string.Empty,
                    prim, bs));
                CurrentBoundingSphere = bs;
                Control.Invalidate();
            }
        }
        public void SetArrays(GmoTreeArrays Arrays)
        {
            Reset(true);
            Translate = Vector3.Zero;
            Rotate = Vector3.Zero;
            LoadArrays(Arrays);
            SetCurrentBoundingSphere();
            Control.Invalidate();
        }
        public void SetPart(GmoTreePart Part)
        {
            Reset(true);
            Translate = Vector3.Zero;
            Rotate = Vector3.Zero;
            LoadPart(Part);
            SetCurrentBoundingSphere();
            Control.Invalidate();
        }
        public void SetMesh(GmoTreeMesh Mesh)
        {
            Reset(true);
            Translate = Vector3.Zero;
            Rotate = Vector3.Zero;
            LoadMesh(Mesh);
            SetCurrentBoundingSphere();
            Control.Invalidate();
        }
        public void LoadArrays(GmoTreeArrays Arrays)
        {
            ushort[] Indices = new ushort[Arrays.VertexCount];
            Vertex[] Vertices = new Vertex[Arrays.VertexCount];
            for (ushort h = 0; h < Arrays.VertexCount; h++)
            {
                Vertex vtx = new();
                vtx.Position = new(Arrays.arrays.Vertices[h].Position.X, Arrays.arrays.Vertices[h].Position.Y, Arrays.arrays.Vertices[h].Position.Z);
                Indices[h] = h;
                Vertices[h] = vtx;
            }
            int vbo = GenVbo(Vertices);
            int ibo = GenIbo(Indices);

            Current.Add(new Mesh(vbo, ibo, Vertices.Length, Indices.Length , String.Empty,
                GmoPrimMode.POINTS, GetBoundingSphere(Vertices), true));
        }
        public void LoadMesh(GmoTreeMesh Mesh, string BoneName = "", List<string>? BlendBones = null, List<SN.Matrix4x4>? BlendOffsets = null, int? ZSort = null)
        {
            Matrix4[] Offsets = new Matrix4[8];
            string[] Bones = new string[8];
            for (int i = 0; i < 8; i++)
            {
                Offsets[i] = Matrix4.Identity;
                Bones[i] = string.Empty;
            }

            if (BlendBones != null)
            {
                int blendSubCount = Math.Min(BlendBones.Count, 8);
                List<int> BlendSubsets = Mesh.BlendSubsets.Count > 0 ? Mesh.BlendSubsets :
                    new List<int>(blendSubCount); //Some times models don't have BlendSubsets
                                                                  //(not supported by p4g and p3p)

                if (Mesh.BlendSubsets.Count == 0)
                {
                    for (int i = 0; i < blendSubCount; i++)
                        BlendSubsets.Add(i);
                }

                for (int i = 0; i < BlendSubsets.Count; i++)
                {
                    Bones[i] = BlendBones[BlendSubsets[i]];
                }
                if (BlendOffsets != null)
                {
                    for (int i = 0; i < BlendSubsets.Count; i++)
                    {
                        SN.Matrix4x4 o = BlendOffsets[BlendSubsets[i]];
                        Offsets[i] = new(
                            o.M11, o.M12, o.M13, o.M14,
                            o.M21, o.M22, o.M23, o.M24,
                            o.M31, o.M32, o.M33, o.M34,
                            o.M41, o.M42, o.M43, o.M44);
                    }
                }
                else //Calulate offsets manually if they are missing
                {
                    Bone? Parent = this.Bones.Find(x => x.Name == BoneName);
                    if (Parent != null)
                    {
                        Matrix4 PT = Parent.Transform.Inverted();
                        for (int i = 0; i < BlendSubsets.Count; i++)
                        {
                            Bone? Affect = this.Bones.Find(x => x.Name == Bones[i]);
                            if (Affect != null)
                                Offsets[i] = PT * Affect.Transform;
                            else
                                Offsets[i] = Parent.Transform;
                        }
                    }
                }

            }


            for (int k = 0; k < Mesh.DrawArraysCount; k++)
            {
                if (Mesh.DrawArrays[k].Arrays != null)
                {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                    GmoArrays arrays = Mesh.DrawArrays[k].Arrays.arrays;
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                    Vertex[] Vertices = new Vertex[arrays.Vertices.Count];
                    ushort[] Indices = Mesh.DrawArrays[k].DrawArrays.IndicesAsArray;
                    GmoPrimMode prim = (Mesh.DrawArrays[k].DrawArrays.PrimMode & ~GmoPrimMode.SEQUENTIAL);

                    if (prim == GmoPrimMode.TRIANGLE_STRIP)
                    {
                        List<ushort> NewIndices = new();
                        ushort[][] OldIndices = Mesh.DrawArrays[k].DrawArrays.GetIndicesAsNonSequential();
                        for (int b = 0; b < Mesh.DrawArrays[k].PrimitiveCount; b++)
                        {
                            ushort vert1 = OldIndices[b][0];
                            ushort vert2 = OldIndices[b][1];
                            for (int index2 = 2; index2 < OldIndices[b].Length; ++index2)
                            {
                                ushort vert3 = OldIndices[b][index2];
                                if (index2 % 2 == 0)
                                {
                                    NewIndices.Add(vert1);
                                    NewIndices.Add(vert2);
                                    NewIndices.Add(vert3);
                                }
                                else
                                {
                                    NewIndices.Add(vert1);
                                    NewIndices.Add(vert3);
                                    NewIndices.Add(vert2);
                                }
                                vert1 = vert2;
                                vert2 = vert3;
                            }
                        }

                        Indices = NewIndices.ToArray();
                        prim = GmoPrimMode.TRIANGLES;
                    }
                    else if (prim == GmoPrimMode.TRIANGLE_FAN)
                    {
                        List<ushort> NewIndices = new();
                        ushort Index = 0;
                        for (int i = 0; i < Mesh.DrawArrays[k].PrimitiveCount; i++)
                        {
                            ushort pivot = Indices[Index];
                            Index++;
                            for (int h = 2; h < Mesh.DrawArrays[k].VertexCount; h++)
                            {
                                NewIndices.Add(pivot);
                                NewIndices.Add(Indices[Index]);
                                Index++;
                                NewIndices.Add(Indices[Index]);
                            }
                            Index++;
                        }
                        Indices = NewIndices.ToArray();
                        prim = GmoPrimMode.TRIANGLES;
                    }

                    for (int h = 0; h < Vertices.Length; h++)
                    {
                        Vertex vtx = new();
                        vtx.Position = new(arrays.Vertices[h].Position.X, arrays.Vertices[h].Position.Y, arrays.Vertices[h].Position.Z);

                        if ((arrays.Format & GmoArrayFormat.NORMAL_FLOAT) != 0)
                            vtx.Normal = new(arrays.Vertices[h].Normal.X, arrays.Vertices[h].Normal.Y, arrays.Vertices[h].Normal.Z);

                        if ((arrays.Format & GmoArrayFormat.TEXTURE_FLOAT) != 0)
                            vtx.UV = new(arrays.Vertices[h].UV.X, arrays.Vertices[h].UV.Y);

                        if ((arrays.Format & GmoArrayFormat.COLOR_PF8888) != 0)
                        {
                            Color4 c = new(arrays.Vertices[h].Color.R, arrays.Vertices[h].Color.G, arrays.Vertices[h].Color.B, arrays.Vertices[h].Color.A);
                            vtx.Color = new(c.R, c.G, c.B, c.A);
                        }
                        else
                            vtx.Color = new(1, 1, 1, 1);

                        float[] Weights = new float[8];
                        for (int w = 0; w < 8; w++)
                            Weights[w] = 0;
                        if ((arrays.Format & GmoArrayFormat.WEIGHT_FLOAT) != 0)
                        {
                            for (int ww = 0; ww < arrays.WeightCount; ww++)
                                Weights[ww] = arrays.Vertices[h].Weight[ww];
                        }
                        vtx.Rigging1 = new(Weights[0], Weights[1], Weights[2], Weights[3]);
                        vtx.Rigging2 = new(Weights[4], Weights[5], Weights[6], Weights[7]);


                        Vertices[h] = vtx;
                    }

                    int vbo = GenVbo(Vertices);
                    int ibo = GenIbo(Indices);

                    string matname = Mesh.Material == null ? string.Empty : Mesh.Material.Name;

                    if (BoneName != String.Empty)
                    {
                        if (BlendOffsets != null && BlendBones != null && (arrays.Format & GmoArrayFormat.WEIGHT_FLOAT) != 0)
                        {
                            Model.Add(new Mesh(vbo, ibo, Vertices.Length, Indices.Length, matname,
                                prim, GetBoundingSphere(Vertices), parentName: BoneName, bones:Bones, offsets:Offsets,
                                zSort: ZSort != null ? ZSort.Value : -1));
                        }
                        else if (BlendBones != null && (arrays.Format & GmoArrayFormat.WEIGHT_FLOAT) != 0)
                        {
                            Model.Add(new Mesh(vbo, ibo, Vertices.Length, Indices.Length, matname,
                                prim, GetBoundingSphere(Vertices), parentName: BoneName, bones: Bones,
                                zSort: ZSort != null ? ZSort.Value : -1));
                        }
                        else
                        {
                            Model.Add(new Mesh(vbo, ibo, Vertices.Length, Indices.Length, matname,
                                prim, GetBoundingSphere(Vertices), parentName: BoneName,
                                zSort: ZSort != null ? ZSort.Value : -1));
                        }
                    }
                    else
                        Current.Add(new Mesh(vbo, ibo, Vertices.Length, Indices.Length, matname,
                            prim, GetBoundingSphere(Vertices)));
                }
            }
        }
        public void LoadPart(GmoTreePart Part, string BoneName = "", List<string>? BlendBones = null, List<SN.Matrix4x4>? BlendOffsets = null, int? ZSort = null)
        {
            for (int j = 0; j < Part.MeshCount; j++)
            {
                LoadMesh(Part.Meshes[j], BoneName, BlendBones, BlendOffsets, ZSort);
            }
        }
        public void EnableModel()
        {
            DisableTexture();
            if (!OnlyModel)
            {
                CurrentMaterial = String.Empty;
                OnlyModel = true;
                OnlyBones = false;
                Control.Invalidate();
            }
        }
        public void DisableModel()
        {
            if (OnlyModel)
            {
                OnlyModel = false;
                Control.Invalidate();
            }
        }
        public void EnableOnlyBones(string? BoneName = null)
        {
            DisableTexture();
            if (BoneName != CurrentBone)
            {
                Control.Invalidate();
                CurrentBone = BoneName;
            }
            if (!OnlyBones)
            {
                CurrentMaterial = String.Empty;
                OnlyBones = true;
                OnlyModel = false;
                Control.Invalidate();
            }
        }
        public void DisableOnlyBones()
        {
            if (OnlyBones)
            {
                CurrentBone = null;
                OnlyBones = false;
                Control.Invalidate();
            }
        }
        public void SetMaterials(List<GmoTreeMaterial> Mats)
        {
            Materials = new();
            foreach (GmoTreeMaterial m in Mats)
            {
                Vector4 Diffuse = Vector4.One;
                if (m.Diffuse != null)
                    Diffuse = new(m.Diffuse.R, m.Diffuse.G, m.Diffuse.B, m.Diffuse.A);

                Vector4 Specular = Vector4.Zero;
                if (m.Specular != null)
                    Specular = new(m.Specular.R, m.Specular.G, m.Specular.B, m.Specular.Shininess);

                Vector3 Emission = Vector3.Zero;
                if (m.Emission != null)
                    Emission = new(m.Emission.R, m.Emission.G, m.Emission.B);

                Vector4 Ambient = new(Diffuse.X,Diffuse.Y,Diffuse.Z, 1.0f);
                if (m.Ambient != null)
                    Ambient = new(m.Ambient.R, m.Ambient.G, m.Ambient.B, m.Ambient.A);

                float Reflection = 0f;
                if (m.Reflection != null)
                    Reflection = m.Reflection.reflection;

                float Refraction = 1.0f;
                if (m.Refraction != null)
                    Refraction = m.Refraction.refraction;

                float Bump = 0.0f;
                if (m.Bump != null)
                    Bump = m.Bump.Bump;

                bool FaceCull = true;
                bool DepthTest = true;
                bool UseTextures = true;
                bool FlipFaces = false;
                bool NoLighting = false;
                bool NoTransparency = false;
                for (int r = 0; r < m.RenderStateCount; r++)
                {
                    if (m.RenderStates[r].State == GmoState.CULL_FACE && m.RenderStates[r].Value == 0)
                        FaceCull = false;
                    else if (m.RenderStates[r].State == GmoState.DEPTH_TEST && m.RenderStates[r].Value == 0)
                        DepthTest = false;
                    else if (m.RenderStates[r].State == GmoState.DEPTH_MASK && m.RenderStates[r].Value == 0)
                        DepthTest = false; //Depth Mask stops writing of the depth to the buffer while
                                           //while Depth Test disables checking of it (same with Alpha)
                    else if (m.RenderStates[r].State == GmoState.TEXTURE && m.RenderStates[r].Value == 0)
                        UseTextures = false;
                    else if (m.RenderStates[r].State == GmoState.FLIP_FACE && m.RenderStates[r].Value == 1)
                        FlipFaces = true;
                    else if (m.RenderStates[r].State == GmoState.LIGHTING && m.RenderStates[r].Value == 0)
                        NoLighting = true;
                    else if (m.RenderStates[r].State == GmoState.ALPHA_TEST && m.RenderStates[r].Value == 0)
                        NoTransparency = true;
                    else if (m.RenderStates[r].State == GmoState.ALPHA_MASK && m.RenderStates[r].Value == 0)
                        NoTransparency = true;
                }
                string TextureName = "";
                int HasTexture = 0;
                GmoBlendFunc? BlendFunc = null;
                GmoTexFilter? TexFilter = null;
                GmoTexCrop? TexCrop = null;
                if (UseTextures)
                {
                    for (int l = 0; l < m.Layers.Count; l++)
                    {
                        if (m.Layers[l].MapType == null
                        || m.Layers[l].MapType == GmoChunkType.Diffuse)
                        {
                            if (m.Layers[l].Texture?.Texture != null)
                            {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                                TextureName = m.Layers[l].Texture.Name;
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                                HasTexture = 1;
                                BlendFunc = m.Layers[l].BlendFunction;
                                TexFilter = m.Layers[l].TextureFilter;
                                TexCrop = m.Layers[l].TextureCrop;
                            }
                        }
                    }
                }

                Material NewMat = new(m.Name, HasTexture, TextureName, Diffuse, Specular, Emission, Ambient, Reflection, Refraction, Bump, FaceCull,DepthTest, FlipFaces, NoLighting, NoTransparency, BlendFunc, TexFilter, TexCrop);
                Materials.Add(NewMat);
            }
             Materials.Add(new(string.Empty,0, string.Empty, Vector4.One, Vector4.Zero, Vector3.Zero, Vector4.Zero,0.0f,1.0f,0.0f, true,true,true, false, false, null, null, null));
        }
        class MeshZSorter : IComparer<Mesh>
        {
            public int Compare(Mesh x, Mesh y)
            {
                int compare = y.ZSort.CompareTo(x.ZSort);
                if (compare == 0)
                    return 1;
                
                return compare;
            }
        }
        public void ResetCamera()
        {
            Translate = Vector3.Zero;
            Rotate = Vector3.Zero;
        }
        public void SetModel(GmoModelTree model)
        {
            Reset();
            ClearModel();
            SetBones(model.Bones);
            SetMaterials(model.Materials);
            SetMotions(model.Motions);

            for (int i = 0; i < model.BoneCount; i++)
            {
                for (int j = 0; j < model.Bones[i].DrawPartCount; j++)
                {
                    LoadPart(model.Bones[i].DrawParts[j], model.Bones[i].Name,
                        model.Bones[i].BlendBones != null ? model.Bones[i].BlendBones.Select(x => x.Name).ToList() : null,
                        model.Bones[i].BlendBones != null ? model.Bones[i].BlendOffsets : null,
                        model.Bones[i].ZSort);
                }
            }
            Model = Model.OrderBy(x => x.ZSort).ToList();
            ModelBoundingSphere = new(Vector3.Zero, 0);
            for (int i = 0; i < Model.Count; i++)
            {
                Matrix4 ParentTransform = Matrix4.Identity;
                Bone? parent = Bones.Find(x => x.Name == Model[i].ParentName);
                if (!string.IsNullOrEmpty(Model[i].ParentName) && parent != null)
                    ParentTransform = parent.Transform;
                ModelBoundingSphere.Merge(Model[i].Bounding, ParentTransform);
            }
            ModelLoaded = true;
            Control.Invalidate();
        }
        public void SetMaterial(string MatName)
        {
            DisableTexture();
            DisableModel();
            DisableOnlyBones();
            CurrentMotion = -1;
            CurrentMaterial = MatName;
            Translate = Vector3.Zero;
            Rotate = Vector3.Zero;
            Control.Invalidate();
        }
        public void DrawMaterial()
        {
            for (int i = 0; i < MaterialPreviewMeshes.Count; i++)
            {
                Mesh mesh = MaterialPreviewMeshes[i];
                mesh.MatName = CurrentMaterial;
                Bind(mesh);
            }

            Material m = Materials.Find(x => x.Name == CurrentMaterial);
            Bind(m);
        }
        public void DrawTexture()
        {
            ClearCurrent();
            int Index = Textures.FindIndex(x => x.Name == CurrentTexture);
            if (Index == -1)
                return;
            BindTexture(Textures[Index].Id);
            int f = Point ? (int)TextureMagFilter.Nearest : (int)TextureMagFilter.Linear;
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, f);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, f);

            float aspectRatio = (float)Textures[Index].Size.X / Textures[Index].Size.Y;
            float screenAspect = (float)Control.Width / Control.Height;

            float textureWidth, textureHeight;
            float textureX, textureY;

            if (screenAspect > aspectRatio)
            {
                textureWidth = 2.0f * aspectRatio / screenAspect;
                textureHeight = 2.0f;
                textureX = -1.0f * aspectRatio / screenAspect;
                textureY = -1.0f;
            }
            else
            {
                textureWidth = 2.0f;
                textureHeight = 2.0f * screenAspect / aspectRatio;
                textureY = -0.5f + (1.0f - textureHeight) / 2.0f;
                textureX = -1.0f;
            }

            int vbo = GenVbo(new Vertex[] {
                new Vertex { Position = new(textureX, textureY, 0), UV = new(0, 1) },
                new Vertex { Position = new(textureX, textureY + textureHeight, 0), UV = new(0, 0) },
                new Vertex { Position = new(textureX + textureWidth, textureY + textureHeight, 0), UV = new(1, 0) },
                new Vertex { Position = new(textureX + textureWidth, textureY, 0), UV = new(1, 1) }
            });
            int ibo = GenIbo(new ushort[] { 0, 1, 2, 3 });

            Current = new List<Mesh>(1);
            Current.Add(new(vbo,ibo,4,4,String.Empty,GmoPrimMode.RECTANGLES,new() ));
            GL.Flush();
            GL.Finish();
        }
        public void DisableTexture()
        {
            CurrentTexture = String.Empty;
            TextureView = false;
            Control.Invalidate();
        }
        class Bone
        {
            public Matrix4 Transform;
            public Matrix4 LocalTransform;
            public Bone? Parent;
            public string Name;
            public Vector3 Position;
            public Vector3 Scale;
            public Quaternion Rotation;
            public Vector3 GetAnimatedPosition(Motion motion, float CurrentFrame)
            {
                return GetAnimatedTransform(motion, CurrentFrame).ExtractTranslation();
            }
            public Matrix4 GetAnimatedTransform(Motion motion, float CurrentFrame)
            {
                Matrix4 trns = GetAnimatedLocalTransform(motion, CurrentFrame);
                if (Parent != null)
                    trns *= Parent.GetAnimatedTransform(motion, CurrentFrame);
                return trns;
            }
            public Vector3 GetAnimatedLocalPosition(Motion motion, float CurrentFrame)
            {
                return GetAnimatedLocalTransform(motion, CurrentFrame).ExtractTranslation();
            }
            public Matrix4 GetAnimatedLocalTransform(Motion motion, float CurrentFrame)
            {
                int i = Array.IndexOf(motion.Bones, Name);
                if (i < 0)
                    return CreateMatrix(Position, Rotation, Scale);

                Vector3 pos = Position;
                Quaternion rot = Rotation;
                Vector3 scl = Scale;

                if (motion.BoneAnimations[i].HasTranslation && motion.BoneAnimations[i].Translation != null)
                {
                    int index = motion.BoneAnimations[i].Translation.FindIndex(x => x.Time == CurrentFrame);
                    if (index < 0) //Interpolate if there is no keyframe at this frame
                    {
                        GmoKeyFrame? Before = motion.BoneAnimations[i].Translation.Where(x => x.Time < CurrentFrame)
                            .OrderByDescending(x => x.Time).FirstOrDefault();

                        GmoKeyFrame? After = motion.BoneAnimations[i].Translation.Where(x => x.Time > CurrentFrame)
                            .OrderBy(x => x.Time).FirstOrDefault();

                        if (Before.Value.Values != null && After.Value.Values != null && !motion.BoneAnimations[i].IsConstant)
                        {
                            pos = Vector3.Lerp(new Vector3(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2]),
                                new Vector3(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2]), (CurrentFrame - Before.Value.Time) / (After.Value.Time - Before.Value.Time));
                        }
                        else if (Before.Value.Values != null && After.Value.Values == null ||
                            (Before.Value.Values != null && motion.BoneAnimations[i].IsConstant))
                        {
                            pos = new Vector3(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2]);
                        }
                        else if (Before.Value.Values == null && After.Value.Values != null ||
                            (Before.Value.Values != null && motion.BoneAnimations[i].IsConstant))
                        {
                            pos = new Vector3(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2]);
                        }
                    }
                    else
                        pos = new(motion.BoneAnimations[i].Translation[index].Values[0],
                            motion.BoneAnimations[i].Translation[index].Values[1],
                            motion.BoneAnimations[i].Translation[index].Values[2]);
                }
                if (motion.BoneAnimations[i].HasRotation && motion.BoneAnimations[i].Rotation != null)
                {
                    int index = motion.BoneAnimations[i].Rotation.FindIndex(x => x.Time == CurrentFrame);
                    if (index < 0)
                    {
                        GmoKeyFrame? Before = motion.BoneAnimations[i].Rotation.Where(x => x.Time < CurrentFrame)
                            .OrderByDescending(x => x.Time).FirstOrDefault();

                        GmoKeyFrame? After = motion.BoneAnimations[i].Rotation.Where(x => x.Time > CurrentFrame)
                            .OrderBy(x => x.Time).FirstOrDefault();

                        if (Before.Value.Values != null && After.Value.Values != null && !motion.BoneAnimations[i].IsConstant)
                        {
                            rot = Quaternion.Slerp(new Quaternion(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2], Before.Value.Values[3]).Normalized(),
                                new Quaternion(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2], After.Value.Values[3]).Normalized(),
                                (CurrentFrame - Before.Value.Time) / (After.Value.Time - Before.Value.Time)).Normalized();
                        }
                        else if (Before.Value.Values != null && After.Value.Values == null ||
                            (Before.Value.Values != null && motion.BoneAnimations[i].IsConstant))
                        {
                            rot = new Quaternion(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2], Before.Value.Values[3]).Normalized();
                        }
                        else if (Before.Value.Values == null && After.Value.Values != null ||
                            (Before.Value.Values != null && motion.BoneAnimations[i].IsConstant))
                        {
                            rot = new Quaternion(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2], After.Value.Values[3]).Normalized();
                        }
                    }
                    else
                        rot = new(motion.BoneAnimations[i].Rotation[index].Values[0],
                            motion.BoneAnimations[i].Rotation[index].Values[1],
                            motion.BoneAnimations[i].Rotation[index].Values[2],
                            motion.BoneAnimations[i].Rotation[index].Values[3]);
                }
                if (motion.BoneAnimations[i].HasScale && motion.BoneAnimations[i].Scale != null)
                {
                    int index = motion.BoneAnimations[i].Scale.FindIndex(x => x.Time == CurrentFrame);
                    if (index < 0)
                    {
                        GmoKeyFrame? Before = motion.BoneAnimations[i].Scale.Where(x => x.Time < CurrentFrame)
                            .OrderByDescending(x => x.Time).FirstOrDefault();

                        GmoKeyFrame? After = motion.BoneAnimations[i].Scale.Where(x => x.Time > CurrentFrame)
                            .OrderBy(x => x.Time).FirstOrDefault();

                        if (Before.Value.Values != null && After.Value.Values != null && !motion.BoneAnimations[i].IsConstant)
                        {
                            scl = Vector3.Lerp(new Vector3(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2]),
                                new Vector3(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2]), (CurrentFrame - Before.Value.Time) / (After.Value.Time - Before.Value.Time));
                        }
                        else if (Before.Value.Values != null && After.Value.Values == null ||
                            (Before.Value.Values != null && motion.BoneAnimations[i].IsConstant))
                        {
                            scl = new Vector3(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2]);
                        }
                        else if ((Before.Value.Values == null && After.Value.Values != null) ||
                            (After.Value.Values != null && motion.BoneAnimations[i].IsConstant))
                        {
                            scl = new Vector3(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2]);
                        }
                    }
                    else
                        scl = new(motion.BoneAnimations[i].Scale[index].Values[0],
                            motion.BoneAnimations[i].Scale[index].Values[1],
                            motion.BoneAnimations[i].Scale[index].Values[2]);
                }

                return CreateMatrix(pos, rot, scl);
            }
            private Matrix4 CreateMatrix(Vector3 pos, Quaternion rot, Vector3 scl)
            {
                var m = Mat4x4FromQuat(rot.X, rot.Y, rot.Z, rot.W);
                Matrix4 rotation = new(
                        m.M11, m.M12, m.M13, m.M14,
                        m.M21, m.M22, m.M23, m.M24,
                        m.M31, m.M32, m.M33, m.M34,
                        m.M41, m.M42, m.M43, m.M44
                        );
                return Matrix4.CreateScale(scl) *
                rotation *
                Matrix4.CreateTranslation(pos);
            }
            public Bone(GmoTreeBone bone, Bone? parent)
            {
                Position = Vector3.Zero;
                Rotation = Quaternion.Identity;
                Scale = Vector3.One;
                if (bone.Translate != null)
                    Position = new(bone.Translate.Value.X, bone.Translate.Value.Y, bone.Translate.Value.Z);
                if (bone.Scale != null)
                    Scale = new(bone.Scale.Value.X, bone.Scale.Value.Y, bone.Scale.Value.Z);
                if (bone.RotateQ != null)
                    Rotation = new(bone.RotateQ.Value.X, bone.RotateQ.Value.Y, bone.RotateQ.Value.Z, bone.RotateQ.Value.W);
                Transform = CreateMatrix(Position, Rotation, Scale);
                Name = bone.Name;
                LocalTransform = Transform;
                if (parent != null)
                {
                    Transform *= parent.Transform;
                    Parent = parent;
                }
                else
                    Parent = null;
            }
        }
        void CreateChildren(GmoTreeBone bone, Bone NewBone)
        {
            foreach (var child in bone.Children)
            {
                Bone ChildBone = new(child, NewBone);
                Bones.Add(ChildBone);
                CreateChildren(child, ChildBone);
            }
        }
        public void SetBones(List<GmoTreeBone> bones)
        {
            var ParentLess = bones.FindAll(x => x.Parent == null);

            Bones = new();
            foreach (var bone in ParentLess)
            {
                Bone NewBone = new(bone, null);
                Bones.Add(NewBone);
                CreateChildren(bone, NewBone);
            }
        }
        class BoneAnim
        {
            public bool IsConstant;
            public bool HasTranslation;
            public bool HasRotation;
            public bool HasScale;
            public List<GmoKeyFrame>? Translation;
            public List<GmoKeyFrame>? Rotation;
            public List<GmoKeyFrame>? Scale;
            public BoneAnim()
            {
                HasTranslation = false;
                HasRotation = false;
                HasScale = false;
                IsConstant = false;
            }
            public BoneAnim(bool isConstant)
            {
                HasTranslation = false;
                HasRotation = false;
                HasScale = false;
                IsConstant = isConstant;
            }
            public BoneAnim(bool isConstant, List<GmoKeyFrame>? translation = null, List<GmoKeyFrame>? rotation = null, List<GmoKeyFrame>? scale = null)
            {
                Translation = translation;
                Rotation = rotation;
                Scale = scale;
                HasTranslation = translation != null;
                HasRotation = rotation != null;
                HasScale = scale != null;
                IsConstant = isConstant;
            }
        }
        class MaterialAnim
        {
            public bool IsConstant;
            public bool HasDiffuse;
            public bool HasAmbient;
            public bool HasTexCrop;
            public List<GmoKeyFrame>? Diffuse;
            public List<GmoKeyFrame>? Ambient;
            public List<GmoKeyFrame>? TexCrop;
            public MaterialAnim()
            {
                HasDiffuse = false;
                HasAmbient = false;
                HasTexCrop = false;
                IsConstant = false;
            }
            public MaterialAnim(bool isConstant)
            {
                HasDiffuse = false;
                HasAmbient = false;
                HasTexCrop = false;
                IsConstant = isConstant;
            }
            public MaterialAnim(bool isConstant, List<GmoKeyFrame>? ambient = null, List<GmoKeyFrame>? diffuse = null, List<GmoKeyFrame>? texcrop = null)
            {
                Diffuse = diffuse;
                Ambient = ambient;
                TexCrop = texcrop;
                HasDiffuse = diffuse != null;
                HasAmbient = ambient != null;
                HasTexCrop = texcrop != null;
                IsConstant = isConstant;
            }
        }
        class Motion
        {
            public float FrameRate;
            public float Start;
            public float End;
            public string[] Bones;
            public BoneAnim[] BoneAnimations;
            public string[] Materials;
            public MaterialAnim[] MaterialAnimations;

            public Motion(float frameRate, float start, float end, string[] bones, BoneAnim[] boneAnimations, string[] materials, MaterialAnim[] materialAnimations)
            {
                FrameRate = frameRate;
                Start = start;
                End = end;
                Bones = bones;
                BoneAnimations = boneAnimations;
                Materials = materials;
                MaterialAnimations = materialAnimations;
            }
        }
        public void SetMotions(List<GmoTreeMotion> motions)
        {
            Motions.Clear();
            foreach (GmoTreeMotion m in motions)
            {
                float frameRate = m.FrameRate ?? 30;
                float start = m.FrameLoop?.X ?? 0;
                float end = m.FrameLoop?.Y ?? 0;
                bool NoFrameLoop = m.FrameLoop == null;
                List<string> BoneNames = new();
                List<string> MaterialNames = new();
                List<BoneAnim> BoneAnimations = new();
                List<MaterialAnim> MaterialAnimations = new();
                foreach (GmoTreeAnimation anim in m.Animations)
                {
                    if (anim.Bone != null)
                    {
                        int BoneIndex = BoneNames.IndexOf(anim.Bone.Name);
                        if (BoneIndex < 0)
                        {
                            BoneIndex = BoneNames.Count;
                            BoneNames.Add(anim.Bone.Name);
                            BoneAnimations.Add(new BoneAnim(!anim.FCurveType.HasFlag(GmoFCurveType.CONSTANT)));
                        }
                        if (anim.AnimationType == GmoChunkType.Translate)
                        {
                            BoneAnimations[BoneIndex].Translation = anim.KeyFrames;
                            BoneAnimations[BoneIndex].HasTranslation = true;
                        }
                        else if (anim.AnimationType == GmoChunkType.RotateQ)
                        {
                            BoneAnimations[BoneIndex].Rotation = anim.KeyFrames;
                            BoneAnimations[BoneIndex].HasRotation = true;
                        }
                        else if (anim.AnimationType == GmoChunkType.Scale)
                        {
                            BoneAnimations[BoneIndex].Scale = anim.KeyFrames;
                            BoneAnimations[BoneIndex].HasScale = true;
                        }
                        if (NoFrameLoop && anim.KeyFrames.Count > 0)
                        {
                            float s = anim.KeyFrames.Min(x => x.Time);
                            float e = anim.KeyFrames.Max(x => x.Time);
                            if (s < start)
                                start = s;
                            if (e > end)
                                end = e;
                        }
                    }
                    if (anim.Material != null)
                    {
                        int MatIndex = MaterialNames.IndexOf(anim.Material.Name);
                        if (MatIndex < 0)
                        {
                            MatIndex = MaterialNames.Count;
                            MaterialNames.Add(anim.Material.Name);
                            MaterialAnimations.Add(new MaterialAnim((anim.FCurveType & ~GmoFCurveType.FLOAT16) == GmoFCurveType.CONSTANT));
                        }
                        if (anim.AnimationType == GmoChunkType.Diffuse)
                        {
                            MaterialAnimations[MatIndex].Diffuse = anim.KeyFrames;
                            MaterialAnimations[MatIndex].HasDiffuse = true;
                        }
                        else if (anim.AnimationType == GmoChunkType.Ambient)
                        {
                            MaterialAnimations[MatIndex].Ambient = anim.KeyFrames;
                            MaterialAnimations[MatIndex].HasAmbient = true;
                        }
                        else if (anim.AnimationType == GmoChunkType.TexCrop)
                        {
                            MaterialAnimations[MatIndex].TexCrop = anim.KeyFrames;
                            MaterialAnimations[MatIndex].HasTexCrop = true;
                        }
                    }
                }
                Motions.Add(new Motion(frameRate, start, end, BoneNames.ToArray(), BoneAnimations.ToArray(), MaterialNames.ToArray(), MaterialAnimations.ToArray()));
            }
        }
        public void SetMotion(int index)
        {
            CurrentMotion = index;
            CurrentFrame = Motions[CurrentMotion].Start;
            AnimationTimer.Interval = (int)(1000 / Motions[CurrentMotion].FrameRate);
            AnimBar.SetRange((int)Motions[CurrentMotion].Start, (int)Motions[CurrentMotion].End);
            AnimBar.Value = (int)Motions[CurrentMotion].Start;
        }
        public void DisableMotion()
        {
            PauseAnimation();
            CurrentMotion = -1;
            Control.Invalidate();
        }
        public void DrawSkeleton()
        {
            ShaderProgram.Set("parentMatrix", Matrix4.Identity);
            ShaderProgram.Set("hasRigging", 0);
            ShaderProgram.Set("special", 1);
            GL.Clear(ClearBufferMask.DepthBufferBit); //Clear depth to render the skeleton above the model
            float radius = .01f * ModelBoundingSphere.Radius;
            int slices = 16;
            int stacks = 16;
            if (!String.IsNullOrEmpty(CurrentBone))
            {
                int bIndex = Bones.FindIndex(x => x.Name == CurrentBone);
                if (bIndex > -1)
                {
                    Vector3 position = CurrentMotion > -1 ? Bones[bIndex].GetAnimatedPosition(Motions[CurrentMotion], CurrentFrame)
                        : Bones[bIndex].Transform.ExtractTranslation();
                    GL.Begin(PrimitiveType.Triangles);
                    for (int i = 0; i < slices; i++)
                    {
                        for (int j = 0; j < stacks; j++)
                        {
                            Vector3 v1 = new Vector3(
                                radius * (float)Math.Sin(Math.PI * i / slices) * (float)Math.Cos(2 * Math.PI * j / stacks),
                                radius * (float)Math.Sin(Math.PI * i / slices) * (float)Math.Sin(2 * Math.PI * j / stacks),
                                radius * (float)Math.Cos(Math.PI * i / slices)
                            ) + position;

                            Vector3 v2 = new Vector3(
                                radius * (float)Math.Sin(Math.PI * (i + 1) / slices) * (float)Math.Cos(2 * Math.PI * j / stacks),
                                radius * (float)Math.Sin(Math.PI * (i + 1) / slices) * (float)Math.Sin(2 * Math.PI * j / stacks),
                                radius * (float)Math.Cos(Math.PI * (i + 1) / slices)
                            ) + position;

                            Vector3 v3 = new Vector3(
                                radius * (float)Math.Sin(Math.PI * (i + 1) / slices) * (float)Math.Cos(2 * Math.PI * (j + 1) / stacks),
                                radius * (float)Math.Sin(Math.PI * (i + 1) / slices) * (float)Math.Sin(2 * Math.PI * (j + 1) / stacks),
                                radius * (float)Math.Cos(Math.PI * (i + 1) / slices)
                            ) + position;

                            GL.Vertex3(v1);
                            GL.Vertex3(v2);
                            GL.Vertex3(v3);

                            v1 = new Vector3(
                                radius * (float)Math.Sin(Math.PI * i / slices) * (float)Math.Cos(2 * Math.PI * j / stacks),
                                radius * (float)Math.Sin(Math.PI * i / slices) * (float)Math.Sin(2 * Math.PI * j / stacks),
                                radius * (float)Math.Cos(Math.PI * i / slices)
                            ) + position;

                            v2 = new Vector3(
                                radius * (float)Math.Sin(Math.PI * (i + 1) / slices) * (float)Math.Cos(2 * Math.PI * (j + 1) / stacks),
                                radius * (float)Math.Sin(Math.PI * (i + 1) / slices) * (float)Math.Sin(2 * Math.PI * (j + 1) / stacks),
                                radius * (float)Math.Cos(Math.PI * (i + 1) / slices)
                            ) + position;

                            v3 = new Vector3(
                                radius * (float)Math.Sin(Math.PI * i / slices) * (float)Math.Cos(2 * Math.PI * (j + 1) / stacks),
                                radius * (float)Math.Sin(Math.PI * i / slices) * (float)Math.Sin(2 * Math.PI * (j + 1) / stacks),
                            radius * (float)Math.Cos(Math.PI * i / slices)
                            ) + position;
                            GL.Vertex3(v1);
                            GL.Vertex3(v2);
                            GL.Vertex3(v3);
                        }
                    }
                    GL.End();
                }
            }

            GL.Begin(PrimitiveType.Points);
            foreach (var bone in Bones)
            {
                GL.Vertex3(CurrentMotion > -1 ? bone.GetAnimatedPosition(Motions[CurrentMotion], CurrentFrame)
                        : bone.Transform.ExtractTranslation());
            }
            GL.End();
            GL.Begin(PrimitiveType.Lines);
            foreach (var bone in Bones)
            {
                if (bone.Parent == null)
                    continue;
                GL.Vertex3(CurrentMotion > -1 ? bone.GetAnimatedPosition(Motions[CurrentMotion], CurrentFrame)
                        : bone.Transform.ExtractTranslation());
                GL.Vertex3(CurrentMotion > -1 ? bone.Parent.GetAnimatedPosition(Motions[CurrentMotion], CurrentFrame)
                        : bone.Parent.Transform.ExtractTranslation());
            }
            GL.End();
        }
        private void LoadMaterialPreview(string Resources)
        {
            MaterialPreviewMeshes = new();
            GmoFile MaterialPreview = new(Path.Combine(Resources, @"Objects\MaterialPreview.gmo"));
            MaterialPreview.ApplyVertexOffsets();
            List<GmoChunk> Parts = MaterialPreview.FileChunk.GatherChildrenOfType(GmoChunkType.Part);
            MaterialPreviewBoundingSphere = new();

            for (int i = 0; i < Parts.Count; i++)
            {
                List<GmoChunk> Meshes = Parts[i].GatherChildrenOfType(GmoChunkType.Mesh);
                GmoArrays[] Arrays = Parts[i].GatherChildrenOfType(GmoChunkType.Arrays).Cast<GmoArrays>().ToArray();

                for (int j = 0; j < Meshes.Count; j++)
                {
                    GmoDrawArrays[] DrawArrays = Meshes[j].GatherChildrenOfType(GmoChunkType.DrawArrays).Cast<GmoDrawArrays>().ToArray();

                    foreach (GmoDrawArrays da in DrawArrays)
                    {
                        GmoArrays arrays = Arrays[da.ArraysRef.Index];
                        Vertex[] Vertices = new Vertex[arrays.Vertices.Count];
                        GmoPrimMode prim = (da.PrimMode & ~GmoPrimMode.SEQUENTIAL);
                        ushort[] Indices = da.IndicesAsArray;

                        if (prim == GmoPrimMode.TRIANGLE_STRIP)
                        {
                            List<ushort> NewIndices = new();
                            ushort[][] OldIndices = da.GetIndicesAsNonSequential();
                            for (int b = 0; b < da.PrimitiveCount; b++)
                            {
                                ushort vert1 = OldIndices[b][0];
                                ushort vert2 = OldIndices[b][1];
                                for (int index2 = 2; index2 < OldIndices[b].Length; ++index2)
                                {
                                    ushort vert3 = OldIndices[b][index2];
                                    if (index2 % 2 == 0)
                                    {
                                        NewIndices.Add(vert1);
                                        NewIndices.Add(vert2);
                                        NewIndices.Add(vert3);
                                    }
                                    else
                                    {
                                        NewIndices.Add(vert1);
                                        NewIndices.Add(vert3);
                                        NewIndices.Add(vert2);
                                    }
                                    vert1 = vert2;
                                    vert2 = vert3;
                                }
                            }

                            Indices = NewIndices.ToArray();
                            prim = GmoPrimMode.TRIANGLES;
                        }
                        else if (prim == GmoPrimMode.TRIANGLE_FAN)
                        {
                            List<ushort> NewIndices = new();
                            ushort Index = 0;
                            for (int b = 0; b < da.PrimitiveCount; b++)
                            {
                                ushort pivot = Indices[Index];
                                Index++;
                                for (int h = 2; h < da.VertexCount; h++)
                                {
                                    NewIndices.Add(pivot);
                                    NewIndices.Add(Indices[Index]);
                                    Index++;
                                    NewIndices.Add(Indices[Index]);
                                }
                                Index++;
                            }
                            Indices = NewIndices.ToArray();
                            prim = GmoPrimMode.TRIANGLES;
                        }

                        for (int h = 0; h < Vertices.Length; h++)
                        {
                            Vertex vtx = new();

                            vtx.Position = new(arrays.Vertices[h].Position.X, arrays.Vertices[h].Position.Y, arrays.Vertices[h].Position.Z);

                            if ((arrays.Format & GmoArrayFormat.NORMAL_FLOAT) != 0)
                                vtx.Normal = new(arrays.Vertices[h].Normal.X, arrays.Vertices[h].Normal.Y, arrays.Vertices[h].Normal.Z);

                            if ((arrays.Format & GmoArrayFormat.TEXTURE_FLOAT) != 0)
                                vtx.UV = new(arrays.Vertices[h].UV.X, arrays.Vertices[h].UV.Y);

                            if ((arrays.Format & GmoArrayFormat.COLOR_PF8888) != 0)
                            {
                                Color4 c = new(arrays.Vertices[h].Color.R, arrays.Vertices[h].Color.G, arrays.Vertices[h].Color.B, arrays.Vertices[h].Color.A);
                                vtx.Color = new(c.R, c.G, c.B, c.A);
                            }
                            else
                                vtx.Color = new(1, 1, 1, 1);

                            float[] Weights = new float[8];
                            for (int w = 0; w < 8; w++)
                                Weights[w] = 0;
                            if ((arrays.Format & GmoArrayFormat.WEIGHT_FLOAT) != 0)
                            {
                                for (int ww = 0; ww < arrays.WeightCount; ww++)
                                    Weights[ww] = arrays.Vertices[h].Weight[ww];
                            }
                            vtx.Rigging1 = new(Weights[0],Weights[1],Weights[2],Weights[3]);
                            vtx.Rigging2 = new(Weights[4],Weights[5],Weights[6],Weights[7]);

                            Vertices[h] = vtx;
                        }

                        int vbo = GenVbo(Vertices);
                        int ibo = GenIbo(Indices);
                        BoundingSphere bs = GetBoundingSphere(Vertices);
                        MaterialPreviewBoundingSphere.Merge(bs);
                        MaterialPreviewMeshes.Add(new Mesh(vbo, ibo, Vertices.Length, Indices.Length, string.Empty,
                            prim, bs));
                    }
                }
            }
        }
        private void Bind(Material mat, Motion motion, float currentFrame)
        {
            Bind(mat);
            int i = Array.IndexOf(motion.Materials, mat.Name);
            if (i < 0)
                return;

            if (motion.MaterialAnimations[i].HasDiffuse && motion.MaterialAnimations[i].Diffuse != null)
            {
                Vector4 dif = mat.Diffuse;
                int index = motion.MaterialAnimations[i].Diffuse.FindIndex(x => x.Time == CurrentFrame);
                if (index < 0) //Interpolate if there is no keyframe at this frame
                {
                    GmoKeyFrame? Before = motion.MaterialAnimations[i].Diffuse.Where(x => x.Time < CurrentFrame)
                        .OrderByDescending(x => x.Time).FirstOrDefault();

                    GmoKeyFrame? After = motion.MaterialAnimations[i].Diffuse.Where(x => x.Time > CurrentFrame)
                        .OrderBy(x => x.Time).FirstOrDefault();

                    if (Before.Value.Values != null && After.Value.Values != null && !motion.MaterialAnimations[i].IsConstant)
                    {
                        dif = Vector4.Lerp(new Vector4(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2], Before.Value.Values[3]),
                            new Vector4(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2], After.Value.Values[3]),
                            (CurrentFrame - Before.Value.Time) / (After.Value.Time - Before.Value.Time));
                    }
                    else if (Before.Value.Values != null && After.Value.Values == null ||
                            (Before.Value.Values != null && motion.MaterialAnimations[i].IsConstant))
                        dif = new Vector4(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2], Before.Value.Values[3]);
                    else if (Before.Value.Values == null && After.Value.Values != null)
                        dif = new Vector4(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2], After.Value.Values[3]);
                }
                else
                    dif = new(motion.MaterialAnimations[i].Diffuse[index].Values[0],
                        motion.MaterialAnimations[i].Diffuse[index].Values[1],
                        motion.MaterialAnimations[i].Diffuse[index].Values[2],
                        motion.MaterialAnimations[i].Diffuse[index].Values[3]);

                ShaderProgram.Set("diffuseColor", dif);
            }
            if (motion.MaterialAnimations[i].HasAmbient && motion.MaterialAnimations[i].Ambient != null)
            {
                Vector4 amb = mat.Ambient;
                int index = motion.MaterialAnimations[i].Ambient.FindIndex(x => x.Time == CurrentFrame);
                if (index < 0) //Interpolate if there is no keyframe at this frame
                {
                    GmoKeyFrame? Before = motion.MaterialAnimations[i].Ambient.Where(x => x.Time < CurrentFrame)
                        .OrderByDescending(x => x.Time).FirstOrDefault();

                    GmoKeyFrame? After = motion.MaterialAnimations[i].Ambient.Where(x => x.Time > CurrentFrame)
                        .OrderBy(x => x.Time).FirstOrDefault();

                    if (Before.Value.Values != null && After.Value.Values != null && !motion.MaterialAnimations[i].IsConstant)
                    {
                        amb = Vector4.Lerp(new Vector4(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2], Before.Value.Values[3]),
                            new Vector4(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2], After.Value.Values[3]),
                            (CurrentFrame - Before.Value.Time) / (After.Value.Time - Before.Value.Time));
                    }
                    else if (Before.Value.Values != null && After.Value.Values == null ||
                            (Before.Value.Values != null && motion.MaterialAnimations[i].IsConstant))
                        amb = new Vector4(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2], Before.Value.Values[3]);
                    else if (Before.Value.Values == null && After.Value.Values != null)
                        amb = new Vector4(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2], After.Value.Values[3]);
                }
                else
                    amb = new(motion.MaterialAnimations[i].Ambient[index].Values[0],
                        motion.MaterialAnimations[i].Ambient[index].Values[1],
                        motion.MaterialAnimations[i].Ambient[index].Values[2],
                        motion.MaterialAnimations[i].Ambient[index].Values[3]);
                ShaderProgram.Set("ambientColor", amb);
            }

            if (motion.MaterialAnimations[i].HasTexCrop && motion.MaterialAnimations[i].TexCrop != null)
            {
                Vector4 crop = new Vector4(0, 0, 1, 1);
                int index = motion.MaterialAnimations[i].TexCrop.FindIndex(x => x.Time == CurrentFrame);
                if (index < 0) //Interpolate if there is no keyframe at this frame
                {
                    GmoKeyFrame? Before = motion.MaterialAnimations[i].TexCrop.Where(x => x.Time < CurrentFrame)
                        .OrderByDescending(x => x.Time).FirstOrDefault();

                    GmoKeyFrame? After = motion.MaterialAnimations[i].TexCrop.Where(x => x.Time > CurrentFrame)
                        .OrderBy(x => x.Time).FirstOrDefault();

                    if (Before.Value.Values != null && After.Value.Values != null && !motion.MaterialAnimations[i].IsConstant)
                    {
                        crop = Vector4.Lerp(new Vector4(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2], Before.Value.Values[3]),
                            new Vector4(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2], After.Value.Values[3]),
                            (CurrentFrame - Before.Value.Time) / (After.Value.Time - Before.Value.Time));
                    }
                    else if (Before.Value.Values != null && After.Value.Values == null ||
                            (Before.Value.Values != null && motion.MaterialAnimations[i].IsConstant))
                        crop = new Vector4(Before.Value.Values[0], Before.Value.Values[1], Before.Value.Values[2], Before.Value.Values[3]);
                    else if (Before.Value.Values == null && After.Value.Values != null)
                        crop = new Vector4(After.Value.Values[0], After.Value.Values[1], After.Value.Values[2], After.Value.Values[3]);
                }
                else
                    crop = new(motion.MaterialAnimations[i].TexCrop[index].Values[0],
                        motion.MaterialAnimations[i].TexCrop[index].Values[1],
                        motion.MaterialAnimations[i].TexCrop[index].Values[2],
                        motion.MaterialAnimations[i].TexCrop[index].Values[3]);

                Vector2 TO = new(crop.X, crop.Y);
                Vector2 TS = new(crop.Z, crop.W);
                ShaderProgram.Set("texOffset", TO);
                ShaderProgram.Set("texScale", TS);
            }
        }
        private void Bind(Material mat)
        {
            if (ForceNoCulling || !mat.BackFaceCull)
                GL.Disable(EnableCap.CullFace);
            else
                GL.Enable(EnableCap.CullFace);

            if (mat.DepthTest)
                GL.Enable(EnableCap.DepthTest);
            else
                GL.Disable(EnableCap.DepthTest);
            if (mat.FlipFaces)
                GL.FrontFace(FrontFaceDirection.Cw);
            else
                GL.FrontFace(FrontFaceDirection.Ccw);

            if (mat.NoLighting || ignoreLighting)
                ShaderProgram.Set("ignoreLighting", 1);
            else
                ShaderProgram.Set("ignoreLighting", 0);

            if (mat.NoTransparency || ignoreTransparency)
                ShaderProgram.Set("ignoreTransparency", 1);
            else
                ShaderProgram.Set("ignoreTransparency", 0);

            if (mat.BlendFunction != null)
            {
                BlendingFactor Source;
                switch (mat.BlendFunction.Source)
                {
                    case GmoBlendValueType.ZERO:
                        Source = BlendingFactor.Zero;
                        break;
                    case GmoBlendValueType.SRC_COLOR:
                        Source = BlendingFactor.SrcColor;
                        break;
                    case GmoBlendValueType.DST_COLOR:
                        Source = BlendingFactor.DstColor;
                        break;
                    case GmoBlendValueType.SRC_ALPHA:
                        Source = BlendingFactor.SrcAlpha;
                        break;
                    case GmoBlendValueType.DST_ALPHA:
                        Source = BlendingFactor.DstAlpha;
                        break;
                    case GmoBlendValueType.INV_SRC_COLOR:
                        Source = BlendingFactor.OneMinusSrcColor;
                        break;
                    case GmoBlendValueType.INV_DST_COLOR:
                        Source = BlendingFactor.OneMinusDstColor;
                        break;
                    case GmoBlendValueType.INV_SRC_ALPHA:
                        Source = BlendingFactor.OneMinusSrcAlpha;
                        break;
                    case GmoBlendValueType.INV_DST_ALPHA:
                        Source = BlendingFactor.OneMinusDstAlpha;
                        break;
                    default:
                        Source = BlendingFactor.One;
                        break;
                }
                BlendingFactor Destination;
                switch (mat.BlendFunction.Destination)
                {
                    case GmoBlendValueType.ZERO:
                        Destination = BlendingFactor.Zero;
                        break;
                    case GmoBlendValueType.SRC_COLOR:
                        Destination = BlendingFactor.SrcColor;
                        break;
                    case GmoBlendValueType.DST_COLOR:
                        Destination = BlendingFactor.DstColor;
                        break;
                    case GmoBlendValueType.SRC_ALPHA:
                        Destination = BlendingFactor.SrcAlpha;
                        break;
                    case GmoBlendValueType.DST_ALPHA:
                        Destination = BlendingFactor.DstAlpha;
                        break;
                    case GmoBlendValueType.INV_SRC_COLOR:
                        Destination = BlendingFactor.OneMinusSrcColor;
                        break;
                    case GmoBlendValueType.INV_DST_COLOR:
                        Destination = BlendingFactor.OneMinusDstColor;
                        break;
                    case GmoBlendValueType.INV_SRC_ALPHA:
                        Destination = BlendingFactor.OneMinusSrcAlpha;
                        break;
                    case GmoBlendValueType.INV_DST_ALPHA:
                        Destination = BlendingFactor.OneMinusDstAlpha;
                        break;
                    default:
                        Destination = BlendingFactor.One;
                        break;
                }
                switch (mat.BlendFunction.Function)
                {
                    case GmoBlendFuncType.ADD:
                        GL.BlendEquation(BlendEquationMode.FuncAdd);
                        break;
                    case GmoBlendFuncType.SUB:
                        GL.BlendEquation(BlendEquationMode.FuncSubtract);
                        break;
                    case GmoBlendFuncType.REV:
                        GL.BlendEquation(BlendEquationMode.FuncReverseSubtract);
                        break;
                    case GmoBlendFuncType.MIN:
                        GL.BlendEquation(BlendEquationMode.Min);
                        break;
                    case GmoBlendFuncType.MAX:
                        GL.BlendEquation(BlendEquationMode.Max);
                        break;
                    case GmoBlendFuncType.DIFF:
                        GL.BlendEquation(BlendEquationMode.FuncSubtract);
                        Source = BlendingFactor.One;
                        Destination = BlendingFactor.One;
                        break;
                }
                GL.BlendFunc(Source, Destination);
            }
            else
            {
                //GL.DepthFunc(DepthFunction.Less);
                GL.BlendEquation(BlendEquationMode.FuncAdd);
                GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            }

            if (mat.HasTexture == 1 && !ignoreTextures)
            {
                int Index = Textures.FindIndex(x => x.Name == mat.TextureName);
                if (Index != -1)
                {
                    BindTexture(Textures[Index].Id);
                    ShaderProgram.Set("isTextured", 1);
                    int min = (int)TextureMagFilter.Linear;
                    int mag = min;
                    if (mat.FilterMode != null)
                    {
                        if (mat.FilterMode.Min == GmoTexFilterType.NEAREST ||
                            mat.FilterMode.Min == GmoTexFilterType.NEAREST_MIPMAP_NEAREST
                            || mat.FilterMode.Min == GmoTexFilterType.NEAREST_MIPMAP_LINEAR)
                            min = (int)TextureMagFilter.Nearest;

                        if (mat.FilterMode.Mag == GmoTexFilterType.NEAREST ||
                            mat.FilterMode.Mag == GmoTexFilterType.NEAREST_MIPMAP_NEAREST
                            || mat.FilterMode.Mag == GmoTexFilterType.NEAREST_MIPMAP_LINEAR)
                            mag = (int)TextureMagFilter.Nearest;
                    }
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, min);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, mag);

                    Vector2 TexScale = Vector2.One;
                    Vector2 TexOffset = Vector2.Zero;
                    if (mat.TextureCrop != null)
                    {
                        TexOffset = new(mat.TextureCrop.Crop.X, mat.TextureCrop.Crop.Y);
                        TexScale = new(mat.TextureCrop.Crop.Z, mat.TextureCrop.Crop.W);
                    }
                    ShaderProgram.Set("texOffset", TexOffset);
                    ShaderProgram.Set("texScale", TexScale);

                }
                else
                {
                    ShaderProgram.Set("isTextured", 0);
                    Debug.WriteLine($"Could not load: {mat.TextureName}");
                    mat.HasTexture = 0;
                }
            }
            else
                ShaderProgram.Set("isTextured", 0);

            ShaderProgram.Set("diffuseColor", mat.Diffuse);
            //ShaderProgram.Set("specular", mat.Specular);
            //ShaderProgram.Set("emission", mat.Emission);
            ShaderProgram.Set("ambientColor", mat.Ambient);
            //ShaderProgram.Set("reflection", mat.Reflection);
            //ShaderProgram.Set("refraction", mat.Refraction);
            //ShaderProgram.Set("bump", mat.Bump);
        }
        private void Bind(Mesh model)
        {
            if (model.VertexBufferId == 0)
                return;
            Material mat = Materials.Find(x => x.Name == model.MatName);
            if (mat.Diffuse.W == 0)
                return;
            GL.BindBuffer(BufferTarget.ArrayBuffer, model.VertexBufferId);
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 4 * 20, 0); //Position
            GL.EnableVertexAttribArray(1);
            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 4 * 20, 4 * 3);//Normal
            GL.EnableVertexAttribArray(2);
            GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, 4 * 20, 4 * 6);//UV
            GL.EnableVertexAttribArray(3);
            GL.VertexAttribPointer(3, 4, VertexAttribPointerType.Float, false, 4 * 20, 4 * 8);//Color
            GL.EnableVertexAttribArray(4);
            GL.VertexAttribPointer(4, 4, VertexAttribPointerType.Float, false, 4 * 20, 4 * 12);//Rigging1
            GL.EnableVertexAttribArray(5);
            GL.VertexAttribPointer(5, 4, VertexAttribPointerType.Float, false, 4 * 20, 4 * 16);//Rigging2

            BeginMode mode = BeginMode.Triangles;
            switch (model.PrimMode)
            {
                case GmoPrimMode.POINTS:
                    mode = BeginMode.Points;
                    break;
                case GmoPrimMode.LINES:
                    mode = BeginMode.Lines;
                    break;
                case GmoPrimMode.LINE_STRIP:
                    mode = BeginMode.LineStrip;
                    break;
                case GmoPrimMode.RECTANGLES:
                    mode = BeginMode.Quads;
                    break;
                case GmoPrimMode.TRIANGLES:
                    break;
                default:
                    Debug.WriteLine($"Unsupported PrimMode: {model.PrimMode}");
                    return;
            }

            Matrix4 ParentTransform = Matrix4.Identity;
            Bone? parent = Bones.Find(x => x.Name == model.ParentName);
            if (!string.IsNullOrEmpty(model.ParentName) && parent != null)
            {
                ParentTransform = CurrentMotion > -1 ? parent.GetAnimatedTransform(Motions[CurrentMotion], CurrentFrame)
                    : parent.Transform;
            }
            ShaderProgram.Set("parentMatrix", ParentTransform);
            ShaderProgram.Set("hasRigging", model.HasRigging && model.Bones != null ? 1 : 0);
            if (model.HasRigging && model.Bones != null)
            {
                Matrix4[] BoneTransforms = new Matrix4[8];
                for (int i = 0; i < model.Bones.Length; i++)
                {
                    if (!string.IsNullOrEmpty(model.Bones[i]))
                    {
                        Bone? b = Bones.Find(x => x.Name == model.Bones[i]);
                        if (b != null)
                        {
                            BoneTransforms[i] = CurrentMotion > -1 ?
                                b.GetAnimatedTransform(Motions[CurrentMotion], CurrentFrame)
                                : b.Transform;
                            continue;
                        }
                    }
                    BoneTransforms[i] = Matrix4.Identity;
                }
                ShaderProgram.Set("boneMatrices", BoneTransforms);

                ShaderProgram.Set("inverseBindMatrices", model.Offsets);
            }

            if (CurrentMotion > -1)
                Bind(mat, Motions[CurrentMotion], CurrentFrame);
            else
                Bind(mat);
            ShaderProgram.Set("special", model.Special ? 1 : 0);
            // bind model
            GL.BindBuffer(BufferTarget.ArrayBuffer, model.VertexBufferId);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, model.IndexBufferId);
            GL.DrawElements(mode, model.IndexCount, DrawElementsType.UnsignedShort, 0);

            //unbind
            GL.DisableVertexAttribArray(0);
            GL.DisableVertexAttribArray(1);
            GL.DisableVertexAttribArray(2);
            GL.DisableVertexAttribArray(3);
            GL.DisableVertexAttribArray(4);
            GL.DisableVertexAttribArray(5);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
        }
        private static void BindTexture(int texture)
        {
            if (texture == 0 || texture == CurrentTextureId)
                return;

            GL.BindTexture(TextureTarget.Texture2D, texture);
            CurrentTextureId = texture;
        }
        private void ModelViewerPaint(object sender, PaintEventArgs e)
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            ShaderProgram.Bind();

            if (OnlyBones || OnlyModel)
                Camera.Position = GetCameraTranslation(ModelBoundingSphere);
            else if (CurrentMaterial != string.Empty)
                Camera.Position = GetCameraTranslation(MaterialPreviewBoundingSphere);
            else
                Camera.Position = GetCameraTranslation(CurrentBoundingSphere);



            ShaderProgram.Set("parentMatrix", Matrix4.Identity);
            ShaderProgram.Set("hasRigging", 0);
            if (CurrentTexture != String.Empty)
            {
                ShaderProgram.Set("onlyTexture", 1);
                TextureView = true;
                Matrix4 Proj = Matrix4.Identity;
                Proj *= Matrix4.CreateScale(TexScale, TexScale, 1);
                Proj *= Matrix4.CreateTranslation(TexPos);
                ShaderProgram.Set("projection", Proj);
                ShaderProgram.Set("view", Matrix4.Identity);
            }
            else
            {
                ShaderProgram.Set("onlyTexture", 0);
                TextureView = false;
                Camera.Bind(ShaderProgram, Control, Translate, Rotate, Offset);
            }

            if (CurrentTexture != string.Empty)
            {
                DrawTexture();
                for (int i = 0; i < Current.Count; i++)
                    Bind(Current[i]);
            }
            else if (OnlyBones)
            {
                if (DisplayBones)
                {
                    for (int i = 0; i < Model.Count; i++)
                        Bind(Model[i]);
                }
                DrawSkeleton();
            }
            else if (CurrentMaterial != string.Empty)
                DrawMaterial();
            else if (OnlyModel)
            {
                for (int i = 0; i < Model.Count; i++)
                    Bind(Model[i]);
                if (DisplayBones)
                    DrawSkeleton();
            }
            else
            {
                for (int i = 0; i < Current.Count; i++)
                    Bind(Current[i]);
            }

            Control.SwapBuffers();
        }
        internal void LoadTextures(List<GmoTreeTexture> textures)
        {
            ClearTextures();
            Textures = new List<Texture>(textures.Count);
            for (int i = 0; i < textures.Count; i++)
            {
                Debug.WriteLine($"Binding texture: {textures[i].Name}");

                if (textures[i].Texture != null)
                {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                    int Id = GL.GenTexture();
                    GL.BindTexture(TextureTarget.Texture2D, Id);

                    BitmapData data = textures[i].Texture.LockBits(new Rectangle(0, 0, textures[i].Texture.Width, textures[i].Texture.Height), ImageLockMode.ReadOnly,
                        System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMagFilter.Linear);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

                    OpenTK.Graphics.OpenGL.PixelFormat PF = textures[i]._Format == "GIM" && SwapGim
                        ? OpenTK.Graphics.OpenGL.PixelFormat.Rgba :
                        OpenTK.Graphics.OpenGL.PixelFormat.Bgra;

                    GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, data.Width, data.Height,
                        0, PF, PixelType.UnsignedByte, data.Scan0);
                    textures[i].Texture.UnlockBits(data);
                    Textures.Add(new(textures[i].Name, Id, new Point(textures[i].Texture.Width, textures[i].Texture.Height)));
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                }
            }
        }
        private float GetMultiplier()
        {
            float Multiplier = 1f;
            KeyboardState State = Keyboard.GetState();
            if (State.IsKeyDown(Key.ShiftLeft))
                Multiplier *= 5f;
            else if (State.IsKeyDown(Key.ControlLeft))
                Multiplier *= 0.5f;

            return Multiplier;
        }
        private void OnPreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
        {
            e.IsInputKey = true;
        }
        public void PauseAnimation()
        {
            AnimationPlaying = false;
            AnimationTimer.Stop();
        }
        public void PlayAnimation()
        {
            if (CurrentMotion > -1)
            {
                AnimationPlaying = true;
                AnimationTimer.Start();
            }
        }
        public void ToggleAnimation()
        {
            if (AnimationPlaying)
                PauseAnimation();
            else
                PlayAnimation();
        }
        private void OnKeyDown(Object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (!ModelLoaded)
                return;
            bool Update = false;
            float Multiplier = 1f;
            if (e.Shift)
                Multiplier *= 5f;
            if (e.Control)
                Multiplier *= 0.5f;

            if (TextureView)
            {
                if (e.KeyCode == Keys.Z || e.KeyCode == Keys.Add)
                {
                    TexScale += TexScale * (0.05f * Multiplier) * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 5000f : 1);
                    Update = true;
                }

                if (e.KeyCode == Keys.X || e.KeyCode == Keys.Subtract)
                {
                    float ts = TexScale += TexScale * (-0.05f * Multiplier) * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 5000f : 1);
                    if (ts > 0)
                        TexScale = ts;
                    Update = true;
                }
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                {
                    TexScale = 1;
                    TexPos = Vector3.Zero;
                    Update = true;
                }
                if (e.KeyCode == Keys.F)
                {
                    Point = !Point;
                    Update = true;
                }

                if (e.KeyCode == Keys.W)
                {
                    TexPos.Y -= -0.05f * Multiplier * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 5000f : 1);
                    Update = true;
                }
                if (e.KeyCode == Keys.S)
                {
                    TexPos.Y -= 0.05f * Multiplier * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 5000f : 1);
                    Update = true;
                }
                if (e.KeyCode == Keys.A)
                {
                    TexPos.X -= 0.05f * Multiplier * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 5000f : 1);
                    Update = true;
                }
                if (e.KeyCode == Keys.D)
                {
                    TexPos.X -= -0.05f * Multiplier * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 5000f : 1);
                    Update = true;
                }
            }
            else
            {
                if (e.KeyCode == Keys.Enter)
                {
                    Translate = Vector3.Zero;
                    Rotate = Vector3.Zero;
                    Update = true;
                }
                if (e.KeyCode == Keys.O)
                {
                    ignoreTransparency = !ignoreTransparency;
                    Update = true;
                }
                if (e.KeyCode == Keys.T)
                {
                    ignoreTextures = !ignoreTextures;
                    Update = true;
                }
                if (e.KeyCode == Keys.L)
                {
                    ignoreLighting = !ignoreLighting;
                    Update = true;
                }
                if (e.KeyCode == Keys.F)
                {
                    Wireframe = !Wireframe;
                    Update = true;
                }
                if (e.KeyCode == Keys.C)
                {
                    ForceNoCulling = !ForceNoCulling;
                    Update = true;
                }
                if (e.KeyCode == Keys.B)
                {
                    DisplayBones = !DisplayBones;
                    Update = true;
                }

                if (e.KeyCode == Keys.Z || e.KeyCode == Keys.Add)
                {
                    Translate += new Vector3(0, 0, -5f * Multiplier);
                    Update = true;
                }

                if (e.KeyCode == Keys.X || e.KeyCode == Keys.Subtract)
                {
                    Translate += new Vector3(0, 0, 5f * Multiplier);
                    Update = true;
                }

                if (e.KeyCode == Keys.W)
                {
                    Translate.Y -= -5f * Multiplier;
                    Update = true;
                }
                if (e.KeyCode == Keys.S)
                {
                    Translate.Y -= 5f * Multiplier;
                    Update = true;
                }
                if (e.KeyCode == Keys.A)
                {
                    if (RotateModels)
                        Translate.X -= -5f * Multiplier;
                    else
                        Translate.X -= 5f * Multiplier;
                    Update = true;
                }
                if (e.KeyCode == Keys.D)
                {
                    if (RotateModels)
                        Translate.X -= 5f * Multiplier;
                    else
                        Translate.X -= -5f * Multiplier;
                    Update = true;
                }

                if (e.KeyCode == Keys.Left)
                {
                    Rotate.Y -= 0.1f * Multiplier;
                    Update = true;
                }
                if (e.KeyCode == Keys.Right)
                {
                    Rotate.Y -= -0.1f * Multiplier;
                    Update = true;
                }
                if (e.KeyCode == Keys.Down)
                {
                    Rotate.X -= 0.1f * Multiplier;
                    Update = true;
                }
                if (e.KeyCode == Keys.Up)
                {
                    Rotate.X -= -0.1f * Multiplier;
                    Update = true;
                }
            }
            
            if (Update)
                Control.Invalidate();
        }
        public void OnMouseMove(object? sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (!ModelLoaded)
                return;
            Point MouseDelta = e.Location;
            MouseDelta.X -= LastMousePosition.X;
            MouseDelta.Y -= LastMousePosition.Y;
            float Multiplier = GetMultiplier();
            float Depth = 50f;
            float Width = 50f;
            float Height = 50f;

            if (e.Button.HasFlag(MouseButtons.Middle))
            {
                if (TextureView)
                {
                    float ts = TexScale + (TexScale * MouseDelta.Y * Depth * 0.0001f * Multiplier);
                    if (ts > 0)
                        TexScale = ts;
                }
                else
                {
                    if (RotateModels)
                        Translate.Z -= MouseDelta.Y * Depth * 0.01f * Multiplier * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 0.015f : 1);
                    else
                        Translate.Z += MouseDelta.Y * Depth * 0.01f * Multiplier * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 0.015f : 1);
                }
                Control.Invalidate();
            }
            else if (e.Button.HasFlag(MouseButtons.Right))
            {
                float t = Translate.Z > -100 && Translate.Z < 100 ? 100f : Translate.Z; // avoid being too slow at close range
                float d = (Depth + t) / Depth * 2f;
                if (d < 0) d *= -1; // avoid reversing
                float w = (Width / Control.Width) * d * Multiplier;
                float h = (Height / Control.Height) * d * Multiplier;
                if (TextureView)
                {
                    TexPos.X += MouseDelta.X * w * 0.01f;
                    TexPos.Y -= MouseDelta.Y * h * 0.01f;
                }
                else
                {
                    if (RotateModels)
                        Translate.X -= MouseDelta.X * w * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 0.015f : 1);
                    else
                        Translate.X += MouseDelta.X * w * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 0.015f : 1);
                    Translate.Y -= MouseDelta.Y * h * (OnlyBones || OnlyModel ? ModelBoundingSphere.Radius * 0.015f: 1);
                }
                Control.Invalidate();
            }
            else if (e.Button.HasFlag(MouseButtons.Left) && !TextureView)
            {
                Rotate.Y += MouseDelta.X * 0.02f * Multiplier;
                if (RotateModels)
                    Rotate.X -= MouseDelta.Y * 0.02f * Multiplier;
                else
                    Rotate.X += MouseDelta.Y * 0.02f * Multiplier;
                Control.Invalidate();
            }

            LastMousePosition = e.Location;
        }
        public void OnMouseScroll(object? sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (!ModelLoaded)
                return;
            if (TextureView)
            {
                float ts = TexScale += TexScale * (e.Delta * GetMultiplier() * 0.0001f);
                if (ts > 0)
                    TexScale = ts;
            }
            else
            {
                if (RotateModels)
                    Translate.Z -= e.Delta * GetMultiplier() * 0.1f;
                else
                    Translate.Z += e.Delta * GetMultiplier() * 0.1f;
            }
            Control.Invalidate();
        }
        public void ApplyConfig(Config config)
        {
            RotateModels = config.RotateModels;
            BgColor = config.BackgroundColor;
        }
    }
    public struct BoundingSphere
    {
        public float Radius;
        public Vector3 Center;
        public BoundingSphere()
        {
            Radius = 0;
            Center = Vector3.Zero;
        }
        public BoundingSphere(Vector3 center, float radius)
        {
            Radius = radius;
            Center = center;
        }
        public BoundingSphere(Vector3 min, Vector3 max)
        {
            Center = (min + max) / 2.0f;
            Radius = Vector3.Distance(min, max) / 2.0f;
        }
        public BoundingSphere(BoundingSphere[] boundingSpheres)
        {
            BoundingSphere Main = new(Vector3.Zero, 0f);

            for (int i = 0; i < boundingSpheres.Length; i++)
                Main.Merge(boundingSpheres[i]);

            Radius = Main.Radius;
            Center = Main.Center;
        }
        public BoundingSphere(BoundingSphere Og, BoundingSphere New)
        {
            Og.Merge(New);
            Center = Og.Center;
            Radius = Og.Radius;
        }
        public void Merge(BoundingSphere NewSphere)
        {
            Merge(NewSphere, Matrix4.Identity);
        }
        public void Merge(BoundingSphere NewSphere, Matrix4 ParentTransform)
        {
            Vector3 NewCenter = Vector3.TransformPosition(NewSphere.Center, ParentTransform);
            Vector3 scale = ParentTransform.ExtractScale();
            float NewRadius = NewSphere.Radius * Math.Max(scale.X, Math.Max(scale.Y, scale.Z));
            Vector3 difference = NewCenter - Center;
            float distance = difference.Length;
            if (distance <= Radius + NewRadius)
            {
                if (distance <= Radius - NewRadius)
                    return;
                if (distance <= NewRadius - Radius)
                {
                    Center = NewCenter;
                    Radius = NewRadius;
                    return;
                }
            }
            float leftRadius = Math.Max(Radius - distance, NewRadius);
            float rightRadius = Math.Max(Radius + distance, NewRadius);
            Vector3 leftToRight = Center + difference * (leftRadius / (leftRadius + rightRadius));
            Center = leftToRight;
            Radius = (leftRadius + rightRadius) / 2.0f;
        }

    }
    public struct Camera
    {
        public Vector3 Position;
        public Vector3 Forward;
        public Vector3 Up;
        public float FOV;
        public Camera()
        {
            Forward = -Vector3.UnitZ;
            Up = Vector3.UnitY;
            Position = new Vector3(0, 150, -250);
            FOV = 60f;
        }
        public void Bind(Shader shader, GLControl control, Vector3 translate, Vector3 rotate, Vector3 offset)
        {
            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(FOV), (float)control.Width / control.Height, 0.1f, 10000000.0f);
            Vector3 Target = Position + (Forward * -1);
            Matrix4 view = Matrix4.LookAt(Position, Target, Up);

            Matrix4 tmp = Matrix4.CreateTranslation(translate);
            view = Matrix4.Mult(tmp, view);
            tmp = Matrix4.CreateRotationX(rotate.X);
            view = Matrix4.Mult(tmp, view);
            tmp = Matrix4.CreateRotationY(rotate.Y);
            view = Matrix4.Mult(tmp, view);
            tmp = Matrix4.CreateRotationZ(rotate.Z);
            view = Matrix4.Mult(tmp, view);
            tmp = Matrix4.CreateTranslation(offset);
            view = Matrix4.Mult(tmp, view);
            shader.Set("projection", projection);
            shader.Set("view", view);
        }
    }
    public class Mesh : IDisposable
    {
        public int VertexBufferId;
        public int IndexBufferId;
        public int VertexCount;
        public int IndexCount;
        public string MatName;
        public BoundingSphere Bounding;
        public GmoPrimMode PrimMode;
        public bool Special;
        public string ParentName;
        public bool HasRigging;
        public bool HasOffsets;
        public string[]? Bones;
        public Matrix4[]? Offsets;
        public int ZSort;
        public Mesh(int vertexBufferId, int indexBufferId, int vertexCount, int indexCount, string matName, GmoPrimMode primMode, BoundingSphere bounding, bool special = false, string parentName = "", string[]? bones = null, Matrix4[]? offsets = null, int zSort = -1)
        {
            VertexBufferId = vertexBufferId;
            IndexBufferId = indexBufferId;
            VertexCount = vertexCount;
            IndexCount = indexCount;
            MatName = matName;
            PrimMode = primMode;
            Bounding = bounding;
            Special = special;
            ParentName = parentName;
            HasRigging = bones != null;
            Bones = bones;
            HasOffsets = offsets != null;
            Offsets = offsets;
            ZSort = zSort;
        }
        public void Dispose()
        {
            GL.DeleteBuffer(VertexBufferId);
            GL.DeleteVertexArray(IndexBufferId);
        }
    }
    public struct Material
    {
        public string Name;
        public Vector4 Diffuse;
        public Vector4 Specular;
        public Vector3 Emission;
        public Vector4 Ambient;
        public float Reflection;
        public float Refraction;
        public float Bump;
        public int HasTexture;
        public string TextureName;
        public bool BackFaceCull;
        public bool DepthTest;
        public bool FlipFaces;
        public bool NoLighting;
        public bool NoTransparency;
        public GmoBlendFunc? BlendFunction;
        public GmoTexFilter? FilterMode;
        public GmoTexCrop? TextureCrop;
        public Material(string name, int hasTexture, string textureName, Vector4 diffuse, Vector4 specular, Vector3 emission, Vector4 ambient, float reflection, float refraction, float bump, bool backFaceCull, bool depthTest, bool flipFaces, bool noLighting, bool noTransparency, GmoBlendFunc? blendFunction, GmoTexFilter? filterMode, GmoTexCrop? textureCrop)
        {
            Name = name;
            HasTexture = hasTexture;
            TextureName = textureName;
            Diffuse = diffuse;
            Specular = specular;
            Emission = emission;
            Ambient = ambient;
            Reflection = reflection;
            Refraction = refraction;
            Bump = bump;
            BackFaceCull = backFaceCull;
            DepthTest = depthTest;
            FlipFaces = flipFaces;
            NoLighting = noLighting;
            NoTransparency = noTransparency;
            BlendFunction = blendFunction;
            FilterMode = filterMode;
            TextureCrop = textureCrop;
        }
    }
    public struct Vertex
    {
        public Vector3 Position;
        public Vector3 Normal;
        public Vector2 UV;
        public Vector4 Color;
        public Vector4 Rigging1;
        public Vector4 Rigging2;
    }
    public class Texture : IDisposable
    {
        public string Name;
        public int Id;
        public Point Size;
        public Texture(string name, int id, Point size)
        {
            Name = name;
            Id = id;
            Size = size;
        }
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
