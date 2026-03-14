using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using System.Windows.Forms;
using PiosGmoLibrary;
using PiosGmoLibrary.GmoChunks;
using static PiosGmoLibrary.GmoEnums;
using static PiosGmoLibrary.Functions;
using System.ComponentModel;
using static GJ.IO.BitMapMethods;
using System.Globalization;
using System.Diagnostics;

namespace GmoEditor
{
    public class GmoTree
    {
        public static string v(Vector2? val)
        {
            if (val.HasValue)
                return $"{f(val.Value.X)} {f(val.Value.Y)}";
            else
                return "unset";
        }
        public static string v(Vector3? val)
        {
            if (val.HasValue)
                return $"{f(val.Value.X)} {f(val.Value.Y)} {f(val.Value.Z)}";
            else
                return "unset";
        }
        public static string v(Vector4? val)
        {
            if (val.HasValue)
                return $"{f(val.Value.X)} {f(val.Value.Y)} {f(val.Value.Z)} {f(val.Value.W)}";
            else
                return "unset";
        }
        public static string v(Quaternion? val)
        {
            return q(val);
        }
        public static string q(Quaternion? val)
        {
            if (val.HasValue)
                return $"{f(val.Value.X)} {f(val.Value.Y)} {f(val.Value.Z)} {f(val.Value.W)}";
            else
                return "unset";
        }
        public static string f(float val)
        {
            return val.ToString("0.###", CultureInfo.InvariantCulture);
        }
        public static Vector3? ParseV3(string Input)
        {
            while (Input.Contains("  "))
                Input = Input.Replace("  ", " ");

            string[] numbers = Input.Split(' ');

            if (numbers.Length < 3)
                return null;
            if (!float.TryParse(numbers[0], out float x) ||
               !float.TryParse(numbers[1], out float y) ||
               !float.TryParse(numbers[2], out float z))
                return null;

            return new Vector3(x, y, z);
        }
        public static Vector2? ParseV2(string Input)
        {
            while (Input.Contains("  "))
                Input = Input.Replace("  ", " ");

            string[] numbers = Input.Split(' ');

            if (numbers.Length < 2)
                return null;
            if (!float.TryParse(numbers[0], out float x) ||
               !float.TryParse(numbers[1], out float y))
                return null;

            return new Vector2(x, y);
        }
        public static Vector4? ParseV4(string Input)
        {
            while (Input.Contains("  "))
                Input = Input.Replace("  ", " ");

            string[] numbers = Input.Split(' ');

            if (numbers.Length < 4)
                return null;
            if (!float.TryParse(numbers[0], out float x) ||
               !float.TryParse(numbers[1], out float y) ||
               !float.TryParse(numbers[2], out float z) ||
               !float.TryParse(numbers[3], out float w))
                return null;

            return new Vector4(x, y, z, w);
        }
        public static Quaternion? ParseQ(string Input)
        {
            while (Input.Contains("  "))
                Input = Input.Replace("  ", " ");

            string[] numbers = Input.Split(' ');

            if (numbers.Length < 4)
                return null;
            if (!float.TryParse(numbers[0], out float x) ||
               !float.TryParse(numbers[1], out float y) ||
               !float.TryParse(numbers[2], out float z) ||
               !float.TryParse(numbers[3], out float w))
                return null;

            return new Quaternion(x, y, z, w);
        }
        public static int ParseCommonFormat(string Input)
        {
            Input = Input.ToUpper();
            if (Input.Contains("FLOAT"))
                return 3;
            else if (Input.Contains("SHORT"))
                return 2;
            else if (Input.Contains("BYTE"))
                return 1;
            else
                return 0;
        }
        public static string GetCommonFormat(int Input)
        {
            if (Input == 3)
                return "FLOAT";
            else if (Input == 2)
                return "SHORT";
            else
                return "BYTE";
        }
        public static int ParseColorFormat(string Input)
        {
            Input = Input.ToUpper();
            if (Input.Contains("8888"))
                return 4;
            else if (Input.Contains("5650"))
                return 3;
            else if (Input.Contains("5551"))
                return 2;
            else if (Input.Contains("4444"))
                return 1;
            else if (Input.Contains("NONE"))
                return 0;
            else return -1;
        }
        public static string GetColorFormat(int Input)
        {
            if (Input == 4)
                return "8888";
            else if (Input == 3)
                return "5650";
            else if (Input == 2)
                return "5551";
            else if (Input == 1)
                return "4444";
            else return "NONE";
        }
        public class CommonFormatConverter : StringConverter
        {
            public override bool GetStandardValuesSupported(ITypeDescriptorContext? context) { return true; }
            public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context) { return true; }
            public override StandardValuesCollection? GetStandardValues(ITypeDescriptorContext? context)
            {
                string[] values = new string[] { "BYTE", "SHORT", "FLOAT" };
                return new StandardValuesCollection(values);
            }
        }
        public class ColorFormatConverter : StringConverter
        {
            public override bool GetStandardValuesSupported(ITypeDescriptorContext? context) { return true; }
            public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context) { return true; }
            public override StandardValuesCollection? GetStandardValues(ITypeDescriptorContext? context)
            {
                string[] values = new string[] { "NONE", "4444", "5551", "5650", "8888" };
                return new StandardValuesCollection(values);
            }
        }
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public abstract class GmoRenameableNode
        {
            public TreeNode Node;
            [Category("\tCommon")]
            [Description("Name of this chunk.\n" +
                "String (unlike other properties this one cannot be removed with \"unset\")")]
            public string Name { get; set; }

            [Category("\tCommon")]
            [Browsable(false)]
            public GmoModelTree Tree;
        }
        public abstract class GmoRenameableBDNode
        {
            public TreeNode Node;
            [Category("\tCommon")]
            [Description("Name of this chunk.\n" +
                "String (unlike other properties this one cannot be removed with \"unset\")")]
            public string Name { get; set; }
            [Category("\tCommon")]
            [Description("Amount of BlindData values stored in this chunk.")]
            public int BlindDataCount { get { return BlindData.Count; } }
            [Browsable(false)]
            public List<GmoBlindData> BlindData { get; set; }
            [Browsable(false)]
            public GmoModelTree Tree;
        }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public class GmoModelTree : GmoRenameableBDNode
        {
            [Category("Model")]
            [Description("Amount of Bones this model has.")]
            public int BoneCount { get { return Bones.Count; } }
            [Category("Model")]
            [Description("Amount of Parts this model has.")]
            public int PartCount { get { return Parts.Count; } }
            [Category("Model")]
            [Description("Amount of Materials this model has.")]
            public int MaterialCount { get { return Materials.Count; } }
            [Category("Model")]
            [Description("Amount of Textures this model has.")]
            public int TextureCount { get { return Textures.Count; } }
            [Category("Model")]
            [Description("Amount of Animations this model has.")]
            public int MotionCount { get { return Motions.Count; } }
            
            [Category("Model")]
            [DisplayName("VertexFormat")]
            [Description("Format that Vertex Coordinates are stored in.\n" +
                "Possible values: FLOAT, SHORT, BYTE")]
            [TypeConverter(typeof(CommonFormatConverter))]
            public string _VertexFormat
            {
                get { return GetCommonFormat(VertexFormat); }
                set { 
                    int val = ParseCommonFormat(value);
                    if (val != 0)
                        VertexFormat = val;
                } 
            }
            [Category("Model")]
            [DisplayName("NormalFormat")]
            [Description("Format that Vertex Normals are stored in.\n" +
                "Possible values: FLOAT, SHORT, BYTE")]
            [TypeConverter(typeof(CommonFormatConverter))]
            public string _NormalFormat
            {
                get { return GetCommonFormat(NormalFormat); }
                set {
                    int val = ParseCommonFormat(value);
                    if (val != 0)
                        NormalFormat = val;
                }
            }
            [Category("Model")]
            [DisplayName("UVFormat")]
            [Description("Format that UV Coordinates are stored in.\n" +
                "Possible values: FLOAT, SHORT, BYTE")]
            [TypeConverter(typeof(CommonFormatConverter))]
            public string _UVFormat
            {
                get { return GetCommonFormat(UVFormat); }
                set {
                    int val = ParseCommonFormat(value);
                    if (val != 0)
                        UVFormat = val;
                }
            }
            [Category("Model")]
            [DisplayName("WeightFormat")]
            [Description("Format that Vertex Weights are stored in.\n" +
                "Possible values: FLOAT, SHORT, BYTE")]
            [TypeConverter(typeof(CommonFormatConverter))]
            public string _WeightFormat
            {
                get { return GetCommonFormat(WeightFormat); }
                set {
                    int val = ParseCommonFormat(value);
                    if (val != 0)
                        WeightFormat = val;
                }
            }
            [Category("Model")]
            [DisplayName("ColorFormat")]
            [Description("Format that Vertex Colors are stored in.\n" +
                "Possible values: 8888, 5650, 5551, 4444")]
            [TypeConverter(typeof(ColorFormatConverter))]
            public string _ColorFormat
            {
                get { return GetColorFormat(ColorFormat); }
                set {
                    int val = ParseColorFormat(value);
                    if (val != -1)
                        ColorFormat = val;
                }
            }

            [Browsable(false)]
            public int VertexFormat;
            [Browsable(false)]
            public int NormalFormat;
            [Browsable(false)]
            public int UVFormat;
            [Browsable(false)]
            public int WeightFormat;
            [Browsable(false)]
            public int ColorFormat;

            [Browsable(false)]
            public List<GmoTreeBone> Bones { get; set; }
            [Browsable(false)]
            public List<GmoTreePart> Parts { get; set; }
            [Browsable(false)]
            public List<GmoTreeMaterial> Materials { get; set; }
            [Browsable(false)]
            public List<GmoTreeTexture> Textures { get; set; }
            [Browsable(false)]
            public List<GmoTreeMotion> Motions { get; set; }
            public class GmoTreeBone : GmoRenameableBDNode
            {
                [Category("Bone")]
                [DisplayName("Translate")]
                [Description("XYZ position of the bone.\n" +
                    "Vector3")]
                public string _Translate
                {
                    get
                    {
                        return v(Translate);
                    }
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Translate = null;
                        else
                        {
                            Vector3? translate = ParseV3(value);
                            if (translate.HasValue)
                                Translate = translate;
                        }
                    }
                }
                [Category("Bone")]
                [DisplayName("RotateQ")]
                [Description("Quaterion Rotation of the bone.\n" +
                    "Quaterion")]
                public string _RotateQ
                {
                    get
                    {
                        return q(RotateQ);
                    }
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                        {
                            RotateQ = null;
                            RotateZYX = null;
                        }
                        else
                        {
                            Quaternion? Rotateq = ParseQ(value);
                            if (Rotateq.HasValue)
                            {
                                Rotateq = Quaternion.Normalize(Rotateq.Value);
                                RotateQ = Rotateq.Value;
                                RotateZYX = RotZYXFromQuat(Rotateq.Value);
                            }
                        }
                    }
                }
                [Category("Bone")]
                [DisplayName("RotateXYZ")]
                [Description("XYZ Euler Rotation of the bone.\n" +
                    "Vector3")]
                public string _RotateXYZ
                {
                    get
                    {
                        if (RotateZYX == null)
                            return "unset";
                        else
                            return $"{f(RadToDeg(RotateZYX.Value.Z))} {f(RadToDeg(RotateZYX.Value.Y))} {f(RadToDeg(RotateZYX.Value.X))}";
                    }
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                        {
                            RotateZYX = null;
                            RotateQ = null;
                        }
                        else
                        {
                            Vector3? RotateXYZ = ParseV3(value);
                            if (RotateXYZ.HasValue)
                            {
                                RotateZYX = DegToRad(new Vector3(RotateXYZ.Value.Z, RotateXYZ.Value.Y, RotateXYZ.Value.X));
                                RotateQ = QuatFromRotZYX(RotateZYX.Value);
                            }
                        }
                    }
                }
                [Category("Bone")]
                [DisplayName("Scale")]
                [Description("XYZ Scale of the bone\n" +
                    "Vector3")]
                public string _Scale
                {
                    get
                    {
                        return v(Scale);
                    }
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Scale = null;
                        else
                        {
                            Vector3? scale = ParseV3(value);
                            if (scale.HasValue)
                                Scale = scale;
                        }
                    }
                }
                [Category("Bone")]
                [DisplayName("Pivot")]
                [Description("XYZ position of the bone's pivot\n" +
                    "Vector3")]
                public string _Pivot
                {
                    get
                    {
                        return v(Pivot);
                    }
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Pivot = null;
                        else
                        {
                            Vector3? pivot = ParseV3(value);
                            if (pivot.HasValue)
                                Pivot = pivot;
                        }
                    }
                }
                [Category("Bone")]
                [DisplayName("ZSort")]
                [Description("Z sorting render priority of the bone\n" +
                "(Setting this to 1 will make Parts drawn by this bone render before everything else)\n" +
                    "Int")]
                public string _ZSort
                {
                    get
                    {
                        if (ZSort == null)
                            return "unset";
                        else
                            return $"{ZSort.Value}";
                    }
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            ZSort = null;
                        else
                        {
                            if (int.TryParse(value, out int z))
                                ZSort = z;
                        }
                    }
                }
                [Category("Bone")]
                [Description("Amount of Bones parented to this one.")]
                public int ChildrenCount { get { return Children.Count; } }
                [Category("Bone")]
                [Description("Amount of Parts drawn by this Bone.")]
                public int DrawPartCount { get { return DrawParts.Count; } }
                [Category("Bone")]
                [Description("Amount of Bones used by Parts drawn by this Bone.")]
                public int BlendBonesCount { get { return BlendBones.Count; } }
                [Category("Bone")]
                [Description("Whether Parts drawn by this Bone use other Bones.")]
                public bool UsesBlendOffsets
                {
                    get
                    {
                        if (BlendBones.Count == BlendOffsets.Count && BlendBones.Count != 0)
                            return true;
                        else
                            return false;
                    }
                }
                [Browsable(false)]
                public GmoTreeBone? Parent { get; set; }
                [Browsable(false)]
                public Vector3? Translate { get; set; }
                [Browsable(false)]
                public Vector3? Scale { get; set; }
                [Browsable(false)]
                public Vector3? Pivot { get; set; }
                [Browsable(false)]
                public Quaternion? RotateQ { get; set; }
                [Browsable(false)]
                public Vector3? RotateZYX { get; set; }
                [Browsable(false)]
                public int? ZSort { get; set; }
                [Browsable(false)]
                public List<GmoTreeBone> Children;
                [Browsable(false)]
                public List<GmoTreePart> DrawParts;
                [Browsable(false)]
                public List<GmoTreeBone> BlendBones;
                [Browsable(false)]
                public List<Matrix4x4> BlendOffsets;
                [Browsable(false)]
                public List<GmoTreeBone> GetAllChildren()
                {
                    List<GmoTreeBone> children = new List<GmoTreeBone> ();
                    for (int i = 0; i < Children.Count; i++)
                    {
                        children.Add(Children[i]);
                        children.AddRange(Children[i].GetAllChildren());
                    }
                    return children;
                }
                [Browsable(false)]
                public string GetPath()
                {
                    string Path = Name;

                    if (Parent != null)
                        Path = $"{Parent.GetPath()}\\{Path}";
                    return Path;
                }
                public TreeNode TreeNode()
                {
                    TreeNode NewNode = new TreeNode(Name);

                    for (int i = 0; i < Children.Count; i++)
                        NewNode.Nodes.Add(Children[i].TreeNode());

                    return NewNode;
                }
                public GmoTreeBone(string name, GmoModelTree tree)
                {
                    Tree = tree;
                    Name = name;
                    Children = new();
                    BlendOffsets = new();
                    BlendBones = new();
                    DrawParts = new();
                    BlindData = new();
                }

                public GmoChunk ToGmo(GmoChunk model, bool SkipDrawing = false)
                {
                    GmoBinaryChunk Bone = new(model, GmoChunkType.Bone, Name);

                    for (int i = 0; i < BlindData.Count; i++)
                    {
                        BlindData[i].Parent = Bone;
                        Bone.Children.Add(BlindData[i]);
                    }
                    
                    if (Parent != null)
                    {
                        GmoRef ParentRef = new GmoRef
                        {
                            Level = 1,
                            Type = GmoChunkType.Bone,
                            Index = (ushort)Tree.Bones.IndexOf(Parent),
                            Name = Parent.Name
                        };
                        GmoParentBone pb = new(Bone, ParentRef);
                        Bone.Children.Add(pb);
                    }
                    if (BlendBonesCount > 0)
                    {
                        List<GmoRef> blendBones = new();
                        for (int j = 0; j < BlendBonesCount; j++)
                        {
                            GmoRef BoneRef = new();
                            BoneRef.Level = 1;
                            BoneRef.Type = GmoChunkType.Bone;
                            BoneRef.Index = (ushort)Tree.Bones.IndexOf(BlendBones[j]);
                            blendBones.Add(BoneRef);
                        }
                        GmoBlendBones bb = new(Bone, blendBones);
                        Bone.Children.Add(bb);
                    }
                    if (UsesBlendOffsets)
                    {
                        GmoBlendOffsets bo = new(Bone, BlendOffsets);
                        Bone.Children.Add(bo);
                    }
                    if (Translate != null)
                    {
                        GmoTranslate t = new(Bone, Translate.Value);
                        Bone.Children.Add(t);
                    }
                    if (RotateZYX != null)
                    {
                        GmoRotateZYX r = new(Bone, RotateZYX.Value);
                        Bone.Children.Add(r);
                    }
                    if (Scale != null)
                    {
                        GmoScale s = new(Bone, Scale.Value);
                        Bone.Children.Add(s);
                    }
                    if (Pivot != null)
                    {
                        GmoPivot p = new(Bone, Pivot.Value);
                        Bone.Children.Add(p);
                    }
                    if (ZSort != null)
                    {
                        GmoBoneState b = new(Bone, GmoBoneStateMode.Z_SORT, ZSort.Value);
                        Bone.Children.Add(b);
                    }
                    if (!SkipDrawing)
                    {
                        for (int j = 0; j < DrawPartCount; j++)
                        {
                            GmoRef PartRef = new();
                            PartRef.Index = (ushort)Tree.Parts.IndexOf(DrawParts[j]);
                            PartRef.Level = 1;
                            PartRef.Type = GmoChunkType.Part;
                            GmoDrawPart DP = new(Bone, PartRef);
                            Bone.Children.Add(DP);
                        }
                    }
                    return Bone;
                }
            }
            public class GmoTreePart : GmoRenameableNode
            {
                [Category("Part")]
                [Description("Amount of Meshes in this Part.")]
                public int MeshCount { get { return Meshes.Count; } }
                [Category("Part")]
                [Description("Amount of Arrays in this Part.")]
                public int ArraysCount { get { return Arrays.Count; } }

                [Browsable(false)]
                public List<GmoTreeMesh> Meshes;
                [Browsable(false)]
                public List<GmoTreeArrays> Arrays;
                public GmoTreePart(string name, GmoModelTree tree)
                {
                    Tree = tree;
                    Name = name;
                    Meshes = new();
                    Arrays = new();
                }
            }
            public class GmoTreeMesh : GmoRenameableNode
            {
                [Category("Mesh")]
                [DisplayName("Material")]
                [Description("Material that this mesh uses.\n" +
                    "String (Can be set by right clicking the mesh or by typing in a name)")]
                public string _Material
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Material = null;
                        else
                        {
                            GmoTreeMaterial? n = Tree.Materials.Find(x => x.Name == value);
                            if (n != null)
                                Material = n;
                        }
                    }
                    get
                    {
                        if (Material == null)
                            return "unset";
                        else
                            return Material.Name;
                    }
                }
                [Category("Mesh")]
                [Description("Amount of DrawArrays in this Mesh")]
                public int DrawArraysCount
                {
                    get
                    {
                        return DrawArrays.Count;
                    }
                }
                [Category("Mesh")]
                [DisplayName("BlendSubsets")]
                [Description("Indexes of bones used by this mesh\n" +
                    "(taken from BlendBones of the Bone that draws it)" +
                    "List of ints")]
                public string _BlendSubsets
                {
                    get
                    {
                        string output = "";
                        for (int i = 0; i < BlendSubsets.Count; i++)
                            output += $"{BlendSubsets[i]} ";
                        output = output.Trim();
                        return output;
                    }
                }
                [Browsable(false)]
                public List<GmoTreeDrawArrays> DrawArrays;
                [Browsable(false)]
                public GmoTreeMaterial? Material;
                [Browsable(false)]
                public List<int> BlendSubsets;
                public GmoTreeMesh(string name, GmoModelTree tree)
                {
                    Tree = tree;
                    Name = name;
                    DrawArrays = new();
                    BlendSubsets = new();
                }
            }
            public class GmoTreeDrawArrays
            {
                [Category("DrawArrays")]
                [DisplayName("Arrays")]
                [Description("Arrays drawn by this DrawArrays.")]
                public string _Arrays
                {
                    get
                    {
                        if (Arrays == null)
                            return "unset";
                        else
                            return Arrays.Name;
                    }
                }
                [Category("DrawArrays")]
                [Description("Mode of storing Primitives.")]
                public string PrimMode
                {
                    get
                    {
                        return $"{DrawArrays.PrimMode & ~GmoPrimMode.SEQUENTIAL}";
                    }
                }
                [Category("DrawArrays")]
                [Description("Whether Faces are stored in compressed sequential order.")]
                public bool Sequential
                {
                    get
                    {
                        if ((DrawArrays.PrimMode & GmoPrimMode.SEQUENTIAL) == GmoPrimMode.SEQUENTIAL)
                            return true;
                        else
                            return false;
                    }
                }
                [Category("DrawArrays")]
                [Description("Amount of Vertices per Primitive.")]
                public int VertexCount
                {
                    get
                    {
                        return DrawArrays.VertexCount;
                    }
                }
                [Category("DrawArrays")]
                [Description("Amount of Primitives.")]
                public int PrimitiveCount
                {
                    get
                    {
                        return DrawArrays.PrimitiveCount;
                    }
                }
                [Browsable(false)]
                public GmoDrawArrays DrawArrays;
                [Browsable(false)]
                public GmoTreeArrays? Arrays;
                public GmoTreeDrawArrays(GmoDrawArrays drawArrays)
                {
                    DrawArrays = drawArrays;
                }
            }
            public class GmoTreeArrays : GmoRenameableNode
            {
                [Category("Arrays")]
                [Description("Amount of Vertices.")]
                public int VertexCount
                {
                    get
                    {
                        return arrays.VertexCount;
                    }
                }
                [Category("Arrays")]
                [Description("Amount of Morphs.")]
                public int MorphCount
                {
                    get
                    {
                        return arrays.MorphCount;
                    }
                }
                [Category("Arrays")]
                [Description("Whether Arrays contain Vertex Coords data.")]
                public bool HasVertices
                {
                    get
                    {
                        if ((arrays.Format & GmoArrayFormat.VERTEX_FLOAT) == GmoArrayFormat.VERTEX_NONE)
                            return false;
                        else
                            return true;
                    }
                }
                [Category("Arrays")]
                [Description("Whether Arrays contain Vertex Normal data.")]
                public bool HasNormals
                {
                    get
                    {
                        if ((arrays.Format & GmoArrayFormat.NORMAL_FLOAT) == GmoArrayFormat.NORMAL_NONE)
                            return false;
                        else
                            return true;
                    }
                }
                [Category("Arrays")]
                [Description("Whether Arrays contain UV Coords data.")]
                public bool HasUVs
                {
                    get
                    {
                        if ((arrays.Format & GmoArrayFormat.TEXTURE_FLOAT) == GmoArrayFormat.TEXTURE_NONE)
                            return false;
                        else
                            return true;
                    }
                }
                [Category("Arrays")]
                [Description("Whether Arrays contain Vertex Color data.")]
                public bool HasColors
                {
                    get
                    {
                        if ((arrays.Format & GmoArrayFormat.COLOR_PF8888) == GmoArrayFormat.COLOR_NONE)
                            return false;
                        else
                            return true;
                    }
                }
                [Category("Arrays")]
                [Description("Whether Arrays contain Vertex Weight data.")]
                public bool HasWeights
                {
                    get
                    {
                        if ((arrays.Format & GmoArrayFormat.WEIGHT_FLOAT) == GmoArrayFormat.WEIGHT_NONE)
                            return false;
                        else
                            return true;
                    }
                }
                [Category("Arrays")]
                [Description("Whether Arrays contain Vertex Weight data.")]
                public string WeightCount
                {
                    get
                    {
                        if ((arrays.Format & GmoArrayFormat.WEIGHT_FLOAT) != GmoArrayFormat.WEIGHT_NONE)
                        {
                            if ((arrays.Format & GmoArrayFormat.WEIGHT_8) == 0)
                                return "1";
                            else
                                return $"{arrays.Format & GmoArrayFormat.WEIGHT_8}".Replace("WEIGHT_", "");
                        }  
                        else
                            return "0";
                    }
                }

                [Browsable(false)]
                public GmoArrays arrays;
                public GmoTreeArrays(GmoArrays Arrays, string name, GmoModelTree tree)
                {
                    Tree = tree;
                    Name = name;
                    arrays = Arrays;
                }
            }
            public class GmoTreeMaterial : GmoRenameableBDNode
            {
                [Category("Material")]
                [DisplayName("Ambient")]
                [Description("Ambient value of this Material.\n" +
                    "Vector4: R G B A")]
                public string _Ambient
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Ambient = null;
                        else
                        {
                            Vector4? v4 = ParseV4(value);
                            if (v4.HasValue)
                                Ambient = new GmoAmbient(null, v4.Value.X, v4.Value.Y, v4.Value.Z, v4.Value.W);
                        }
                    }
                    get
                    {
                        if (Ambient == null)
                            return "unset";
                        else
                            return $"{f(Ambient.R)} {f(Ambient.G)} {f(Ambient.B)} {f(Ambient.A)}";
                    }
                }
                [Category("Material")]
                [DisplayName("Diffuse")]
                [Description("Diffuse value of this Material.\n" +
                    "Vector4: R G B A")]
                public string _Diffuse
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Diffuse = null;
                        else
                        {
                            Vector4? v4 = ParseV4(value);
                            if (v4.HasValue)
                                Diffuse = new GmoDiffuse(null, v4.Value.X, v4.Value.Y, v4.Value.Z, v4.Value.W);
                        }
                    }
                    get
                    {
                        if (Diffuse == null)
                            return "unset";
                        else
                            return $"{f(Diffuse.R)} {f(Diffuse.G)} {f(Diffuse.B)} {f(Diffuse.A)}";
                    }
                }
                [Category("Material")]
                [DisplayName("Emission")]
                [Description("Emission value of this Material.\n" +
                    "Vector4: R G B A")]
                public string _Emission
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Emission = null;
                        else
                        {
                            Vector4? v4 = ParseV4(value);
                            if (v4.HasValue)
                                Emission = new GmoEmission(null, v4.Value.X, v4.Value.Y, v4.Value.Z, v4.Value.W);
                        }
                    }
                    get
                    {
                        if (Emission == null)
                            return "unset";
                        else
                            return $"{f(Emission.R)} {f(Emission.G)} {f(Emission.B)} {f(Emission.A)}";
                    }
                }
                
                [Category("Material")]
                [DisplayName("Specular")]
                [Description("Specular value of this Material\n" +
                    "Syntax: (Vector3)RGB (Float)Shininess\n" +
                    "Vector3: R G B,\n" +
                    "Float")]
                public string _Specular
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Specular = null;
                        else
                        {
                            Vector4? v4 = ParseV4(value);
                            if (v4.HasValue)
                                Specular = new GmoSpecular(null, v4.Value.X, v4.Value.Y, v4.Value.Z, 1, v4.Value.W);
                        }
                    }
                    get
                    {
                        if (Specular == null)
                            return "unset";
                        else
                            return $"{f(Specular.R)} {f(Specular.G)} {f(Specular.B)} {f(Specular.Shininess)}";
                    }
                }
                
                [Category("Material")]
                [DisplayName("Refraction")]
                [Description("Refraction value of this Material\n" +
                    "Float")]
                public string _Refraction
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Refraction = null;
                        else if (float.TryParse(value, out float r))
                            Refraction = new GmoRefraction(null, r);
                    }
                    get
                    {
                        if (Refraction == null)
                            return "unset";
                        else
                            return f(Refraction.refraction);
                    }
                }
                
                [Category("Material")]
                [DisplayName("Reflection")]
                [Description("Reflection value of this Material\n" +
                    "Float")]
                public string _Reflection
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Reflection = null;
                        else if (float.TryParse(value, out float r))
                            Reflection = new GmoReflection(null, r);
                    }
                    get
                    {
                        if (Reflection == null)
                            return "unset";
                        else
                            return f(Reflection.reflection);
                    }
                }
                
                [Category("Material")]
                [DisplayName("Bump")]
                [Description("Bump value of this Material\n" +
                    "Float")]
                public string _Bump
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Bump = null;
                        else if (float.TryParse(value, out float r))
                            Bump = new GmoBump(null, r);
                    }
                    get
                    {
                        if (Bump == null)
                            return "unset";
                        else
                            return f(Bump.Bump);
                    }
                }
                [Category("Material")]
                [Description("Amount of Layers this Material has.\n" +
                    "(You can add and remove them by right clicking)")]
                public int LayerCount
                {
                    get { return Layers.Count; }
                }
                [Category("Material")]
                [Description("Amount of RenderState Values this Material has.\n" +
                    "(You can edit them by right clicking)")]
                public int RenderStateCount
                {
                    get { return RenderStates.Count; }
                }
                [Browsable(false)]
                public GmoAmbient? Ambient;
                [Browsable(false)]
                public GmoDiffuse? Diffuse;
                [Browsable(false)]
                public GmoEmission? Emission;
                [Browsable(false)]
                public GmoSpecular? Specular;
                [Browsable(false)]
                public GmoRefraction? Refraction;
                [Browsable(false)]
                public GmoReflection? Reflection;
                [Browsable(false)]
                public GmoBump? Bump;

                [Browsable(false)]
                public List<GmoTreeLayer> Layers;
                [Browsable(false)]
                public List<GmoRenderState> RenderStates;
                public GmoTreeMaterial(string name, GmoModelTree tree)
                {
                    Tree = tree;
                    Name = name;
                    Layers = new();
                    RenderStates = new();
                    BlindData = new();
                }
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CS8629 // Nullable value type may be null.
                public GmoChunk ToGmo(GmoChunk model, bool SkipTextures = false)
                {
                    GmoBinaryChunk Material = new(model, GmoChunkType.Material, Name);
                    for (int i = 0; i < BlindData.Count; i++)
                    {
                        BlindData[i].Parent = Material;
                        Material.Children.Add(BlindData[i]);
                    }
                    for (int i = 0; i < RenderStates.Count; i++)
                    {
                        GmoRenderState RenderState = RenderStates[i];
                        RenderState.Parent = Material;
                        Material.Children.Add(RenderState);
                    }
                    if (Diffuse != null)
                    {
                        GmoDiffuse d = Diffuse;
                        d.Parent = Material;
                        Material.Children.Add(d);
                    }
                    if (Ambient != null)
                    {
                        GmoAmbient a = Ambient;
                        a.Parent = Material;
                        Material.Children.Add(a);
                    }
                    if (Emission != null)
                    {
                        GmoEmission e = Emission;
                        e.Parent = Material;
                        Material.Children.Add(e);
                    }
                    if (Specular != null)
                    {
                        GmoSpecular s = Specular;
                        s.Parent = Material;
                        Material.Children.Add(s);
                    }
                    if (Refraction != null)
                    {
                        GmoRefraction r = Refraction;
                        r.Parent = Material;
                        Material.Children.Add(r);
                    }
                    if (Reflection != null)
                    {
                        GmoReflection r = Reflection;
                        r.Parent = Material;
                        Material.Children.Add(r);
                    }
                    if (Bump != null)
                    {
                        GmoBump r = Bump;
                        r.Parent = Material;
                        Material.Children.Add(r);
                    }


                    for (int j = 0; j < LayerCount; j++)
                    {
                        GmoBinaryChunk Layer = new(Material, GmoChunkType.Layer, Layers[j].Name);
                        if (Layers[j].Texture != null && !SkipTextures)
                        {
                            GmoRef TexRef = new();
                            TexRef.Level = 2;
                            TexRef.Type = GmoChunkType.Texture;
                            TexRef.Index = (ushort)Tree.Textures.IndexOf(Layers[j].Texture);
                            GmoSetTexture st = new(Layer, TexRef);
                            Layer.Children.Add(st);
                        }
                        if (Layers[j].MapType != null)
                        {
                            Layer.Children.Add(new GmoMapType(Layer, Layers[j].MapType.Value));
                        }
                        if (Layers[j].MapFactor != null)
                        {
                            GmoMapFactor mf = new(Layer, Layers[j].MapFactor.Value);
                            Layer.Children.Add(mf);
                        }
                        if (Layers[j].BlendFunction != null)
                        {
                            GmoBlendFunc bf = Layers[j].BlendFunction;
                            bf.Parent = Layer;
                            Layer.Children.Add(bf);
                        }
                        if (Layers[j].TextureFunction != null)
                        {
                            GmoTexFunc tf = Layers[j].TextureFunction;
                            tf.Parent = Layer;
                            Layer.Children.Add(tf);
                        }
                        if (Layers[j].TextureFilter != null)
                        {
                            GmoTexFilter tf = Layers[j].TextureFilter;
                            tf.Parent = Layer;
                            Layer.Children.Add(tf);
                        }
                        if (Layers[j].TextureWrap != null)
                        {
                            GmoTexWrap tw = Layers[j].TextureWrap;
                            tw.Parent = Layer;
                            Layer.Children.Add(tw);
                        }
                        if (Layers[j].TextureCrop != null)
                        {
                            GmoTexCrop tc = Layers[j].TextureCrop;
                            tc.Parent = Layer;
                            Layer.Children.Add(tc);
                        }
                        if (Layers[j].TextureGen != null)
                        {
                            GmoTexGen? tg = Layers[j].TextureGen;
                            tg.Parent = Layer;
                            Layer.Children.Add(tg);
                        }
                        if (Layers[j].TexMatrix != null)
                        {
                            GmoTexMatrix tm = new(Layer, Layers[j].TexMatrix.Value);
                            Layer.Children.Add(tm);
                        }
                        Material.Children.Add(Layer);
                    }
                    return Material;
                }
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning restore CS8604 // Possible null reference argument.
#pragma warning restore CS8629 // Nullable value type may be null.
            }
            public class GmoTreeLayer : GmoRenameableNode
            {
                [Category("Layer")]
                [DisplayName("Texture")]
                [Description("Texture this Layer uses.\n" +
                    "(You can set it by right clicking or by typing in a name)")]
                public string _Texture
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Texture = null;
                        else
                        {
                            GmoTreeTexture? n = Tree.Textures.Find(x => x.Name == value);
                            if (n != null)
                                Texture = n;
                        }
                    }
                    get
                    {
                        if (Texture == null)
                            return "unset";
                        else
                            return Texture.Name;
                    }
                }

                [Category("Layer")]
                [DisplayName("MapType")]
                [Description("The type of map this Layer is.\n" +
                    "Possible values: diffuse, ambient, specular, emission, refraction, reflection, bump")]
                public string _MapType
                {
                    set
                    {
                        string input = value.ToLower();
                        if (input.Contains("unset"))
                            MapType = null;
                        else if (input.Contains("di"))
                            MapType = GmoChunkType.Diffuse;
                        else if (input.Contains("sp"))
                            MapType = GmoChunkType.Specular;
                        else if (input.Contains("em"))
                            MapType = GmoChunkType.Emission;
                        else if (input.Contains("am"))
                            MapType = GmoChunkType.Ambient;
                        else if (input.Contains("refr"))
                            MapType = GmoChunkType.Refraction;
                        else if (input.Contains("refl"))
                            MapType = GmoChunkType.Reflection;
                        else if (input.Contains("bu"))
                            MapType = GmoChunkType.Bump;
                    }
                    get
                    {
                        if (MapType == null)
                            return "unset";
                        else
                            return $"{MapType}";
                    }
                }

                [Category("Layer")]
                [DisplayName("MapFactor")]
                [Description("Texture mapping factor.\n" +
                    "Float (value from 0.0 to 1.0)")]
                public string _MapFactor
                {
                    set
                    {
                        string input = value.ToLower();
                        if (input.Contains("unset"))
                            MapFactor = null;
                        else if (float.TryParse(input, out float r))
                            MapFactor = r;
                    }
                    get
                    {
                        if (MapFactor == null)
                            return "unset";
                        else
                            return $"{MapFactor}";
                    }
                }

                [Category("Layer")]
                [DisplayName("BlendFunction")]
                [Description("Alpha blending mode.\n" +
                    "Syntax: (Type)Mode (Factor)Source (Factor)Destination\n" +
                    "Type possible values: ADD, SUB, REV, MIN, MAX, DIFF\n" +
                    "Factor possible values: ZERO, ONE, SRC_COLOR, DST_COLOR, SRC_ALPHA," +
                    " DST_ALPHA, INV_SRC_COLOR, INV_DST_COLOR, INV_SRC_ALPHA, INV_DST_ALPHA")]
                public string _BlendFunction
                {
                    set
                    {
                        string Input = value.ToUpper();
                        if (Input.Contains("UNSET"))
                        {
                            BlendFunction = null;
                            return;
                        }
                        while (Input.Contains("  "))
                            Input = Input.Replace("  ", " ");

                        string[] enums = Input.Split(' ');

                        if (enums.Length < 3)
                            return;
                        if (!Enum.TryParse(enums[0], out GmoBlendFuncType Function) ||
                           !Enum.TryParse(enums[1], out GmoBlendValueType Source) ||
                           !Enum.TryParse(enums[2], out GmoBlendValueType Destination))
                            return;
                        BlendFunction = new GmoBlendFunc(null, Function, Source, Destination);
                    }
                    get
                    {
                        if (BlendFunction == null)
                            return "unset";
                        else
                            return $"{BlendFunction.Function} {BlendFunction.Source} {BlendFunction.Destination}";
                    }
                }

                [Category("Layer")]
                [DisplayName("TextureFunction")]
                [Description("Texture function of the layer.\n" +
                    "Syntax: (FuncFormat)Format (Type)Mode\n" +
                    "FuncFormat possible values: RGB, RGBA\n" +
                    "Type possible values: modulate, decal")]
                public string _TextureFunction
                {
                    set
                    {
                        string input = value.ToLower();
                        if (input.Contains("unset"))
                            TextureFunction = null;
                        if (input.Contains("rgb"))
                        {
                            GmoTexFuncFormat format = GmoTexFuncFormat.RGB;
                            GmoTexFuncType mode;
                            if (input.Contains("rgba"))
                                format = GmoTexFuncFormat.RGBA;
                            if (input.Contains("modulate"))
                            {
                                mode = GmoTexFuncType.MODULATE;
                            }
                            else if (input.Contains("decal"))
                            {
                                mode = GmoTexFuncType.DECAL;
                            }
                            else return;
                            TextureFunction = new(null, format, mode);
                        }   
                    }
                    get
                    {
                        if (TextureFunction == null)
                            return "unset";
                        else
                            return $"{TextureFunction.Function} {TextureFunction.Mode}";
                    }
                }
                [Category("Layer")]
                [DisplayName("TextureFilter")]
                [Description("Texture filter mode of the layer.\n" +
                    "Syntax: (Mode)Mag (Mode)Min\n" +
                    "Mode possible values: NEAREST, LINEAR, " +
                    "NEAREST_MIPMAP_NEAREST, LINEAR_MIPMAP_NEAREST, " +
                    "NEAREST_MIPMAP_LINEAR, LINEAR_MIPMAP_LINEAR")]
                public string _TextureFilter
                {
                    set
                    {
                        string input = value.ToUpper();
                        while (input.Contains("  "))
                            input = input.Replace("  ", " ");
                        if (input.Contains("UNSET"))
                        {
                            TextureFilter = null;
                            return;
                        }

                        string[] enums = input.Split(' ');
                        if (enums.Length < 2)
                            return;

                        if (!Enum.TryParse(enums[0], out GmoTexFilterType Mag) ||
                           !Enum.TryParse(enums[1], out GmoTexFilterType Min))
                            return;
                        TextureFilter = new(null, Mag, Min);
                    }
                    get
                    {
                        if (TextureFilter == null)
                            return "unset";
                        else
                            return $"{TextureFilter.Mag} {TextureFilter.Min}";
                    }
                }
                [Category("Layer")]
                [DisplayName("TextureWrap")]
                [Description("Texture wrap mode of the layer.\n" +
                    "Syntax: (Mode)U (Mode)V\n" +
                    "Mode possible values: REAPEAT, CLAMP")]
                public string _TextureWrap
                {
                    set
                    {
                        string input = value.ToLower();
                        if (input.Contains("unset"))
                            TextureWrap = null;
                        while (input.Contains("  "))
                                input = input.Replace("  ", " ");

                        string[] enums = input.Split(' ');

                        if (enums.Length < 2)
                            return;
                        GmoWrap U;
                        GmoWrap V;
                        if (enums[0].Contains("re"))
                            U = GmoWrap.REAPEAT;
                        else if (enums[0].Contains("cl"))
                            U = GmoWrap.REAPEAT;
                        else return;
                        if (enums[1].Contains("re"))
                            V = GmoWrap.REAPEAT;
                        else if (enums[1].Contains("cl"))
                            V = GmoWrap.REAPEAT;
                        else return;

                        TextureWrap = new(null, U, V);
                    }
                    get
                    {
                        if (TextureWrap == null)
                            return "unset";
                        else
                            return $"{TextureWrap.U} {TextureWrap.V}";
                    }
                }
                [Category("Layer")]
                [DisplayName("TextureCrop")]
                [Description("Texture cropping rectangle of the layer.\n" +
                    "Syntax: (Vector2)Offset (Vector2)Scale")]
                public string _TextureCrop
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                        {
                            TextureCrop = null;
                        }
                        else
                        {
                            Vector4? v4 = ParseV4(value);
                            if (v4.HasValue)
                            {
                                TextureCrop = new(null, v4.Value);
                            }
                        }
                    }
                    get
                    {
                        if (TextureCrop == null)
                            return "unset";
                        else
                            return v(TextureCrop.Crop);
                    }
                }
                [Category("Layer")]
                [DisplayName("TextureGenSystem")]
                [Description("Texture coordinate generation mode of the layer.\n" +
                    "Possible values: TEXCOORD, NORMAL, VERTEX \n" +
                    "Possible additional values: MODEL, WORLD, MODEL_ROT, WORLD_ROT\n" +
                    "Example value: VERTEX|MODEL_ROT")]
                public string _TextureGen
                {
                    set
                    {
                        string input = value.ToLower();
                        if (input.Contains("unset"))
                        {
                            TextureGen = null;
                            return;
                        }
                        GmoTexGenSystem System;
                        if (input.Contains("ver"))
                        {
                            System = GmoTexGenSystem.VERTEX;
                        }
                        else if (input.Contains("nor"))
                        {
                            System = GmoTexGenSystem.NORMAL;
                        }
                        else if (input.Contains("tex"))
                        {
                            System = GmoTexGenSystem.TEXCOORD;
                        }
                        else return;

                        if (input.Contains("wor"))
                        {
                            if (input.Contains("rot"))
                                System |= GmoTexGenSystem.WORLD_ROT;
                            else
                                System |= GmoTexGenSystem.WORLD;
                        }
                        else if (input.Contains("mod"))
                        {
                            if (input.Contains("rot"))
                                System |= GmoTexGenSystem.MODEL_ROT;
                            else
                                System |= GmoTexGenSystem.MODEL;
                        }
                        TextureGen = new(null, System);
                    }
                    get
                    {
                        if (TextureGen == null)
                            return "unset";
                        else
                        {
                            string output = "";
                            switch (TextureGen.System & GmoTexGenSystem.SYSTEMMASK)
                            {
                                case GmoTexGenSystem.TEXCOORD:
                                    output += "TEXCOORD"; break;
                                case GmoTexGenSystem.NORMAL:
                                    output += "NORMAL"; break;
                                case GmoTexGenSystem.VERTEX:
                                    output += "VERTEX"; break;
                            }
                            switch (TextureGen.System & GmoTexGenSystem.VECTORMASK)
                            {
                                case GmoTexGenSystem.LOCAL:
                                    break;
                                case GmoTexGenSystem.MODEL:
                                    output += "|MODEL"; break;
                                case GmoTexGenSystem.WORLD:
                                    output += "|WORLD"; break;
                                case GmoTexGenSystem.MODEL_ROT:
                                    output += "|MODEL_ROT"; break;
                                case GmoTexGenSystem.WORLD_ROT:
                                    output +="|WORLD_ROT"; break;
                            }
                            return output;
                        }

                    }
                }
                [Category("Layer")]
                [DisplayName("TextureMatrix")]
                [Description("Texture coordinate generation matrix.(16 floats)\n" +
                    "Matrix4x4")]
                public string _TexMatrix
                {
                    set
                    {
                        string input = value.ToLower();
                        while (input.Contains("  "))
                            input = input.Replace("  ", " ");
                        if (input.Contains("unset"))
                            TexMatrix = null;

                        string[] numbers = input.Split(' ');

                        if (numbers.Length < 16)
                            return;

                        if (!float.TryParse(numbers[0], out float M11) ||
                            float.TryParse(numbers[1], out float M12) ||
                            float.TryParse(numbers[2], out float M13) ||
                            float.TryParse(numbers[3], out float M14) ||
                            float.TryParse(numbers[4], out float M21) ||
                            float.TryParse(numbers[5], out float M22) ||
                            float.TryParse(numbers[6], out float M23) ||
                            float.TryParse(numbers[7], out float M24) ||
                            float.TryParse(numbers[8], out float M31) ||
                            float.TryParse(numbers[9], out float M32) ||
                            float.TryParse(numbers[10], out float M33) ||
                            float.TryParse(numbers[11], out float M34) ||
                            float.TryParse(numbers[12], out float M41) ||
                            float.TryParse(numbers[13], out float M42) ||
                            float.TryParse(numbers[14], out float M43) ||
                            float.TryParse(numbers[15], out float M44)
                            ) return;

                        TexMatrix = new Matrix4x4(
                            M11, M12, M13, M14,
                            M21, M22, M23, M24,
                            M31, M32, M33, M34,
                            M41, M42, M43, M44);
                    }
                    get
                    {
                        if (TexMatrix == null)
                            return "unset";
                        else
                            return $"{f(TexMatrix.Value.M11)} {f(TexMatrix.Value.M12)} {f(TexMatrix.Value.M13)} {f(TexMatrix.Value.M14)}" +
                                $"{f(TexMatrix.Value.M21)} {f(TexMatrix.Value.M22)} {f(TexMatrix.Value.M23)} {f(TexMatrix.Value.M24)}" +
                                $"{f(TexMatrix.Value.M31)} {f(TexMatrix.Value.M32)} {f(TexMatrix.Value.M33)} {f(TexMatrix.Value.M34)}" +
                                $"{f(TexMatrix.Value.M41)} {f(TexMatrix.Value.M42)} {f(TexMatrix.Value.M43)} {f(TexMatrix.Value.M44)}";
                    }
                }
                public GmoTreeTexture? Texture;
                public GmoChunkType? MapType;
                public float? MapFactor;
                public GmoBlendFunc? BlendFunction;
                public GmoTexFunc? TextureFunction;
                public GmoTexFilter? TextureFilter;
                public GmoTexWrap? TextureWrap;
                public GmoTexCrop? TextureCrop;
                public GmoTexGen? TextureGen;
                public Matrix4x4? TexMatrix;
                public GmoTreeLayer(string name, GmoModelTree tree)
                {
                    Tree = tree;
                    Name = name;
                }
            }
            public class GmoTreeTexture : GmoRenameableNode
            {
                [Category("Texture")]
                [Description("Path of the embedded texture file\n" +
                    "String\n" +
                    "(Instead of removing with \"unset\" simply remove all characters)")]
                public string? FileName { get; set; }
                [Category("Texture")]
                [DisplayName("Format")]
                [Description("File Format of the embedded texture.\n" +
                    "(If present and supported)")]
                public string _Format
                {
                    get
                    {
                        if (Format == null)
                            return "NoImageData";
                        else
                            return Format;
                    }
                }
                [Category("Texture")]
                [DisplayName("Width")]
                [Description("Width of the embedded texture.\n" +
                    "(If present and supported)")]
                public string _Width
                {
                    get
                    {
                        if (Texture == null)
                            return "NoImageData";
                        else
                            return $"{Texture.Width}";
                    }
                }
                [Category("Texture")]
                [DisplayName("Height")]
                [Description("Height of the embedded texture.\n" +
                    "(If present and supported)")]
                public string _Height
                {
                    get
                    {
                        if (Texture == null)
                            return "NoImageData";
                        else
                            return $"{Texture.Height}";
                    }
                }
                public GmoFileImage? FileImage;
                [Browsable(false)]
                public Bitmap? Texture;
                [Browsable(false)]
                public string? Format;
                public void CheckFormat()
                {
                    if (FileImage != null)
                    {
                        if (FileImage.Data[0] == 'T' && FileImage.Data[1] == 'I' && FileImage.Data[2] == 'M' && FileImage.Data[3] == '2')
                        {
                            try
                            {
                                Texture = GetTim2Bitmap(FileImage.Data);
                                Format = "TIM2";
                            }
                            catch (Exception ex)
                            {
                               Debug.WriteLine("Failed to import TM2 texture: " + ex.Message);
                               Format = "TIM2 Unsupported";
                            }
                        }
                        else if (FileImage.Data[0] == 'M' && FileImage.Data[1] == 'I' && FileImage.Data[2] == 'G')
                        {
                            try
                            {
                                Texture = GetGimBitmap(FileImage.Data);
                                Format = "GIM";
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine("Failed to import GIM texture: " + ex.Message);
                                Format = "GIM Unsupported";
                            }
                        }
                        else
                        {
                            Format = "Unknown";
                        }
                    }
                }
                public Color[]? GetPixels()
                {
                    if (Texture == null)
                        return null;
                    int width = Texture.Width;
                    int height = Texture.Height;
                    Color[] pixels = new Color[width * height];

                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            Color pixelColor = Texture.GetPixel(x, y);
                            pixels[y * width + x] = pixelColor;
                        }
                    }

                    return pixels;
                }
                public GmoTreeTexture(string name = "Texture")
                {
                    Name = name;
                }
            }
            public class GmoTreeAnimation : GmoRenameableNode
            {
                [Category("Animation")]
                [DisplayName("Bone")]
                [Description("Bone that this animation animates.\n" +
                    "String (Can be set by right clicking the animation or by typing in a name)")]
                public string _Bone
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Bone = null;
                        else
                        {
                            GmoTreeBone? n = Tree.Bones.Find(x => x.Name == value);
                            if (n != null)
                                Bone = n;
                        }
                    }
                    get
                    {
                        if (Bone == null)
                            return "unset";
                        else
                            return Bone.Name;
                    }
                }
                [Category("Animation")]
                [DisplayName("Material")]
                [Description("Material that this animation animates.\n" +
                    "String (Can be set by right clicking the animation or by typing in a name)")]
                public string _Material
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            Material = null;
                        else
                        {
                            GmoTreeMaterial? n = Tree.Materials.Find(x => x.Name == value);
                            if (n != null)
                                Material = n;
                        }
                    }
                    get
                    {
                        if (Material == null)
                            return "unset";
                        else
                            return Material.Name;
                    }
                }
                [Category("Animation")]
                [DisplayName("AnimationType")]
                [Description("The chunk type of this animation.\n")]
                public string _AnimationType
                {
                    get
                    {
                        return AnimationType.ToString();
                    }
                }
                [Category("Animation")]
                [DisplayName("Float16")]
                [Description("Whether this animation is stored using 16 bit floats.\n")]
                public bool Float16
                {
                    set
                    {
                        if (value)
                            FCurveType |= GmoFCurveType.FLOAT16;
                        else
                            FCurveType &= ~GmoFCurveType.FLOAT16;
                    }
                    get
                    {
                        return (FCurveType & GmoFCurveType.FLOAT16) == GmoFCurveType.FLOAT16;
                    }
                }
                [Category("Animation")]
                [DisplayName("FCurveType")]
                [Description("The type of FCurve this animation uses.\n")]
                public string _FCurveType
                {
                    get
                    {
                        string output = "";
                        switch ((FCurveType & ~GmoFCurveType.FLOAT16) & GmoFCurveType.INTERP_MASK)
                        {
                            case GmoFCurveType.CONSTANT:
                                output += "CONSTANT"; break;
                            case GmoFCurveType.LINEAR:
                                output += "LINEAR"; break;
                            case GmoFCurveType.HERMITE:
                                output += "HERMITE"; break;
                            case GmoFCurveType.CUBIC:
                                output += "CUBIC"; break;
                            case GmoFCurveType.SPHERICAL:
                                output += "SPHERICAL"; break;
                        }
                        switch ((FCurveType & ~GmoFCurveType.FLOAT16) & GmoFCurveType.EXTRAP_MASK)
                        {
                            case GmoFCurveType.HOLD:
                                break;
                            case GmoFCurveType.CYCLE:
                                output += " CYCLE"; break;
                            case GmoFCurveType.SHUTTLE:
                                output += " SHUTTLE"; break;
                            case GmoFCurveType.CUBIC:
                                output += " REPEAT"; break;
                            case GmoFCurveType.EXTEND:
                                output += " EXTEND"; break;
                        }
                        return output;
                    }
                }
                [Category("Animation")]
                [DisplayName("KeyFrameCount")]
                [Description("The amount of keyframes this animation has.\n")]
                public int KeyFrameCount
                {
                    get
                    {
                        return KeyFrames.Count;
                    }
                }
                [Browsable(false)]
                public GmoTreeBone? Bone;
                [Browsable(false)]
                public GmoTreeMaterial? Material;
                [Browsable(false)]
                public GmoChunkType AnimationType;
                [Browsable(false)]
                public GmoFCurveType FCurveType;
                [Browsable(false)]
                public List<GmoKeyFrame> KeyFrames;
                public GmoTreeAnimation(string name, GmoModelTree tree)
                {
                    Name = name;
                    Tree = tree;
                    KeyFrames = new();
                }
            }
            public class GmoTreeMotion : GmoRenameableNode
            {
                [Category("Motion")]
                [DisplayName("FrameRate")]
                [Description("FrameRate of the motion.\n" +
                    "Float")]
                public string _FrameRate
                {
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            FrameRate = null;
                        else if (float.TryParse(value, out float fr))
                            FrameRate = fr;
                    }
                    get
                    {
                        if (FrameRate == null)
                            return "unset";
                        else
                            return $"{FrameRate}";
                    }
                }

                [Category("Motion")]
                [DisplayName("FrameLoop")]
                [Description("Starting and ending frames of the motion.\n" +
                    "Syntax: (Float)Start (Float)End")]
                public string _FrameLoop
                {
                    get
                    {
                        return v(FrameLoop);
                    }
                    set
                    {
                        if (value.ToLower().Contains("unset"))
                            FrameLoop = null;
                        else
                        {
                            Vector2? v = ParseV2(value);
                            if (v.HasValue)
                                FrameLoop = v.Value;
                        }
                            
                    }
                }
                [Description("Amount of animations in this motion")]
                public int AnimationCount { get { return Animations.Count; } }
                [Browsable(false)]
                public List<GmoTreeAnimation> Animations;
                [Browsable(false)]
                public float? FrameRate;
                [Browsable(false)]
                public Vector2? FrameLoop;
                public GmoTreeMotion(string name, GmoModelTree tree)
                {
                    Name = name;
                    Tree = tree;
                    Animations = new();
                }
#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8604 // Possible null reference argument.
                public GmoChunk ToGmo(GmoChunk model)
                {
                    GmoChunk Motion = new GmoBinaryChunk(model, GmoChunkType.Motion, Name);
                    if (FrameRate.HasValue)
                        Motion.Children.Add(new GmoFrameRate(Motion, FrameRate.Value));

                    if (FrameLoop.HasValue)
                        Motion.Children.Add(new GmoFrameLoop(Motion, FrameLoop.Value.X, FrameLoop.Value.Y));

                    List<GmoFCurve> FCurves = new();

                    for (int j = 0; j < Animations.Count; j++)
                    {
                        GmoRef FCurveRef = new();
                        FCurveRef.Index = (ushort)FCurves.Count;
                        FCurveRef.Level = 0;
                        FCurveRef.Type = GmoChunkType.FCurve;
                        int Dimentions = Animations[j].KeyFrames.Count > 0 ? Animations[j].KeyFrames[0].Values.Length : 0;

                        if (Animations[j].Bone != null)
                        {
                            int ind = Tree.Bones.IndexOf(Animations[j].Bone);
                            GmoRef BlockRef = new();
                            BlockRef.Index = (ushort)ind;
                            BlockRef.Type = GmoChunkType.Bone;
                            BlockRef.Level = 1;
                            BlockRef.Name = Animations[j].Bone.Name;
                            Motion.Children.Add(new GmoAnimate(Motion, BlockRef, Animations[j].AnimationType, 0, FCurveRef));

                            FCurves.Add(new GmoFCurve(Motion, Animations[j].Name,
                                Animations[j].FCurveType,
                                Dimentions,
                                Animations[j].KeyFrames.Count,
                                Animations[j].KeyFrames));
                        }
                        else if (Animations[j].Material != null)
                        {
                            int ind = Tree.Materials.IndexOf(Animations[j].Material);
                            GmoRef BlockRef = new();
                            BlockRef.Index = (ushort)ind;
                            BlockRef.Type = GmoChunkType.Material;
                            BlockRef.Level = 1;
                            BlockRef.Name = Animations[j].Material.Name;
                            Motion.Children.Add(new GmoAnimate(Motion, BlockRef, Animations[j].AnimationType, 0, FCurveRef));

                            FCurves.Add(new GmoFCurve(Motion, Animations[j].Name,
                                Animations[j].FCurveType,
                                Dimentions,
                                Animations[j].KeyFrames.Count,
                                Animations[j].KeyFrames));
                        }

                    }

                    for (int j = 0; j < FCurves.Count; j++)
                        Motion.Children.Add(FCurves[j]);

                    return Motion;
                }
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning restore CS8604 // Possible null reference argument.
            }
            public GmoModelTree(string name = "Model")
            {
                Name = name;
                Bones = new List<GmoTreeBone>();
                Parts = new List<GmoTreePart>();
                Materials = new List<GmoTreeMaterial>();
                Textures = new List<GmoTreeTexture>();
                Motions = new List<GmoTreeMotion>();
                BlindData = new();
            }
            public GmoModelTree(GmoFile input, GmoArrayFormat OverwriteFormat = GmoArrayFormat.VERTEX_NONE)
            {
                GmoChunk Model = input.FileChunk.GatherChildrenOfType(GmoChunkType.Model)[0];
                Name = Model.Name;

                List<GmoChunk> BoneList = Model.GatherChildrenOfType(GmoChunkType.Bone);
                List<GmoChunk> PartList = Model.GatherChildrenOfType(GmoChunkType.Part);
                List<GmoChunk> TexList = Model.GatherChildrenOfType(GmoChunkType.Texture);
                List<GmoChunk> MatList = Model.GatherChildrenOfType(GmoChunkType.Material);
                List<GmoChunk> MotionList = Model.GatherChildrenOfType(GmoChunkType.Motion);
                BlindData = input.FileChunk.GatherChildrenOfType(GmoChunkType.BlindData, false).Cast<GmoBlindData>().ToList();
                GmoRef[] Parents = new GmoRef[BoneList.Count];
                List<GmoRef>[] BlendBones = new List<GmoRef>[BoneList.Count];
                List<int> IndexesWithParents = new();
                List<int> IndexesWithBlendBones = new();
                Bones = new();
                Parts = new();
                Materials = new();
                Textures = new();
                Motions = new();

                for (int i = 0; i < TexList.Count; i++)
                {
                    GmoTreeTexture Tex = new(TexList[i].Name);
                    for (int j = 0; j < TexList[i].Children.Count; j++)
                    {
                        switch (TexList[i].Children[j].TypeWithoutFlags)
                        {
                            case GmoChunkType.FileName:
                                {
                                    GmoFileName fn = (GmoFileName)TexList[i].Children[j];
                                    Tex.FileName = fn.FileName;
                                    break;
                                }
                            case GmoChunkType.FileImage:
                                {
                                    GmoFileImage fi = (GmoFileImage)TexList[i].Children[j];
                                    Tex.FileImage = fi;
                                    Tex.CheckFormat();
                                    break;
                                }
                        }
                    }
                    Textures.Add(Tex);
                }

                for (int i = 0; i < MatList.Count; i++)
                {
                    GmoTreeMaterial Mat = new(MatList[i].Name, this);
                    for (int j = 0; j < MatList[i].Children.Count; j++)
                    {
                        switch (MatList[i].Children[j].TypeWithoutFlags)
                        {
                            case GmoChunkType.Ambient:
                            {
                                Mat.Ambient = (GmoAmbient)MatList[i].Children[j];
                                break;
                            }
                            case GmoChunkType.Diffuse:
                            {
                                Mat.Diffuse = (GmoDiffuse)MatList[i].Children[j];
                                break;
                            }
                            case GmoChunkType.Emission:
                            {
                                Mat.Emission = (GmoEmission)MatList[i].Children[j];
                                break;
                            }
                            case GmoChunkType.Specular:
                            {
                                Mat.Specular = (GmoSpecular)MatList[i].Children[j];
                                break;
                            }
                            case GmoChunkType.Refraction:
                            {
                                Mat.Refraction = (GmoRefraction)MatList[i].Children[j];
                                break;
                            }
                            case GmoChunkType.Reflection:
                            {
                                Mat.Reflection = (GmoReflection)MatList[i].Children[j];
                                break;
                            }
                            case GmoChunkType.Bump:
                            {
                                Mat.Bump = (GmoBump)MatList[i].Children[j];
                                break;
                            }
                            case GmoChunkType.RenderState:
                                {
                                    Mat.RenderStates.Add((GmoRenderState)MatList[i].Children[j]);
                                    break;
                                }
                            case GmoChunkType.BlindData:
                                {
                                    Mat.BlindData.Add((GmoBlindData)MatList[i].Children[j]);
                                    break;
                                }
                            case GmoChunkType.Layer:
                            {
                                GmoTreeLayer L = new(MatList[i].Children[j].Name, this);

                                for (int k = 0; k < MatList[i].Children[j].Children.Count; k++)
                                {
                                    switch (MatList[i].Children[j].Children[k].TypeWithoutFlags)
                                    {
                                        case GmoChunkType.SetTexture:
                                        {
                                            GmoSetTexture st = (GmoSetTexture)MatList[i].Children[j].Children[k];
                                            L.Texture = Textures[st.TextureRef.Index];
                                            break;
                                        }
                                        case GmoChunkType.MapType:
                                        {
                                            GmoMapType maptype = (GmoMapType)MatList[i].Children[j].Children[k];
                                            L.MapType = maptype.MapType;    
                                            break;
                                        }
                                        case GmoChunkType.MapFactor:
                                        {
                                            GmoMapFactor f = (GmoMapFactor)MatList[i].Children[j].Children[k];
                                            L.MapFactor = f.MapFactor;
                                            break;
                                        }
                                        case GmoChunkType.BlendFunc:
                                        {
                                            L.BlendFunction = (GmoBlendFunc)MatList[i].Children[j].Children[k];
                                            break;
                                        }
                                        case GmoChunkType.TexFunc:
                                        {
                                            L.TextureFunction = (GmoTexFunc)MatList[i].Children[j].Children[k];
                                            break;
                                        }
                                        case GmoChunkType.TexFilter:
                                        {
                                            L.TextureFilter = (GmoTexFilter)MatList[i].Children[j].Children[k];
                                            break;
                                        }
                                        case GmoChunkType.TexWrap:
                                        {
                                            L.TextureWrap = (GmoTexWrap)MatList[i].Children[j].Children[k];
                                            break;
                                        }
                                        case GmoChunkType.TexCrop:
                                        {
                                            L.TextureCrop = (GmoTexCrop)MatList[i].Children[j].Children[k];
                                            break;
                                        }
                                        case GmoChunkType.TexGen:
                                        {
                                            L.TextureGen = (GmoTexGen)MatList[i].Children[j].Children[k];
                                            break;
                                        }
                                        case GmoChunkType.TexMatrix:
                                        {
                                            GmoTexMatrix m = (GmoTexMatrix)MatList[i].Children[j].Children[k];
                                            L.TexMatrix = m.TexMatrix;
                                            break;
                                        }
                                    }
                                }

                                Mat.Layers.Add(L);
                                break;
                            }
                        }
                    }
                    Materials.Add(Mat);
                }

                for (int i = 0; i < PartList.Count; i++)
                {
                    GmoTreePart Part = new(PartList[i].Name, this);
                    for (int j = 0; j < PartList[i].Children.Count; j++)
                    {
                        switch (PartList[i].Children[j].TypeWithoutFlags)
                        {
                            case GmoChunkType.Arrays:
                                {
                                    GmoArrays a = (GmoArrays)PartList[i].Children[j];

                                    int vf = 0;
                                    int nf = 0;
                                    int uf = 0;
                                    int wf = 0;
                                    int cf = 0;
                                    
                                    if ((a.Format & GmoArrayFormat.VERTEX_FLOAT) == GmoArrayFormat.VERTEX_FLOAT)
                                        vf = 3;
                                    else if ((a.Format & GmoArrayFormat.VERTEX_SHORT) == GmoArrayFormat.VERTEX_SHORT)
                                        vf = 2;
                                    else if ((a.Format & GmoArrayFormat.VERTEX_BYTE) == GmoArrayFormat.VERTEX_BYTE)
                                        vf = 1;

                                    if ((a.Format & GmoArrayFormat.NORMAL_FLOAT) == GmoArrayFormat.NORMAL_FLOAT)
                                        nf = 3;
                                    else if ((a.Format & GmoArrayFormat.NORMAL_SHORT) == GmoArrayFormat.NORMAL_SHORT)
                                        nf = 2;
                                    else if ((a.Format & GmoArrayFormat.NORMAL_BYTE) == GmoArrayFormat.NORMAL_BYTE)
                                        nf = 1;

                                    if ((a.Format & GmoArrayFormat.TEXTURE_FLOAT) == GmoArrayFormat.TEXTURE_FLOAT)
                                        uf = 3;
                                    else if ((a.Format & GmoArrayFormat.TEXTURE_USHORT) == GmoArrayFormat.TEXTURE_USHORT)
                                        uf = 2;
                                    else if ((a.Format & GmoArrayFormat.TEXTURE_UBYTE) == GmoArrayFormat.TEXTURE_UBYTE)
                                        uf = 1;

                                    if ((a.Format & GmoArrayFormat.WEIGHT_FLOAT) == GmoArrayFormat.WEIGHT_FLOAT)
                                        wf = 3;
                                    else if ((a.Format & GmoArrayFormat.WEIGHT_USHORT) == GmoArrayFormat.WEIGHT_USHORT)
                                        wf = 2;
                                    else if ((a.Format & GmoArrayFormat.WEIGHT_UBYTE) == GmoArrayFormat.WEIGHT_UBYTE)
                                        wf = 1;

                                    if ((a.Format & GmoArrayFormat.COLOR_PF8888) == GmoArrayFormat.COLOR_PF8888)
                                        cf = 4;
                                    else if ((a.Format & GmoArrayFormat.COLOR_PF5650) == GmoArrayFormat.COLOR_PF5650)
                                        cf = 3;
                                    else if ((a.Format & GmoArrayFormat.COLOR_PF5551) == GmoArrayFormat.COLOR_PF5551)
                                        cf = 2;
                                    else if ((a.Format & GmoArrayFormat.COLOR_PF4444) == GmoArrayFormat.COLOR_PF4444)
                                        cf = 1;

                                    if (vf > VertexFormat) VertexFormat = vf;
                                    if (nf > NormalFormat) NormalFormat = nf;
                                    if (uf > UVFormat) UVFormat = uf;
                                    if (wf > WeightFormat) WeightFormat = wf;
                                    if (cf > ColorFormat) ColorFormat = cf;


                                    GmoTreeArrays Arrays = new(a, a.Name, this);
                                    Part.Arrays.Add(Arrays);
                                    break;
                                }
                            case GmoChunkType.Mesh:
                                {
                                    GmoTreeMesh Mesh = new(PartList[i].Children[j].Name, this);
                                    for (int k = 0; k < PartList[i].Children[j].Children.Count; k++)
                                    {
                                        switch (PartList[i].Children[j].Children[k].TypeWithoutFlags)
                                        {
                                            case GmoChunkType.SetMaterial:
                                            {
                                                GmoSetMaterial sm = (GmoSetMaterial)PartList[i].Children[j].Children[k];
                                                Mesh.Material = Materials[sm.MaterialRef.Index];
                                                break;
                                            }
                                            case GmoChunkType.DrawArrays:
                                            {
                                                GmoDrawArrays da = (GmoDrawArrays)PartList[i].Children[j].Children[k];
                                                GmoTreeDrawArrays DrawArrays = new(da);
                                                Mesh.DrawArrays.Add(DrawArrays);
                                                break;
                                            }
                                            case GmoChunkType.BlendSubset:
                                            {
                                                GmoBlendSubset bs = (GmoBlendSubset)PartList[i].Children[j].Children[k];
                                                Mesh.BlendSubsets.AddRange(bs.Subsets);
                                                break;
                                            }
                                        }
                                    }
                                    Part.Meshes.Add(Mesh);
                                    break;
                                }
                        }
                    }
                    for (int j = 0; j < Part.MeshCount; j++)
                    {
                        for (int k = 0; k < Part.Meshes[j].DrawArraysCount; k++)
                        {
                            Part.Meshes[j].DrawArrays[k].Arrays = Part.Arrays[Part.Meshes[j].DrawArrays[k].DrawArrays.ArraysRef.Index];
                        }
                        
                    }
                    Parts.Add(Part);
                }

                for (int i = 0; i < BoneList.Count; i++)
                {
                    GmoTreeBone Bone = new(BoneList[i].Name, this);
                    
                    for (int j = 0; j < BoneList[i].Children.Count; j++)
                    {
                        switch (BoneList[i].Children[j].TypeWithoutFlags)
                        {
                            case GmoChunkType.Translate:
                                {
                                    GmoTranslate translate = (GmoTranslate)BoneList[i].Children[j];
                                    Bone.Translate = translate.Translate;
                                    break;
                                }
                            case GmoChunkType.RotateQ:
                                {
                                    GmoRotateQ rq = (GmoRotateQ)BoneList[i].Children[j];
                                    Bone.RotateQ = rq.Rotation;
                                    //Vector3 rot = DegToRad(QuaternionToEuler(rq.Rotation));
                                    Bone.RotateZYX = RotZYXFromQuat(rq.Rotation);// new(rot.Z, rot.Y, rot.X);
                                    break;
                                }
                            case GmoChunkType.RotateZYX:
                                {
                                    GmoRotateZYX r = (GmoRotateZYX)BoneList[i].Children[j];
                                    Bone.RotateQ = QuatFromRotZYX(r.Rotation);
                                    Bone.RotateZYX = r.Rotation;
                                    break;
                                }
                            case GmoChunkType.RotateYXZ:
                                {
                                    GmoRotateYXZ r = (GmoRotateYXZ)BoneList[i].Children[j];
                                    Bone.RotateQ = QuatFromRotYXZ(r.Rotation);
                                    Bone.RotateZYX = new(r.XYZRotation.Z, r.XYZRotation.Y, r.XYZRotation.X);
                                    break;
                                }
                            case GmoChunkType.Scale:
                                {
                                    GmoScale s = (GmoScale)BoneList[i].Children[j];
                                    Bone.Scale = s.Scale;
                                    break;
                                }
                            case GmoChunkType.Pivot:
                                {
                                    GmoPivot p = (GmoPivot)BoneList[i].Children[j];
                                    Bone.Pivot = p.Pivot;
                                    break;
                                }
                            case GmoChunkType.BoneState:
                                {
                                    GmoBoneState s = (GmoBoneState)BoneList[i].Children[j];
                                    if (s.State == GmoBoneStateMode.Z_SORT)
                                        Bone.ZSort = s.Value;
                                    break;
                                }
                            case GmoChunkType.ParentBone:
                                {
                                    GmoParentBone p = (GmoParentBone)BoneList[i].Children[j];
                                    Parents[i] = p.ParentBone;
                                    IndexesWithParents.Add(i);
                                    break;
                                }
                            case GmoChunkType.BlendBones:
                                {
                                    GmoBlendBones bb = (GmoBlendBones)BoneList[i].Children[j];
                                    BlendBones[i] = bb.Bones;
                                    IndexesWithBlendBones.Add(i);
                                    break;
                                }
                            case GmoChunkType.BlendOffsets:
                                {
                                    GmoBlendOffsets bo = (GmoBlendOffsets)BoneList[i].Children[j];
                                    Bone.BlendOffsets = bo.Offsets;
                                    break;
                                }
                            case GmoChunkType.DrawPart:
                                {
                                    GmoDrawPart dp = (GmoDrawPart)BoneList[i].Children[j];
                                    Bone.DrawParts.Add(Parts[dp.PartRef.Index]);
                                    break;
                                }
                            case GmoChunkType.BlindData:
                                {
                                    Bone.BlindData.Add((GmoBlindData)BoneList[i].Children[j]);
                                    break;
                                }
                        }
                    }
                    Bones.Add(Bone);
                }
                
                for (int i = 0; i < Bones.Count; i++)
                {
                    if (IndexesWithParents.Contains(i))
                    {
                        Bones[i].Parent = Bones[Parents[i].Index];
                        Bones[Parents[i].Index].Children.Add(Bones[i]);
                    }
                    if (IndexesWithBlendBones.Contains(i))
                    {
                        Bones[i].BlendBones = new();
                        for (int j = 0; j < BlendBones[i].Count; j++)
                        {
                            Bones[i].BlendBones.Add(Bones[BlendBones[i][j].Index]);
                        }
                    }
                }

                for (int i = 0; i < MotionList.Count; i++)
                {
                    GmoTreeMotion Mot = new(MotionList[i].Name, this);
                    List<GmoAnimate> Animates = new();
                    List<GmoFCurve> FCurves = new();
                    for (int j = 0; j < MotionList[i].Children.Count; j++)
                    {
                        switch (MotionList[i].Children[j].TypeWithoutFlags)
                        {
                            case GmoChunkType.FrameRate:
                                {
                                    GmoFrameRate fr = (GmoFrameRate)MotionList[i].Children[j];
                                    Mot.FrameRate = fr.FPS;
                                    break;
                                }
                            case GmoChunkType.FrameLoop:
                                {
                                    GmoFrameLoop fl = (GmoFrameLoop)MotionList[i].Children[j];
                                    Mot.FrameLoop = new Vector2(fl.Start, fl.End);
                                    break;
                                }
                            case GmoChunkType.Animate:
                                {
                                    Animates.Add((GmoAnimate)MotionList[i].Children[j]);
                                    break;
                                }
                            case GmoChunkType.FCurve:
                                {
                                    FCurves.Add((GmoFCurve)MotionList[i].Children[j]);
                                    break;
                                }
                        }
                    }

                    for (int j = 0; j < Animates.Count; j++)
                    {
                        int FCurveIndex = Animates[j].FcurveRef.Index;
                        if (FCurveIndex > -1 && FCurveIndex < FCurves.Count)
                        {
                            GmoFCurve FCurve = FCurves[FCurveIndex];
                            GmoTreeAnimation Anim = new(FCurve.Name, this);
                            Anim.FCurveType = FCurve.FCurveType;
                            Anim.AnimationType = Animates[j].AnimatedType;
                            Anim.KeyFrames = FCurve.KeyFrames;
                            if (Animates[j].BlockRef.Type == GmoChunkType.Bone && Animates[j].BlockRef.Index < Bones.Count)
                            {
                                Anim.Bone = Bones[Animates[j].BlockRef.Index];
                                Mot.Animations.Add(Anim);
                            }
                            else if (Animates[j].BlockRef.Type == GmoChunkType.Material && Animates[j].BlockRef.Index < Materials.Count)
                            {
                                Anim.Material = Materials[Animates[j].BlockRef.Index];
                                Mot.Animations.Add(Anim);
                            }
                        }
                    }

                    Motions.Add(Mot);
                }

                if (OverwriteFormat != GmoArrayFormat.VERTEX_NONE)
                {
                    if ((OverwriteFormat & GmoArrayFormat.VERTEX_FLOAT) == GmoArrayFormat.VERTEX_FLOAT)
                        VertexFormat = 3;
                    else if ((OverwriteFormat & GmoArrayFormat.VERTEX_SHORT) == GmoArrayFormat.VERTEX_SHORT)
                        VertexFormat = 2;
                    else if ((OverwriteFormat & GmoArrayFormat.VERTEX_BYTE) == GmoArrayFormat.VERTEX_BYTE)
                        VertexFormat = 1;

                    if ((OverwriteFormat & GmoArrayFormat.TEXTURE_FLOAT) == GmoArrayFormat.TEXTURE_FLOAT)
                        UVFormat = 3;
                    else if ((OverwriteFormat & GmoArrayFormat.TEXTURE_USHORT) == GmoArrayFormat.TEXTURE_USHORT)
                        UVFormat = 2;
                    else if ((OverwriteFormat & GmoArrayFormat.TEXTURE_UBYTE) == GmoArrayFormat.TEXTURE_UBYTE)
                        UVFormat = 1;
                }
            }

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8604 // Possible null reference argument.
            public GmoFile ToGmo()
            {
                GmoFile File = new();
                GmoBinaryChunk model = new(File.FileChunk, GmoChunkType.Model, Name);

                for (int i = 0; i < BlindData.Count; i++)
                {
                    BlindData[i].Parent = File.FileChunk;
                    File.FileChunk.Children.Add(BlindData[i]);
                }

                bool UseVertexOffset = VertexFormat < 3;
                bool UseUVOffset = UVFormat < 3;
                Vector3 VScale = Vector3.One;
                Vector3 VOffset = Vector3.Zero;
                Vector2 TScale = Vector2.One;
                Vector2 TOffset = Vector2.Zero;

                Vector3 VMin = new(10000000.0f);
                Vector3 VMax = new(-10000000.0f);
                Vector2 TMin = new(10000000.0f);
                Vector2 TMax = new(-10000000.0f);

                for (int i = 0; i < Parts.Count; i++)
                    for (int j = 0; j < Parts[i].ArraysCount; j++)
                    {
                        for (int k = 0; k < Parts[i].Arrays[j].arrays.Vertices.Count; k++)
                        {
                            GmoVertex v = Parts[i].Arrays[j].arrays.Vertices[k];

                            if (VMin.X > v.Position.X) VMin.X = v.Position.X;
                            if (VMin.Y > v.Position.Y) VMin.Y = v.Position.Y;
                            if (VMin.Z > v.Position.Z) VMin.Z = v.Position.Z;
                            if (VMax.X < v.Position.X) VMax.X = v.Position.X;
                            if (VMax.Y < v.Position.Y) VMax.Y = v.Position.Y;
                            if (VMax.Z < v.Position.Z) VMax.Z = v.Position.Z;

                            if (TMin.X > v.UV.X) TMin.X = v.UV.X;
                            if (TMin.Y > v.UV.Y) TMin.Y = v.UV.Y;
                            if (TMax.X < v.UV.X) TMax.X = v.UV.X;
                            if (TMax.Y < v.UV.Y) TMax.Y = v.UV.Y;
                        }
                    }
                float[] Two = { 255.0f / 128.0f, 65535.0f / 32768.0f };

                model.Children.Insert(0, new GmoBoundingBox(model, VMin, VMax));
                
                if (UseUVOffset)
                {
                    float max = Two[UVFormat - 1];
                    TScale = new((TMax.X - TMin.X) / max, (TMax.Y - TMin.Y) / max);
                    TOffset = TMin;
                    GmoVertexOffset of = new(model, string.Empty, TOffset, TScale);
                    model.Children.Insert(0, of);
                }

                if (UseVertexOffset)
                {
                    float max = Two[VertexFormat - 1];
                    float d = VMax.X - VMin.X;
                    if (d < VMax.Y - VMin.Y) d = VMax.Y - VMin.Y;
                    if (d < VMax.Z - VMin.Z) d = VMax.Z - VMin.Z;
                    d /= max;
                    VScale = new(d);
                    VOffset = VMin + VScale;
                    GmoVertexOffset of = new(model, string.Empty, VOffset, VScale);
                    model.Children.Insert(0, of);
                }
                
                for (int i = 0; i < Bones.Count; i++)
                    model.Children.Add(Bones[i].ToGmo(model));

                for (int i = 0; i < Parts.Count; i++)
                {
                    GmoBinaryChunk Part = new(model, GmoChunkType.Part, Parts[i].Name);

                    for (int j = 0; j < Parts[i].MeshCount; j++)
                    {
                        GmoBinaryChunk Mesh = new(Part, GmoChunkType.Mesh, Parts[i].Meshes[j].Name);
                        if (Parts[i].Meshes[j].Material != null)
                        {
                            GmoRef MatRef = new();
                            MatRef.Level = 2;
                            MatRef.Type = GmoChunkType.Material;
                            MatRef.Index = (ushort)Materials.IndexOf(Parts[i].Meshes[j].Material);
                            GmoSetMaterial sm = new(Mesh, MatRef);
                            Mesh.Children.Add(sm);
                        }
                        if (Parts[i].Meshes[j].BlendSubsets.Count > 0)
                        {
                            GmoBlendSubset bs = new(Mesh, Parts[i].Meshes[j].BlendSubsets);
                            Mesh.Children.Add(bs);
                        }
                        for (int k = 0; k < Parts[i].Meshes[j].DrawArraysCount; k++)
                        {
                            GmoDrawArrays da = Parts[i].Meshes[j].DrawArrays[k].DrawArrays;
                            da.Parent = Mesh;
                            da.ArraysRef.Index = (ushort)Parts[i].Arrays.IndexOf(Parts[i].Meshes[j].DrawArrays[k].Arrays);
                            Mesh.Children.Add(da);
                        }
                        Part.Children.Add(Mesh);
                    }
                    Vector3 min = new(10000000.0f);
                    Vector3 max = new(-10000000.0f);
                    for (int j = 0; j < Parts[i].ArraysCount; j++)
                    {
                        GmoArrays a = new GmoArrays(null, Parts[i].Arrays[j].Name,
                            Parts[i].Arrays[j].arrays.Format,
                            Parts[i].Arrays[j].arrays.MorphCount,
                            Parts[i].Arrays[j].arrays.MorphFormat,
                            Parts[i].Arrays[j].arrays.Vertices)
                        {
                            Parent = Part
                        };

                        if (((a.Format & GmoArrayFormat.TEXTURE_FLOAT) != 0) && (UVFormat > 0))
                        {
                            a.Format &= ~GmoArrayFormat.TEXTURE_FLOAT;
                            a.Format |= (GmoArrayFormat)(UVFormat << 0);
                        }
                        if (((a.Format & GmoArrayFormat.COLOR_PF8888) != 0) && (ColorFormat > 0))
                        {
                            a.Format &= ~GmoArrayFormat.COLOR_PF8888;
                            a.Format |= (GmoArrayFormat)(ColorFormat << 2);
                        }
                        if (((a.Format & GmoArrayFormat.NORMAL_FLOAT) != 0) && (NormalFormat > 0))
                        {
                            a.Format &= ~GmoArrayFormat.NORMAL_FLOAT;
                            a.Format |= (GmoArrayFormat)(NormalFormat << 5);
                        }
                        if ((a.Format & GmoArrayFormat.VERTEX_FLOAT) != 0 && (VertexFormat > 0))
                        {
                            a.Format &= ~GmoArrayFormat.VERTEX_FLOAT;
                            a.Format |= (GmoArrayFormat)(VertexFormat << 7);
                        }
                        if (((a.Format & GmoArrayFormat.WEIGHT_FLOAT) != 0) && (WeightFormat > 0))
                        {
                            a.Format &= ~GmoArrayFormat.WEIGHT_FLOAT;
                            a.Format |= (GmoArrayFormat)(WeightFormat << 9);
                        }

                for (int k = 0; k < a.VertexCount; k++)
                        {
                            GmoVertex v = Parts[i].Arrays[j].arrays.Vertices[k];
                            if (v.Position.X < min.X)
                                min.X = v.Position.X;
                            if (v.Position.X > max.X)
                                max.X = v.Position.X;
                            if (v.Position.Y < min.Y)
                                min.Y = v.Position.Y;
                            if (v.Position.Y > max.Y)
                                max.Y = v.Position.Y;
                            if (v.Position.Z < min.Z)
                                min.Z = v.Position.Z;
                            if (v.Position.Z > max.Z)
                                max.Z = v.Position.Z;
                            v.Position -= VOffset;
                            v.Position /= VScale;
                            v.UV -= TOffset;
                            v.UV /= TScale;
                            a.Vertices[k] = v;
                        }

                        Part.Children.Add(a);
                    }
                    Part.Children.Insert(0, new GmoBoundingBox(Part, min, max));
                    model.Children.Add(Part);
                }
                for (int i = 0; i < Materials.Count; i++)
                {
                    model.Children.Add(Materials[i].ToGmo(model));
                }

                for (int i = 0; i < Textures.Count; i++)
                {
                    GmoBinaryChunk Texture = new(model, GmoChunkType.Texture, Textures[i].Name);
                    if (Textures[i].FileName != null && Textures[i].FileName != String.Empty)
                    {
                        GmoFileName filename = new(Texture, Textures[i].FileName);
                        Texture.Children.Add(filename);
                    }
                    if (Textures[i].FileImage != null)
                    {
                        GmoFileImage fi = Textures[i].FileImage;
                        fi.Parent = Texture;
                        Texture.Children.Add(fi);
                    }
                    model.Children.Add(Texture);
                }

                for (int i = 0; i < Motions.Count; i++)
                    model.Children.Add(Motions[i].ToGmo(model));

                File.FileChunk.Children.Add(model);
                File.MakeChunkNamesUnique();
                return File;
            }
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning restore CS8604 // Possible null reference argument.
            public void UpdateColorFormat()
            {
                bool ColorsExist = false;
                for (int i = 0; i < Parts.Count; i++)
                    for (int j = 0; j < Parts[i].ArraysCount; j++)
                        if (Parts[i].Arrays[j].HasColors)
                            ColorsExist = true;

                if (ColorsExist && ColorFormat == 0)
                    ColorFormat = 4;
                else if (!ColorsExist)
                    ColorFormat = 0;
            }
        }
    }
}
