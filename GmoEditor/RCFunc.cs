using static GmoEditor.TreeFunc;
using static GmoEditor.GmoTree;
using PiosGmoLibrary;
using PiosGmoLibrary.GmoChunks;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
using FontAwesome.Sharp;
using System.Reflection;
using System.Diagnostics;
using System.Data;
using Newtonsoft.Json;
using static GJ.IO.BitMapMethods;
using static GmoEditor.GmoTree.GmoModelTree;
using OpenTK.Graphics;
using static PiosGmoLibrary.GmoEnums;
using System.Numerics;
using MathHelper = OpenTK.MathHelper;

namespace GmoEditor
{
    public partial class MainForm
    {
        public static TransformWindow? TransformEditor;
        public static MainForm Main;
        public static TreeNode? SelectedObjectNode;
#pragma warning disable CS8601 // Possible null reference assignment.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8604 // Possible null reference argument.
        public static void SetTransform(Vector3 pos, Vector3 rot, Vector3 scl)
        {
            if (SelectedObjectNode != null)
            {
                Matrix4x4 offset = Matrix4x4.CreateScale(scl) *
                                      Matrix4x4.CreateRotationX(MathHelper.DegreesToRadians(rot.X)) *
                                      Matrix4x4.CreateRotationY(MathHelper.DegreesToRadians(rot.Y)) *
                                      Matrix4x4.CreateRotationZ(MathHelper.DegreesToRadians(rot.Z)) *
                                      Matrix4x4.CreateTranslation(pos);
                if (SelectedObjectNode.Text == "Arrays" && SelectedObjectNode.Parent.Tag?.GetType() == typeof(GmoTreePart))
                {
                    GmoTreePart SelectedPart = (GmoTreePart)SelectedObjectNode.Parent.Tag;
                    TransformPart(SelectedPart, offset);
                }
                else if (SelectedObjectNode.Text == "Parts" && SelectedObjectNode.Parent.Tag?.GetType() == typeof(GmoModelTree))
                {
                    GmoModelTree model = (GmoModelTree)SelectedObjectNode.Parent.Tag;
                    foreach (GmoTreePart p in model.Parts)
                    {
                        TransformPart(p, offset);
                    }
                }
                else if (SelectedObjectNode.Tag.GetType() == typeof(GmoTreePart))
                {
                    GmoTreePart SelectedPart = (GmoTreePart)SelectedObjectNode.Tag;
                    TransformPart(SelectedPart, offset);
                }
                else if (SelectedObjectNode.GetType() == typeof(GmoTreeArrays))
                {
                    GmoTreeArrays SelectedArrays = (GmoTreeArrays)SelectedObjectNode.Tag;
                    TransformArrays(SelectedArrays, offset);
                }
                else return;

                ReloadTree();
            }
        }
        private static void TransformPart(GmoTreePart part, Matrix4x4 offset)
        {
            foreach (GmoTreeArrays a in part.Arrays)
            {
                TransformArrays(a, offset);
            }
        }
        private static void TransformArrays(GmoTreeArrays arrays, Matrix4x4 offset)
        {
            for (int i = 0; i < arrays.arrays.Vertices.Count; i++)
            {
                arrays.arrays.Vertices[i] = new()
                {
                    Position = Vector3.Transform(arrays.arrays.Vertices[i].Position, offset),
                    Normal = Vector3.TransformNormal(arrays.arrays.Vertices[i].Normal, offset),
                    Color = arrays.arrays.Vertices[i].Color,
                    Weight = arrays.arrays.Vertices[i].Weight,
                    UV = arrays.arrays.Vertices[i].UV,
                    UV2 = arrays.arrays.Vertices[i].UV2,
                    UV3 = arrays.arrays.Vertices[i].UV3,
                };
            }
        }
        public static void EditTransform_Click(object? sender, EventArgs e)
        {
            if (TransformEditor != null && TransformEditor.WasShown)
            {
                SelectedObjectNode = null;
                TransformEditor.Close();
            }

            if (SelectedNode != null)
            {
                SelectedObjectNode = SelectedNode;
                TransformEditor = new(Main);
                TransformEditor.Show();
            }
        }
        public static void OpenSpecificFile_Click(object? sender, EventArgs e)
        {
            ToolStripItem? item = (ToolStripItem?)sender;
            Main.LoadGmo(Main.RecentlyOpen[(int)item.Tag]);
        }
        public static void EditBlindData_Click(object? sender, EventArgs e)
        {
            GmoRenameableBDNode CurNode = (GmoRenameableBDNode)SelectedNode.Tag;

            BlindDataEditor bde = new BlindDataEditor(CurNode.BlindData);
            bde.ShowDialog();
            if (bde.Confirmed)
            {
                CurNode.BlindData = bde.Output;
            }
        }
        public static void ExportAllMotions_Click(EFormat? ExportFormat = null)
        {
            if (SelectedNode != null)
            {
                if (SelectedNode.Text == "Motions" && SelectedNode.Parent.Tag.GetType() == typeof(GmoModelTree) && SelectedNode.Nodes.Count > 0)
                {
                    if (ExportFormat == null)
                    {
                        DropDownInput formatDialog = new("Select Format", "Select the format to export as", new object[]
                            {
                            "GMO",
                            "GMS",
                            "DAE",
                            });
                        if (formatDialog.ShowDialog() == DialogResult.OK)
                            ExportFormat = (EFormat)formatDialog.SelectedIndex;
                        else
                            return;
                    }

                    FolderBrowserDialog dialog = new();
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        for (int n = 0; n < SelectedNode.Nodes.Count; n++)
                        {
                            GmoTreeMotion motion = (GmoTreeMotion)SelectedNode.Nodes[n].Tag;
                            GmoFile m = new();
                            GmoBinaryChunk model = new(m.FileChunk, GmoChunkType.Model, motion.Name);

                            bool ExportMaterials = false;
                            bool ExportBones = false;

                            for (int i = 0; i < motion.AnimationCount; i++)
                                if (motion.Animations[i].Material != null)
                                    ExportMaterials = true;
                                else if (motion.Animations[i].Bone != null)
                                    ExportBones = true;

                            if (ExportBones)
                            {
                                for (int i = 0; i < motion.Tree.Bones.Count; i++)
                                    model.Children.Add(motion.Tree.Bones[i].ToGmo(model, true));
                            }

                            if (ExportMaterials)
                            {
                                for (int i = 0; i < motion.Tree.Materials.Count; i++)
                                    model.Children.Add(motion.Tree.Materials[i].ToGmo(model, true));
                            }

                            model.Children.Add(motion.ToGmo(model));

                            m.FileChunk.Children.Add(model);

                            if (ExportFormat == EFormat.Gmo)
                            {
                                m.Save(Path.Combine(dialog.SelectedPath, motion.Name + ".gmo"));
                            }
                            else if (ExportFormat == EFormat.Gms)
                            {
                                File.WriteAllText(Path.Combine(dialog.SelectedPath, motion.Name + ".gms"), m.SaveAsText());
                            }
                            else
                            {

                            }
                        }
                    }
                }
            }
        }
        public static void ExportAllMotionsAsOneFile_Click(object? sender, EventArgs e)
        {
            if (SelectedNode != null)
            {
                if (SelectedNode.Text == "Motions" && SelectedNode.Parent.Tag.GetType() == typeof(GmoModelTree) && SelectedNode.Nodes.Count > 0)
                {
                    GmoModelTree Tree = (GmoModelTree)SelectedNode.Parent.Tag;
                    SaveFileDialog dialog = new SaveFileDialog
                    {
                        Title = "Save your model file",
                        Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms",
                        FileName = Tree.Name
                    };
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        bool ExportMaterials = false;
                        bool ExportBones = false;
                        GmoFile m = new();
                        GmoBinaryChunk model = new(m.FileChunk, GmoChunkType.Model, Tree.Name);

                        for (int i = 0; i < SelectedNode.Nodes.Count; i++)
                        {
                            GmoTreeMotion motion = (GmoTreeMotion)SelectedNode.Tag;
                            for (int j = 0; j < motion.AnimationCount; j++)
                                if (motion.Animations[i].Material != null)
                                    ExportMaterials = true;
                                else if (motion.Animations[i].Bone != null)
                                    ExportBones = true;
                        }

                        if (ExportBones)
                        {
                            for (int i = 0; i < Tree.Bones.Count; i++)
                                model.Children.Add(Tree.Bones[i].ToGmo(model, true));
                        }

                        if (ExportMaterials)
                        {
                            for (int i = 0; i < Tree.Materials.Count; i++)
                                model.Children.Add(Tree.Materials[i].ToGmo(model, true));
                        }

                        for (int i = 0; i < SelectedNode.Nodes.Count; i++)
                        {
                            GmoTreeMotion motion = (GmoTreeMotion)SelectedNode.Tag;
                            model.Children.Add(motion.ToGmo(model));
                        }

                        m.FileChunk.Children.Add(model);

                        if (dialog.FilterIndex == 1)
                        {
                            m.Save(dialog.FileName);
                        }
                        else if (dialog.FilterIndex == 2)
                        {
                            File.WriteAllText(dialog.FileName, m.SaveAsText());
                        }
                    }
                }
            }
        }
        public static void ExportMotion_Click(object? sender, EventArgs e)
        {
            if (SelectedNode != null)
            {
                if (SelectedNode.Tag != null)
                {
                    if (SelectedNode.Tag.GetType() == typeof(GmoTreeMotion))
                    {
                        GmoTreeMotion motion = (GmoTreeMotion)SelectedNode.Tag;

                        SaveFileDialog dialog = new SaveFileDialog
                        {
                            Title = "Save your model file",
                            Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms",
                            FileName = motion.Name
                        };
                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            GmoFile m = new();
                            GmoBinaryChunk model = new(m.FileChunk, GmoChunkType.Model, motion.Name);

                            bool ExportMaterials = false;
                            bool ExportBones = false;

                            for (int i = 0; i < motion.AnimationCount; i++)
                                if (motion.Animations[i].Material != null)
                                    ExportMaterials = true;
                                else if (motion.Animations[i].Bone != null)
                                    ExportBones = true;

                            if (ExportBones)
                            {
                                for (int i = 0; i < motion.Tree.Bones.Count; i++)
                                    model.Children.Add(motion.Tree.Bones[i].ToGmo(model, true));
                            }

                            if (ExportMaterials)
                            {
                                for (int i = 0; i < motion.Tree.Materials.Count; i++)
                                    model.Children.Add(motion.Tree.Materials[i].ToGmo(model, true));
                            }

                            model.Children.Add(motion.ToGmo(model));

                            m.FileChunk.Children.Add(model);

                            if (dialog.FilterIndex == 1)
                            {
                                m.Save(dialog.FileName);
                            }
                            else if (dialog.FilterIndex == 2)
                            {
                                File.WriteAllText(dialog.FileName, m.SaveAsText());
                            }
                        }
                    }
                }
            }
        }
        public static void BonesAdd_Click(object? sender, EventArgs e)
        {
            StringInput nameInput = new StringInput("Enter name","Enter a name for the bone");
            if (nameInput.ShowDialog() == DialogResult.OK)
            {
                model.Bones.Add(new(nameInput.InputString, model));
                ReloadTree(AddedName:nameInput.InputString);
            }
        }
        public static void BonesAddChild_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeBone b)
            {
                StringInput nameInput = new StringInput("Enter name", "Enter a name for the bone");
                if (nameInput.ShowDialog() == DialogResult.OK)
                {
                    GmoTreeBone newBone = new(nameInput.InputString, model);
                    newBone.Parent = b;
                    b.Children.Add(newBone);
                    model.Bones.Add(newBone);
                    ReloadTree(AddedName:nameInput.InputString);
                }
            }
        }
        public static void BonesRemove_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeBone b)
            {
                if (b.ChildrenCount > 0)
                {
                    bool Reparent = false;
                    if (config.RemoveBones == Config.YesNoAsk.No)
                        Reparent = true;
                    else if (config.RemoveBones == Config.YesNoAsk.Ask)
                    {
                        YesNoInput input = new("Selection", "Should the children bones be removed?");
                        DialogResult res = input.ShowDialog();
                        if (res == DialogResult.No)
                            Reparent = true;
                        else if (res != DialogResult.Yes)
                            return;
                    }
                    if (Reparent)
                    {
                        for (int i = 0; i < b.Children.Count; i++)
                        {
                            b.Children[i].Parent = b.Parent;
                            if (b.Parent != null)
                                b.Parent.Children.Add(b.Children[i]);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < b.Children.Count; i++)
                            model.Bones.Remove(b.Children[i]);
                    }
                }

                if (b.Parent != null)
                    b.Parent.Children.Remove(b);
                model.Bones.Remove(b);
            }
            ReloadTree();
        }
        public static void RemoveAllBones_Click(object? sender, EventArgs e)
        {
            model.Bones.Clear();
            ReloadTree();
        }
        public static void BonesSetParent_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeBone b)
            {
                List<GmoTreeBone> UseableBones = model.Bones.Except(b.GetAllChildren()).ToList();
                UseableBones.Remove(b);

                string[] Bones = new string[UseableBones.Count + 1];
                Bones[0] = "unset";
                for (int i = 0; i < UseableBones.Count; i++)
                    Bones[i + 1] = UseableBones[i].Name;
                int UsedIndex = UseableBones.IndexOf(b.Parent) + 1;
                ChunkPicker Picker = new ChunkPicker(Bones, "Select a bone", selectedIndex: UsedIndex);
                if (Picker.ShowDialog() == DialogResult.OK)
                {
                    if (b.Parent != null)
                    {
                        b.Parent.Children.Remove(b);
                    }
                    if (Picker.SelectedIndex != 0)
                    {
                        b.Parent = model.Bones[Picker.SelectedIndex - 1];
                        model.Bones[Picker.SelectedIndex - 1].Children.Add(b);
                    }
                    else
                        b.Parent = null;
                    ReloadTree();
                }
            }
        }
        private static GmoModelTree? ImportModelFile()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                CheckFileExists = true,
                Multiselect = true,
                Title = "Select a file containing model data to open",
                Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms|Fbx file (*.fbx)|*.fbx|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(dialog.FileName).ToLower();
                List<GmoTreeMaterial> Materials = new();
                GmoModelTree NewData;
                if (ext == ".gms" || ext == ".mds")
                {
                    try
                    {
                        GmoFile import = GmoFile.ReadFromText(dialog.FileName);
                        NewData = new GmoModelTree(import);
                    }
                    catch
                    {
                        MessageWindow window = new("ERROR", "Error while importing gms data");
                        window.ShowDialog();
                        return null;
                    }
                }
                else if (ext == ".fbx")
                {
                    GmoModelTree? import = ConvertToGmo(dialog.FileName);
                    if (import == null)
                    {
                        MessageWindow window = new("ERROR", "Error while converting");
                        window.ShowDialog();
                        return null;
                    }
                    NewData = import;
                }
                else
                {
                    List<GmoModelTree> ImportTrees = ImportGmo(dialog.FileName);
                    if (ImportTrees.Count > 1)
                    {
                        string[] Gmos = new string[ImportTrees.Count];
                        for (int i = 0; i < ImportTrees.Count; i++)
                            Gmos[i] = ImportTrees[i].Name;
                        ChunkPicker Picker = new ChunkPicker(Gmos, "Select gmo file to import", selectedIndex: 0);
                        if (Picker.ShowDialog() == DialogResult.OK)
                        {
                            NewData = ImportTrees[Picker.SelectedIndex];
                        }
                        else
                            return null;
                    }
                    else if (ImportTrees.Count == 1)
                    {
                        NewData = ImportTrees[0];
                    }
                    else
                    {
                        MessageWindow window = new("ERROR", "Unable to import gmo data");
                        window.ShowDialog();
                        return null;
                    }
                }
                return NewData;
            }
            return null;
        }
        private static List<string> ExistingBones = new List<string>();
        private static List<GmoTreePart> PartsToAdd = new List<GmoTreePart>();
        private static string CreateBone(GmoTreeBone NewBone)
        {
            if (NewBone.Parent != null)
            {
                NewBone.Parent = model.Bones[ExistingBones.IndexOf(CreateBone(NewBone.Parent))];
                if (!NewBone.Parent.Children.Contains(NewBone))
                    NewBone.Parent.Children.Add(NewBone);
            }
            string thisPath = NewBone.GetPath();
            bool alreadyAdded = false;
            if (!ExistingBones.Contains(thisPath))
            {
                NewBone.Tree = model;
                NewBone.Children.Clear(); //Don't add the children of this bone to the new tree yet
                if (NewBone.DrawParts != null)
                {
                    for (int i = NewBone.DrawParts.Count - 1; i >= 0; i--)
                    {
                        if (!PartsToAdd.Contains(NewBone.DrawParts[i]))
                            NewBone.DrawParts.Remove(NewBone.DrawParts[i]);
                    }
                }
                model.Bones.Add(NewBone);
                ExistingBones.Add(thisPath);
            }
            else
            {
                GmoTreeBone current = model.Bones[ExistingBones.IndexOf(thisPath)];
                if (current.BlendBones == null || current.BlendBones.Count == 0)
                {
                    current.BlendBones = new List<GmoTreeBone>();
                    for (int i = 0; i < NewBone.BlendBonesCount; i++)
                    {
                        current.BlendBones.Add(model.Bones[ExistingBones.IndexOf(CreateBone(NewBone.BlendBones[i]))]);
                    }
                    alreadyAdded = true;
                    if (current.DrawParts == null)
                        current.DrawParts = new List<GmoTreePart>();
                    for (int i = 0; i < NewBone.DrawParts.Count; i++)
                    {
                        if (PartsToAdd.Contains(NewBone.DrawParts[i]))
                            current.DrawParts.Add(NewBone.DrawParts[i]);
                    }
                }
                else
                {
                    NewBone.Tree = model;
                    NewBone.Children.Clear();
                    model.Bones.Add(NewBone);
                    ExistingBones.Add(thisPath);
                }
            }

            if (!alreadyAdded)
            {
                for (int i = 0; i < NewBone.BlendBonesCount; i++)
                {
                    NewBone.BlendBones[i] = model.Bones[ExistingBones.IndexOf(CreateBone(NewBone.BlendBones[i]))];
                }
            }

            for (int i = 0; i < NewBone.DrawParts.Count; i++)
            {
                if (PartsToAdd.Contains(NewBone.DrawParts[i]) && !model.Parts.Contains(NewBone.DrawParts[i]))
                {
                    NewBone.DrawParts[i].Tree = model;
                    model.Parts.Add(NewBone.DrawParts[i]);
                    for (int j = 0; j < NewBone.DrawParts[i].MeshCount; j++)
                    {
                        NewBone.DrawParts[i].Meshes[j].Tree = model;
                        if (NewBone.DrawParts[i].Meshes[j].Material != null &&
                            !model.Materials.Contains(NewBone.DrawParts[i].Meshes[j].Material))
                        {
                            NewBone.DrawParts[i].Meshes[j].Material.Tree = model;
                            foreach (GmoTreeLayer layer in NewBone.DrawParts[i].Meshes[j].Material.Layers)
                            {
                                layer.Tree = model;
                                if (layer.Texture != null)
                                {
                                    if (!model.Textures.Contains(layer.Texture))
                                    {
                                        layer.Texture.Tree = model;
                                        model.Textures.Add(layer.Texture);
                                    }
                                }
                            }
                            int matIndex = model.Materials.FindIndex(x => x.Name == NewBone.DrawParts[i].Meshes[j].Material.Name);
                            if (matIndex > -1)
                            {
                                foreach (GmoTreePart OgPart in model.Parts)
                                {
                                    foreach (GmoTreeMesh OgMesh in OgPart.Meshes.FindAll(x => x.Material == model.Materials[matIndex]))
                                    {
                                        OgMesh.Material = NewBone.DrawParts[i].Meshes[j].Material;
                                    }
                                }
                                model.Materials.RemoveAt(matIndex);
                            }
                            model.Materials.Add(NewBone.DrawParts[i].Meshes[j].Material);
                        }
                    }
                }
            }
            return thisPath;
        }

        public static void PartsReplace_Click(object? sender, EventArgs e)
        {
            GmoModelTree? NewData = ImportModelFile();

            if (NewData == null)
                return;

            string[] ANames = new string[NewData.PartCount];
            for (int i = 0; i < NewData.PartCount; i++)
                ANames[i] = NewData.Parts[i].Name;

            PartsToAdd.Clear();

            ChunkPicker Picker = new ChunkPicker(ANames, "Select parts to import", true);
            if (Picker.ShowDialog() == DialogResult.OK)
            {
                for (int i = 0; i < Picker.SelectedIndices.Count; i++)
                {
                    PartsToAdd.Add(NewData.Parts[Picker.SelectedIndices[i]]);
                }
            }
            else
                return;
            if (PartsToAdd.Count == 0)
                return;

            string[] RNames = new string[model.PartCount];
            for (int i = 0; i < model.PartCount; i++)
                RNames[i] = model.Parts[i].Name;

            ChunkPicker RPicker = new ChunkPicker(RNames, "Select parts to remove", true);
            if (RPicker.ShowDialog() == DialogResult.OK)
            {
                List<GmoTreePart> PartsToRemove = new();
                for (int i = 0; i < RPicker.SelectedIndices.Count; i++)
                {
                    PartsToRemove.Add(model.Parts[RPicker.SelectedIndices[i]]);
                }
                model.Parts.RemoveAll(x => PartsToRemove.Contains(x));
                for (int i = 0; i < model.BoneCount; i++)
                {
                    model.Bones[i].DrawParts.RemoveAll(x => PartsToRemove.Contains(x));
                }
                
            }
            else
                return;

            ExistingBones.Clear();

            for (int i = 0; i < model.BoneCount; i++)
                ExistingBones.Add(model.Bones[i].GetPath());

            foreach (GmoTreeBone bone in NewData.Bones)
                CreateBone(bone);

            PartsToAdd.Clear();
            ExistingBones.Clear();
            ReloadTree();
        }
        public static void PartsAdd_Click(object? sender, EventArgs e)
        {
            GmoModelTree? NewData = ImportModelFile();

            if (NewData == null)
                return;

            string[] ANames = new string[NewData.PartCount];
            for (int i = 0; i < NewData.PartCount; i++)
                ANames[i] = NewData.Parts[i].Name;

            PartsToAdd.Clear();

            ChunkPicker Picker = new ChunkPicker(ANames, "Select parts to import", true);
            if (Picker.ShowDialog() == DialogResult.OK)
            {
                for (int i = 0; i < Picker.SelectedIndices.Count; i++)
                {
                    PartsToAdd.Add(NewData.Parts[Picker.SelectedIndices[i]]);
                }
            }
            else
                return;

            ExistingBones.Clear();

            for (int i = 0; i < model.BoneCount; i++)
                ExistingBones.Add(model.Bones[i].GetPath());

            foreach (GmoTreeBone bone in NewData.Bones)
                CreateBone(bone);

            PartsToAdd.Clear();
            ExistingBones.Clear();
            ReloadTree();
        }
        public static void RemovePart_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreePart part)
            {
                foreach (GmoTreeBone DrawBone in model.Bones.FindAll(x => x.DrawParts.Contains(part)))
                {
                    DrawBone.DrawParts.Remove(part);
                }
                model.Parts.Remove(part);
                ReloadTree();
            }
        }
        public static void RemoveAllParts_Click(object? sender, EventArgs e)
        {
            model.Parts.Clear();
            foreach (GmoTreeBone bone in model.Bones)
            {
                bone.DrawParts.Clear();
            }
            ReloadTree();
        }
        public static void MaterialsAdd_Click(object? sender, EventArgs e)
        {
            StringInput input = new("Name Input", "Enter the name of a new material.");
            if (input.ShowDialog() == DialogResult.OK)
            {
                GmoTreeMaterial NewMat = new(input.InputString, model);
                model.Materials.Add(NewMat);
                ReloadTree();
            }
        }
        public static void MaterialsImport_Click(object? sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                CheckFileExists = true,
                Title = "Select a file containing materials to add",
                Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(dialog.FileName).ToLower();
                List<GmoTreeMaterial> Materials = new();
                if (ext == ".gms" || ext == ".mds")
                {
                    GmoFile import = GmoFile.ReadFromText(dialog.FileName);
                    GmoModelTree MatTree = new GmoModelTree(import);
                    Materials.AddRange(MatTree.Materials);
                }
                else
                {
                    List<GmoModelTree> MatTrees = ImportGmo(dialog.FileName);
                    for (int i = 0; i < MatTrees.Count; i++)
                        Materials.AddRange(MatTrees[i].Materials);
                }

                List<GmoTreeMaterial> MaterialsToAdd = new();

                if (Materials.Count == 0)
                {
                    MessageWindow window = new("ERROR", "No material data found in gmo file");
                    window.ShowDialog();
                    return;
                }
                else if (Materials.Count == 1)
                {
                    MaterialsToAdd = Materials;
                }
                else
                {
                    string[] MNames = new string[Materials.Count];
                    for (int i = 0; i < Materials.Count; i++)
                        MNames[i] = Materials[i].Name;

                    ChunkPicker Picker = new ChunkPicker(MNames, "Select materials to import", true);
                    if (Picker.ShowDialog() == DialogResult.OK)
                    {
                        for (int i = 0; i < Picker.SelectedIndices.Count; i++)
                        {
                            GmoTreeMaterial NewMat = Materials[Picker.SelectedIndices[i]];
                            MaterialsToAdd.Add(NewMat);
                        }
                    }
                    else
                        return;
                }
                bool Added = false;
                for (int i = 0; i < MaterialsToAdd.Count; i++)
                {
                    GmoTreeMaterial mat = MaterialsToAdd[i];
                    bool cancel = false;
                    for (int j = 0; j < mat.LayerCount; j++)
                    {
                        if (mat.Layers[j].Texture != null)
                        {
                            GmoTreeTexture? NewTex = model.Textures.Find(x => x.Name == mat.Layers[j].Texture.Name);
                            if (NewTex != null)
                                mat.Layers[j].Texture = NewTex;
                            else
                            {
                                YesNoInput input = new("Material import", $"Texture: \"{mat.Layers[j].Texture.Name}\" used by Material: \"{mat.Name}\" was not found in this model, do you wish to assign a different one to it?");
                                if (input.ShowDialog() == DialogResult.Yes)
                                {
                                    string[] Textures = new string[model.TextureCount + 1];
                                    Textures[0] = "unset";
                                    for (int k = 0; k < model.TextureCount; k++)
                                        Textures[k + 1] = model.Textures[k].Name;
                                    ChunkPicker TexPicker = new ChunkPicker(Textures, "Select a texture");
                                    if (TexPicker.ShowDialog() == DialogResult.OK)
                                    {
                                        if (TexPicker.SelectedIndex != 0)
                                            mat.Layers[j].Texture = model.Textures[TexPicker.SelectedIndex - 1];
                                        else
                                            mat.Layers[j].Texture = null;
                                    }
                                }
                                else
                                {
                                    cancel = true;
                                    break;
                                }
                            }
                        }
                    }
                    if (!cancel)
                    {
                        Added = true;
                        mat.Tree = model;
                        model.Materials.Add(mat);
                    }
                }

                if (Added)
                    ReloadTree();
            }
        }
        public static void ExportMaterial_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeMaterial mat)
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Title = "Save your model file",
                    Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms",
                    FileName = mat.Name
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    GmoFile m = new();
                    GmoBinaryChunk NewModel = new(m.FileChunk, GmoChunkType.Model, model.Name);

                    List<GmoTreeTexture> UsedTextures = new();
                    for (int i = 0; i < mat.LayerCount; i++)
                    {
                        if (mat.Layers[i].Texture != null)
                        {
                            if (!UsedTextures.Contains(mat.Layers[i].Texture))
                                UsedTextures.Add(mat.Layers[i].Texture);
                        }
                    }

                    GmoChunk Material = mat.ToGmo(NewModel);

                    List<GmoSetTexture> SetTextures = Material.GatherChildrenOfType(GmoChunkType.SetTexture).Cast<GmoSetTexture>().ToList();

                    for (int i = 0; i < SetTextures.Count; i++)
                    {
                        SetTextures[i].TextureRef.Index = (ushort)UsedTextures.IndexOf(mat.Layers[i].Texture);
                    }
                    NewModel.Children.Add(Material);

                    for (int i = 0; i < UsedTextures.Count; i++)
                    {
                        NewModel.Children.Add(new GmoBinaryChunk(NewModel, GmoChunkType.Texture, UsedTextures[i].Name));
                    }
                    m.FileChunk.Children.Add(NewModel);
                    if (dialog.FilterIndex == 1)
                        m.Save(dialog.FileName);
                    else
                        File.WriteAllText(dialog.FileName, m.SaveAsText());
                }
            }
        }
        public static void MaterialsExportAll_Click(object? sender, EventArgs e)
        {
            if (model.Materials.Count > 0)
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Title = "Save your model file",
                    Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms",
                    FileName = model.Name + "_Materials"
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    GmoFile m = new();
                    GmoBinaryChunk NewModel = new(m.FileChunk, GmoChunkType.Model, model.Name);

                    for (int i = 0; i < model.Textures.Count; i++)
                    {
                        NewModel.Children.Add(new GmoBinaryChunk(NewModel, GmoChunkType.Texture, model.Textures[i].Name));
                    }

                    for (int i = 0; i < model.Materials.Count; i++)
                    {
                        NewModel.Children.Insert(0, model.Materials[i].ToGmo(NewModel));
                    }

                    m.FileChunk.Children.Add(NewModel);
                    if (dialog.FilterIndex == 1)
                        m.Save(dialog.FileName);
                    else
                        File.WriteAllText(dialog.FileName, m.SaveAsText());
                }
            }
        }
        public static void ReplaceMaterial_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeMaterial mat)
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    CheckFileExists = true,
                    Title = "Select a file containing a material",
                    Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms|All files (*.*)|*.*"
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(dialog.FileName).ToLower();
                    List<GmoTreeMaterial> Materials = new();
                    if (ext == ".gms" || ext == ".mds")
                    {
                        GmoFile import = GmoFile.ReadFromText(dialog.FileName);
                        GmoModelTree MatTree = new GmoModelTree(import);
                        Materials.AddRange(MatTree.Materials);
                    }
                    else
                    {
                        List<GmoModelTree> MatTrees = ImportGmo(dialog.FileName);
                        for (int i = 0; i < MatTrees.Count; i++)
                            Materials.AddRange(MatTrees[i].Materials);
                    }

                    GmoTreeMaterial MaterialToAdd;

                    if (Materials.Count == 0)
                    {
                        MessageWindow window = new("ERROR", "No material data found in gmo file");
                        window.ShowDialog();
                        return;
                    }
                    else if (Materials.Count == 1)
                    {
                        MaterialToAdd = Materials[0];
                    }
                    else
                    {
                        string[] MNames = new string[Materials.Count];
                        for (int i = 0; i < Materials.Count; i++) MNames[i] = Materials[i].Name;

                        ChunkPicker Picker = new ChunkPicker(MNames, "Select a material", false);
                        if (Picker.ShowDialog() == DialogResult.OK)
                        {
                            MaterialToAdd = Materials[Picker.SelectedIndex];
                        }
                        else
                            return;
                    }
                    mat.Ambient = MaterialToAdd.Ambient;
                    mat.Diffuse = MaterialToAdd.Diffuse;
                    mat.Specular = MaterialToAdd.Specular;
                    mat.Emission = MaterialToAdd.Emission;
                    mat.BlindData = MaterialToAdd.BlindData;
                    mat.Bump = MaterialToAdd.Bump;
                    mat.Reflection = MaterialToAdd.Reflection;
                    mat.Refraction = MaterialToAdd.Refraction;
                    mat.RenderStates = MaterialToAdd.RenderStates;
                    mat.BlindData = MaterialToAdd.BlindData;
                    if (MaterialToAdd.LayerCount > 0 && mat.LayerCount < MaterialToAdd.LayerCount)
                    {
                        int diff = MaterialToAdd.LayerCount - mat.LayerCount;
                        for (int i = 0; i < diff; i++)
                        {
                            mat.Layers.Add(new(MaterialToAdd.Layers[mat.LayerCount - 1 + i].Name, model));
                        }
                    }
                    for (int i = 0; i < MaterialToAdd.LayerCount; i++)
                    {
                        mat.Layers[i].BlendFunction = MaterialToAdd.Layers[i].BlendFunction;
                        mat.Layers[i].MapFactor = MaterialToAdd.Layers[i].MapFactor;
                        mat.Layers[i].MapType = MaterialToAdd.Layers[i].MapType;
                        mat.Layers[i].TexMatrix = MaterialToAdd.Layers[i].TexMatrix;
                        mat.Layers[i].TextureCrop = MaterialToAdd.Layers[i].TextureCrop;
                        mat.Layers[i].TextureFilter = MaterialToAdd.Layers[i].TextureFilter;
                        mat.Layers[i].TextureFunction = MaterialToAdd.Layers[i].TextureFunction;
                        mat.Layers[i].TextureGen = MaterialToAdd.Layers[i].TextureGen;
                        mat.Layers[i].TextureWrap = MaterialToAdd.Layers[i].TextureWrap;
                    }
                    ReloadTree();
                }
            }
        }
        public static void ReplaceAllMaterials_Click(object? sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                CheckFileExists = true,
                Title = "Select a file containing a material",
                Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(dialog.FileName).ToLower();
                List<GmoTreeMaterial> Materials = new();
                if (ext == ".gms" || ext == ".mds")
                {
                    GmoFile import = GmoFile.ReadFromText(dialog.FileName);
                    GmoModelTree MatTree = new GmoModelTree(import);
                    Materials.AddRange(MatTree.Materials);
                }
                else
                {
                    List<GmoModelTree> MatTrees = ImportGmo(dialog.FileName);
                    for (int i = 0; i < MatTrees.Count; i++)
                        Materials.AddRange(MatTrees[i].Materials);
                }

                GmoTreeMaterial MaterialToAdd;

                if (Materials.Count == 0)
                {
                    MessageWindow window = new("ERROR", "No material data found in gmo file");
                    window.ShowDialog();
                    return;
                }
                else if (Materials.Count == 1)
                {
                    MaterialToAdd = Materials[0];
                }
                else
                {
                    string[] MNames = new string[Materials.Count];
                    for (int i = 0; i < Materials.Count; i++) MNames[i] = Materials[i].Name;

                    ChunkPicker Picker = new ChunkPicker(MNames, "Select a material", false);
                    if (Picker.ShowDialog() == DialogResult.OK)
                    {
                        MaterialToAdd = Materials[Picker.SelectedIndex];
                    }
                    else
                        return;
                }
                for (int i = 0; i < model.Materials.Count;i++)
                {
                    model.Materials[i].Ambient = MaterialToAdd.Ambient;
                    model.Materials[i].Diffuse = MaterialToAdd.Diffuse;
                    model.Materials[i].Specular = MaterialToAdd.Specular;
                    model.Materials[i].Emission = MaterialToAdd.Emission;
                    model.Materials[i].BlindData = MaterialToAdd.BlindData;
                    model.Materials[i].Bump = MaterialToAdd.Bump;
                    model.Materials[i].Reflection = MaterialToAdd.Reflection;
                    model.Materials[i].Refraction = MaterialToAdd.Refraction;
                    model.Materials[i].RenderStates = MaterialToAdd.RenderStates;
                    model.Materials[i].BlindData = MaterialToAdd.BlindData;
                    if (MaterialToAdd.LayerCount > 0 && model.Materials[i].LayerCount < MaterialToAdd.LayerCount)
                    {
                        int diff = MaterialToAdd.LayerCount - model.Materials[i].LayerCount;
                        for (int j = 0; j < diff; i++)
                        {
                            model.Materials[i].Layers.Add(new(MaterialToAdd.Layers[model.Materials[i].LayerCount - 1 + j].Name, model));
                        }
                    }
                    for (int j = 0; j < MaterialToAdd.LayerCount; j++)
                    {
                        model.Materials[i].Layers[j].BlendFunction = MaterialToAdd.Layers[j].BlendFunction;
                        model.Materials[i].Layers[j].MapFactor = MaterialToAdd.Layers[j].MapFactor;
                        model.Materials[i].Layers[j].MapType = MaterialToAdd.Layers[j].MapType;
                        model.Materials[i].Layers[j].TexMatrix = MaterialToAdd.Layers[j].TexMatrix;
                        model.Materials[i].Layers[j].TextureCrop = MaterialToAdd.Layers[j].TextureCrop;
                        model.Materials[i].Layers[j].TextureFilter = MaterialToAdd.Layers[j].TextureFilter;
                        model.Materials[i].Layers[j].TextureFunction = MaterialToAdd.Layers[j].TextureFunction;
                        model.Materials[i].Layers[j].TextureGen = MaterialToAdd.Layers[j].TextureGen;
                        model.Materials[i].Layers[j].TextureWrap = MaterialToAdd.Layers[j].TextureWrap;
                    }
                }
                ReloadTree();
            }
        }
        public static void RemoveMaterial_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeMaterial material)
            {
                List<GmoTreeMesh> Meshes = new();

                for (int i = 0; i < model.PartCount; i++)
                {
                    for (int j = 0; j < model.Parts[i].Meshes.Count; j++)
                    {
                        if (model.Parts[i].Meshes[j].Material == material)
                            Meshes.Add(model.Parts[i].Meshes[j]);
                    }
                }

                if (Meshes.Count == 0)
                {
                    model.Materials.Remove(material);
                    ReloadTree();
                }
                else
                {

                    string Message = Meshes.Count == 1
                        ? $"Mesh: \"{Meshes[0].Name}\" uses this material, do you still wish to remove it?"
                        : $"There are {Meshes.Count} meshes that use this material, do you still wish to remove it?";
                    string Window = Meshes.Count == 1
                        ? $"Select a material to assign to \"{Meshes[0].Name}\""
                        : "Select a material to assign to those meshes";

                    YesNoInput input = new("Material Removal", Message);
                    if (input.ShowDialog() == DialogResult.Yes)
                    {
                        model.Materials.Remove(material);
                        string[] Materials = new string[model.MaterialCount + 1];
                        Materials[0] = "unset";
                        for (int i = 0; i < model.MaterialCount; i++)
                            Materials[i + 1] = model.Materials[i].Name;
                        ChunkPicker Picker = new ChunkPicker(Materials, Window);
                        if (Picker.ShowDialog() == DialogResult.OK)
                        {
                            for (int i = 0; i < Meshes.Count; i++)
                            {
                                if (Picker.SelectedIndex != 0)
                                    Meshes[i].Material = model.Materials[Picker.SelectedIndex - 1];
                                else
                                    Meshes[i].Material = null;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < Meshes.Count; i++)
                                Meshes[i].Material = null;
                        }
                        ReloadTree();
                    }

                }
            }
        }
        public static void RemoveAllMaterials_Click(object? sender, EventArgs e)
        {
            model.Materials.Clear();
            foreach (GmoTreePart part in model.Parts)
                foreach (GmoTreeMesh mesh in part.Meshes)
                    mesh.Material = null;
            
            ReloadTree();
        }
        public static void TexturesAdd_Click(object? sender, EventArgs e)
        {
            bool Convert = true;
            if (config.ConvertTextures == Config.YesNoAsk.No)
                Convert = false;
            else if (config.ConvertTextures == Config.YesNoAsk.Ask)
            {
                YesNoInput input = new("Selection", "Should the textures be converted to a supported format?");
                if (input.ShowDialog() == DialogResult.No)
                    Convert = false;
            }

            if (Convert)
            {
                DropDownInput format = new("Select Format", "Select the format your textures should be converted to", new object[]
                {
                    "TIM2",
                    "GIM",
                    "BMP",
                });
                if (format.ShowDialog() == DialogResult.OK)
                {
                    OpenFileDialog dialog = new OpenFileDialog
                    {
                        Title = "Import your textures",
                        Filter = "Bitmap (*.png;*.jpg;*.jpeg;*.gif;*.bmp;*.ico;*.tif;*.tiff)|*.png;*.jpg;*.jpeg;*.gif;*.bmp;*.ico;*.tif;*.tiff;|Tga (*.tga)|*.tga;|Tim2 (*.tm2)|*.tm2;|Gim (*.gim)|*.gim;",
                        Multiselect = true,
                    };
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        for (int i = 0; i < dialog.FileNames.Length; i++)
                        {
                            string se2 = Path.GetExtension(dialog.FileNames[i])[1..].ToLower();
                            if (!Enum.TryParse(se2, out ImgType OExt))
                                OExt = ImgType.png;
                            Bitmap Texture = ImportBitmap(dialog.FileNames[i], OExt);
                            GmoTreeTexture tex = new GmoTreeTexture(Path.GetFileNameWithoutExtension(dialog.FileNames[i]));

                            switch (format.SelectedIndex)
                            {
                                case 0:
                                    {
                                        if (config.KeepOriginalExtensionAfterConverting)
                                            tex.FileName = Path.GetFileName(dialog.FileNames[i]);
                                        else
                                            tex.FileName = Path.GetFileNameWithoutExtension(dialog.FileNames[i]) + ".tm2";
                                        tex.FileImage = new(null, Tim2FromBitmap(Texture).Save());
                                        break;
                                    }
                                case 1:
                                    {
                                        if (config.KeepOriginalExtensionAfterConverting)
                                            tex.FileName = Path.GetFileName(dialog.FileNames[i]);
                                        else
                                            tex.FileName = Path.GetFileNameWithoutExtension(dialog.FileNames[i]) + ".gim";
                                        tex.FileImage = new(null, GimFromBitmap(Texture).Save());
                                        break;
                                    }
                                case 2:
                                    {
                                        if (config.KeepOriginalExtensionAfterConverting)
                                            tex.FileName = Path.GetFileName(dialog.FileNames[i]);
                                        else
                                            tex.FileName = Path.GetFileNameWithoutExtension(dialog.FileNames[i]) + ".bmp";
                                        MemoryStream ms = new();
                                        Texture.Save(ms, ImageFormat.Bmp);
                                        tex.FileImage = new(null, ms.ToArray());
                                        break;
                                    }
                            }
                            tex.CheckFormat();
                            model.Textures.Add(tex);
                        }
                        ReloadTree();
                    }
                }
            }
            else
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    Title = "Select your texture files",
                    Filter = "raw data|*.*;",
                    Multiselect = true,
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    for (int i = 0; i < dialog.FileNames.Length; i++)
                    {
                        byte[] TextureData = File.ReadAllBytes(dialog.FileNames[i]);
                        GmoTreeTexture tex = new(Path.GetFileNameWithoutExtension(dialog.FileNames[i]));
                        tex.FileImage = new(null, TextureData);
                        tex.FileName = Path.GetFileName(dialog.FileNames[i]);
                        tex.CheckFormat();
                        model.Textures.Add(tex);
                    }
                    ReloadTree();

                }
            }
        }
        public static void TexturesExportAll_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Text == "Textures" && SelectedNode?.Parent.Tag.GetType() == typeof(GmoModelTree) && SelectedNode?.Nodes.Count > 0)
            {
                DropDownInput formatDialog = new("Select Format", "Select the format to export as", new object[]
                    {
                        "Original Format",
                        "PNG",
                        "TIM2",
                        "GIM",
                        "TMX",
                        "JPG",
                        "BMP",
                        "GIF",
                        "TIFF",
                        "TGA",
                    });
                if (formatDialog.ShowDialog() == DialogResult.OK)
                {
                    FolderBrowserDialog dialog = new();
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        if (formatDialog.SelectedIndex == 0)
                        {
                            for (int i = 0; i < SelectedNode.Nodes.Count; i++)
                            {
                                GmoTreeTexture tex = (GmoTreeTexture)SelectedNode.Nodes[i].Tag;
                                string FileName = tex.Name;
                                if (tex.FileName != null)
                                    FileName = Path.GetFileName(tex.FileName);
                                if (tex.FileImage != null)
                                    File.WriteAllBytes(Path.Combine(dialog.SelectedPath, FileName), tex.FileImage.Data);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < SelectedNode.Nodes.Count; i++)
                            {
                                GmoTreeTexture tex = (GmoTreeTexture)SelectedNode.Nodes[i].Tag;
                                string FileName = tex.Name;
                                if (tex.FileName != null)
                                    FileName = Path.GetFileNameWithoutExtension(tex.FileName);
                                ImgType Format = (ImgType)(formatDialog.SelectedIndex - 1);
                                FileName += $".{Format}";
                                if (tex.Texture != null)
                                    ExportBitmap(Path.Combine(dialog.SelectedPath, FileName), tex.Texture, Format);
                            }
                        }
                    }
                }

            }
        }
        public static void ExportTexture_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeTexture tex && tex.FileImage != null)
            {
                string filename = tex.Name;
                if (tex.Texture != null)
                {
                    if (tex.FileName != null)
                        filename = Path.GetFileNameWithoutExtension(tex.FileName);
                    SaveFileDialog dialog = new SaveFileDialog
                    {
                        Title = "Export your texture",
                        Filter = "Bitmap (*.png;*.jpg;*.jpeg;*.gif;*.bmp;*.ico;*.tif;*.tiff;)|*.png;*.jpg;*.jpeg;*.gif;*.bmp;*.ico;*.tif;*.tiff|Tga (*.tga)|*.tga;|Tim2 (*.tm2)|*.tm2;|Gim (*.gim)|*.gim;",
                        FileName = filename
                    };
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        string se2 = Path.GetExtension(dialog.FileName)[1..].ToLower();
                        if (!Enum.TryParse(se2, out ImgType OExt))
                            OExt = ImgType.png;
                        ExportBitmap(dialog.FileName, tex.Texture, OExt);
                    }
                }
                else
                {
                    if (tex.FileName != null)
                        filename = tex.FileName;
                    SaveFileDialog dialog = new SaveFileDialog
                    {
                        Title = "Export your texture",
                        Filter = "raw data|*.*;",
                        FileName = filename
                    };
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllBytes(dialog.FileName, tex.FileImage.Data);
                    }
                }
            }
        }
        public static void RemoveTexture_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeTexture tex)
            {
                List<GmoTreeLayer> layers = new();
                string parentName = String.Empty;

                for (int i = 0; i < model.MaterialCount; i++)
                {
                    for (int j = 0; j < model.Materials[i].LayerCount; j++)
                    {
                        if (model.Materials[i].Layers[j].Texture == tex)
                        {
                            layers.Add(model.Materials[i].Layers[j]);
                            parentName = model.Materials[i].Name;
                        }
                    }
                }

                if (layers.Count == 0)
                {
                    model.Textures.Remove(tex);
                    ReloadTree();
                }
                else
                {
                    string Message = layers.Count == 1
                        ? $"Material: \"{parentName}\" uses this texture, do you still wish to remove it?"
                        : $"There are {layers.Count} layers that use this texture, do you still wish to remove it?";
                    string Window = layers.Count == 1
                            ? $"Select a texture to assign to \"{parentName}\""
                            : "Select a texture to assign to those layers";
                    YesNoInput input = new("Texture Removal", Message);
                    if (input.ShowDialog() == DialogResult.Yes)
                    {
                        model.Textures.Remove(tex);
                        string[] Textures = new string[model.TextureCount + 1];
                        Textures[0] = "unset";
                        for (int i = 0; i < model.TextureCount; i++)
                            Textures[i + 1] = model.Textures[i].Name;
                        ChunkPicker Picker = new ChunkPicker(Textures, Window);
                        if (Picker.ShowDialog() == DialogResult.OK)
                        {
                            for (int i = 0; i < layers.Count; i++)
                            {
                                if (Picker.SelectedIndex != 0)
                                    layers[i].Texture = model.Textures[Picker.SelectedIndex - 1];
                                else
                                    layers[i].Texture = null;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < layers.Count; i++)
                                layers[i].Texture = null;
                        }

                        ReloadTree();
                    }
                }
            }
        }
        public static void ReplaceTexture_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeTexture tex)
            {
                bool Convert = true;
                if (config.ConvertTextures == Config.YesNoAsk.No)
                    Convert = false;
                else if (config.ConvertTextures == Config.YesNoAsk.Ask)
                {
                    YesNoInput input = new("Selection", "Should the textures be converted to a supported format?");
                    if (input.ShowDialog() == DialogResult.No)
                        Convert = false;
                }
                if (Convert)
                {
                    DropDownInput format = new("Select Format", "Select the format your texture should be converted to", new object[]
                    {
                        "TIM2",
                        "GIM",
                        "BMP",
                    });
                    if (format.ShowDialog() == DialogResult.OK)
                    {
                        OpenFileDialog dialog = new OpenFileDialog
                        {
                            Title = "Import your texture",
                            Filter = "Bitmap (*.png;*.jpg;*.jpeg;*.gif;*.bmp;*.tiff;*.tif)|*.png;*.jpg;*.gif;*.bmp;*.ico;*.tif;*.tiff|Tga (*.tga)|*.tga;|Tim2 (*.tm2)|*.tm2;|Gim (*.gim)|*.gim;",
                            Multiselect = false,
                        };
                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            string se2 = Path.GetExtension(dialog.FileName)[1..].ToLower();
                            if (!Enum.TryParse(se2, out ImgType OExt))
                                OExt = ImgType.png;
                            try
                            {
                                Bitmap Texture = ImportBitmap(dialog.FileName, OExt);
                                switch (format.SelectedIndex)
                                {
                                    case 0:
                                        {
                                            tex.FileImage = new(null, Tim2FromBitmap(Texture).Save());
                                            break;
                                        }
                                    case 1:
                                        {
                                            tex.FileImage = new(null, GimFromBitmap(Texture).Save());
                                            break;
                                        }
                                    case 2:
                                        {
                                            MemoryStream ms = new();
                                            Texture.Save(ms, ImageFormat.Bmp);
                                            tex.FileImage = new(null, ms.ToArray());
                                            break;
                                        }
                                }
                                tex.CheckFormat();
                                model.Textures[model.Textures.IndexOf((GmoTreeTexture)SelectedNode.Tag)] = tex;

                                ReloadTree();
                            }
                            catch
                            {
                                
                            }

                        }
                    }
                }
                else
                {
                    OpenFileDialog dialog = new OpenFileDialog
                    {
                        Title = "Select your texture file",
                        Filter = "raw data|*.*;",
                        Multiselect = false
                    };
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        byte[] TextureData = File.ReadAllBytes(dialog.FileName);
                        tex.FileImage = new(null, TextureData);
                        tex.CheckFormat();
                        model.Textures[model.Textures.IndexOf((GmoTreeTexture)SelectedNode.Tag)] = tex;
                        ReloadTree();
                    }
                }
            }
        }
        public static void RemoveAllTextures_Click(object? sender, EventArgs e)
        {
            model.Textures.Clear();
            foreach (GmoTreeMaterial material in model.Materials)
                foreach (GmoTreeLayer layer in material.Layers)
                    layer.Texture = null;

            ReloadTree();
        }
        public static void MotionsAdd_Click(object? sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                CheckFileExists = true,
                Multiselect = true,
                Title = "Select a file containing animation to open",
                Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms|Fbx file (*.fbx)|*.fbx|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                List<GmoModelTree> MotionTrees = new();
                for (int i = 0; i < dialog.FileNames.Length; i++)
                {
                    if (Path.GetExtension(dialog.FileNames[i]).ToUpper() == ".GMS" || Path.GetExtension(dialog.FileNames[i]).ToUpper() == ".MDS")
                    {
                        GmoFile gmsFile = GmoFile.ReadFromText(dialog.FileNames[i]);
                        MotionTrees.Add(new GmoModelTree(gmsFile));
                    }
                    else if (Path.GetExtension(dialog.FileNames[i]).ToUpper() == ".FBX")
                    {
                        GmoModelTree? import = ConvertToGmo(dialog.FileNames[i]);
                        if (import != null)
                            MotionTrees.Add(import);
                    }
                    else
                    {
                        MotionTrees.AddRange(ImportGmo(dialog.FileNames[i]));
                    }
                }
                if (MotionTrees.Count == 0)
                {
                    string Error = dialog.FilterIndex == 3 ? "Error while converting motion data" : "Error while importing gmo motion data";
                    MessageWindow window = new("ERROR", Error);
                    window.ShowDialog();
                    return;
                }
                List<GmoTreeMotion> Motions = new();
                for (int i = 0; i < MotionTrees.Count; i++)
                {
                    for (int j = 0; j < MotionTrees[i].Motions.Count; j++)
                    {
                        GmoTreeMotion Motion = new(MotionTrees[i].Motions[j].Name, model);
                        Motion.FrameLoop = MotionTrees[i].Motions[j].FrameLoop;
                        Motion.FrameRate = MotionTrees[i].Motions[j].FrameRate;
                        for (int k = 0; k < MotionTrees[i].Motions[j].AnimationCount; k++)
                        {
                            GmoTreeAnimation a = MotionTrees[i].Motions[j].Animations[k];
                            GmoTreeAnimation Animation = new(a.Name, model);
                            Animation.FCurveType = a.FCurveType;
                            Animation.AnimationType = a.AnimationType;
                            Animation.KeyFrames = a.KeyFrames;
                            if (a.Bone != null)
                            {
                                GmoTreeBone? Bone = model.Bones.Find(x => x.Name == a.Bone.Name);
                                if (Bone != null)
                                {
                                    Animation.Bone = Bone;
                                }
                            }
                            else if (Animation.Material != null)
                            {
                                GmoTreeMaterial? Material = model.Materials.Find(x => x.Name == a.Material.Name);
                                if (Material != null)
                                {
                                    Animation.Material = Material;
                                }
                            }
                            Motion.Animations.Add(Animation);
                        }
                        Motions.Add(Motion);
                    }
                }
                if (Motions.Count == 0)
                {
                    MessageWindow window = new("ERROR", "No motion data found");
                    window.ShowDialog();
                }
                else if (Motions.Count == 1)
                {
                    model.Motions.Add(Motions[0]);
                    ReloadTree();
                }
                else
                {
                    string[] MNames = new string[Motions.Count];
                    for (int i = 0; i < Motions.Count; i++) MNames[i] = Motions[i].Name;

                    ChunkPicker Picker = new ChunkPicker(MNames, "Select motions to import", true);
                    if (Picker.ShowDialog() == DialogResult.OK)
                    {
                        for (int i = 0; i < Picker.SelectedIndices.Count; i++)
                        {
                            model.Motions.Add(Motions[Picker.SelectedIndices[i]]);
                        }
                        ReloadTree();
                    }
                }
            }
        }
        public static void RemoveMotion_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeMotion motion)
            {
                model.Motions.Remove(motion);
                ReloadTree();
            }
        }
        public static void ReplaceMotion_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeMotion motion)
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    CheckFileExists = true,
                    Multiselect = false,
                    Title = "Select a file containing animation to open",
                    Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms|Fbx file (*.fbx)|*.fbx|All files (*.*)|*.*"
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    List<GmoModelTree> MotionTrees = new();
                    if (Path.GetExtension(dialog.FileName).ToUpper() == ".GMS" || Path.GetExtension(dialog.FileName).ToUpper() == ".MDS")
                    {
                        GmoFile gmsFile = GmoFile.ReadFromText(dialog.FileName);
                        MotionTrees.Add(new GmoModelTree(gmsFile));
                    }
                    else if (Path.GetExtension(dialog.FileName).ToUpper() == ".FBX")
                    {
                        GmoModelTree? import = ConvertToGmo(dialog.FileName);
                        if (import != null)
                            MotionTrees.Add(import);
                    }
                    else
                    {
                        MotionTrees.AddRange(ImportGmo(dialog.FileName));
                    }
                    if (MotionTrees.Count == 0)
                    {
                        string Error = dialog.FilterIndex == 1 ? "Error while converting motion data" : "Error while importing gmo motion data";
                        MessageWindow window = new("ERROR", Error);
                        window.ShowDialog();
                        return;
                    }
                    List<GmoTreeMotion> Motions = new();
                    for (int i = 0; i < MotionTrees.Count; i++)
                    {
                        for (int j = 0; j < MotionTrees[i].Motions.Count; j++)
                        {
                            GmoTreeMotion Motion = new(MotionTrees[i].Motions[j].Name, model);
                            Motion.FrameLoop = MotionTrees[i].Motions[j].FrameLoop;
                            Motion.FrameRate = MotionTrees[i].Motions[j].FrameRate;
                            for (int k = 0; k < MotionTrees[i].Motions[j].AnimationCount; k++)
                            {
                                GmoTreeAnimation a = MotionTrees[i].Motions[j].Animations[k];
                                GmoTreeAnimation Animation = new(a.Name, model);
                                Animation.FCurveType = a.FCurveType;
                                Animation.AnimationType = a.AnimationType;
                                Animation.KeyFrames = a.KeyFrames;
                                if (a.Bone != null)
                                {
                                    GmoTreeBone? Bone = model.Bones.Find(x => x.Name == a.Bone.Name);
                                    if (Bone != null)
                                    {
                                        Animation.Bone = Bone;
                                    }
                                }
                                else if (Animation.Material != null)
                                {
                                    GmoTreeMaterial? Material = model.Materials.Find(x => x.Name == a.Material.Name);
                                    if (Material != null)
                                    {
                                        Animation.Material = Material;
                                    }
                                }
                                Motion.Animations.Add(Animation);
                            }
                            Motions.Add(Motion);
                        }
                    }
                    if (Motions.Count == 0)
                    {
                        MessageWindow window = new("ERROR", "No motion data found");
                        window.ShowDialog();
                    }
                    if (Motions.Count == 1)
                    {
                        model.Motions[model.Motions.IndexOf(motion)] = Motions[0];
                        ReloadTree();
                    }
                    else
                    {
                        string[] MNames = new string[Motions.Count];
                        for (int i = 0; i < Motions.Count; i++) MNames[i] = Motions[i].Name;

                        ChunkPicker Picker = new ChunkPicker(MNames, "Select motions to import");
                        if (Picker.ShowDialog() == DialogResult.OK)
                        {
                            model.Motions[model.Motions.IndexOf(motion)] = Motions[Picker.SelectedIndex];
                            ReloadTree();
                        }
                    }

                }
            }
        }
        public static void RemoveAllMotions_Click(object? sender, EventArgs e)
        {
            model.Motions.Clear();

            ReloadTree();
        }
        public static void EditRenderStates_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeMaterial mat)
            {
                RenderStateEditor rs = new(mat.RenderStates);
                rs.ShowDialog();
                mat.RenderStates = rs.OutputStates;
                ReloadTree();
            }

        }
        public static void AddLayer_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeMaterial mat)
            {
                StringInput input = new("Name Input", "Enter the name of a new layer.");
                if (input.ShowDialog() == DialogResult.OK)
                {
                    GmoTreeLayer NewLayer = new(input.InputString, model);
                    mat.Layers.Add(NewLayer);
                    ReloadTree(AddedName:input.InputString);
                }
            }

        }
        public static void SetTexture_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeLayer layer)
            {
                string[] Textures = new string[model.TextureCount + 1];
                Textures[0] = "unset";
                for (int i = 0; i < model.TextureCount; i++)
                    Textures[i + 1] = model.Textures[i].Name;
                int UsedIndex = model.Textures.IndexOf(layer.Texture) + 1;
                ChunkPicker Picker = new ChunkPicker(Textures, "Select a texture", selectedIndex: UsedIndex);
                if (Picker.ShowDialog() == DialogResult.OK)
                {
                    if (Picker.SelectedIndex != 0)
                        layer.Texture = model.Textures[Picker.SelectedIndex - 1];
                    else
                        layer.Texture = null;
                    ReloadTree();
                }
            }
        }
        public static void RemoveLayer_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeLayer layer)
            {
                GmoTreeMaterial mat = (GmoTreeMaterial)SelectedNode.Parent.Tag;
                mat.Layers.Remove(layer);
                ReloadTree();
            }
        }
        public static void RemoveAnimation_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeAnimation animation)
            {
                GmoTreeMotion motion = (GmoTreeMotion)SelectedNode.Parent.Tag;
                motion.Animations.Remove(animation);
                ReloadTree();
            }
        }
        public static void SetMaterial_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeMesh mesh)
            {
                string[] Materials = new string[model.MaterialCount + 1];
                Materials[0] = "unset";
                for (int i = 0; i < model.MaterialCount; i++)
                    Materials[i + 1] = model.Materials[i].Name;
                int UsedIndex = model.Materials.IndexOf(mesh.Material) + 1;
                ChunkPicker Picker = new ChunkPicker(Materials, "Select a material", selectedIndex: UsedIndex);
                if (Picker.ShowDialog() == DialogResult.OK)
                {
                    if (Picker.SelectedIndex != 0)
                        mesh.Material = model.Materials[Picker.SelectedIndex - 1];
                    else
                        mesh.Material = null;
                    ReloadTree();
                }
            }
        }
        public static void EditPartsVColors(object? sender, EventArgs e)
        {
            Color VColor = Color.White;
            List<Color> VColors = new List<Color>();
            for (int p = 0; p < model.Parts.Count; p++)
            {
                for (int i = 0; i < model.Parts[p].ArraysCount; i++)
                {
                    GmoTreeArrays arrays = model.Parts[p].Arrays[i];
                    if (arrays.HasColors)
                    {
                        var colorCounts = arrays.arrays.Vertices.GroupBy(x => x.Color)
                             .Select(group => new { Color = group.Key, Count = group.Count() })
                             .OrderByDescending(group => group.Count);

                        VColors.Add(colorCounts.First().Color);
                    }
                }
            }
            bool Enabled = true;
            if (VColors.Count == 0)
                Enabled = false;
            else
            {
                var colorCounts = VColors.GroupBy(c => c)
                    .Select(group => new { Color = group.Key, Count = group.Count() })
                    .OrderByDescending(group => group.Count);

                VColor = colorCounts.First().Color;
            }
            VertexColorEditor ColorEditor = new(Enabled, VColor);
            if (ColorEditor.ShowDialog() == DialogResult.OK)
            {
                for (int p = 0; p < model.Parts.Count; p++)
                {
                    for (int i = 0; i < model.Parts[p].ArraysCount; i++)
                    {
                        GmoTreeArrays arrays = model.Parts[p].Arrays[i];
                        if (ColorEditor.Enabled)
                        {
                            arrays.arrays.Format |= GmoArrayFormat.COLOR_PF8888;
                            for (int j = 0; j < arrays.VertexCount; j++)
                            {
                                GmoVertex v = arrays.arrays.Vertices[j];
                                v.Color = ColorEditor.VertexColor;
                                arrays.arrays.Vertices[j] = v;
                            }
                        }
                        else
                            arrays.arrays.Format &= ~GmoArrayFormat.COLOR_PF8888;
                    }
                }
                ReloadTree();
            }
        }
        public static void EditPartVColors(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreePart part)
            {
                Color VColor = Color.White;
                List<Color> VColors = new List<Color>();
                for (int i = 0; i < part.ArraysCount; i++)
                {
                    GmoTreeArrays arrays = part.Arrays[i];
                    if (arrays.HasColors)
                    {
                        var colorCounts = arrays.arrays.Vertices.GroupBy(x => x.Color)
                                .Select(group => new { Color = group.Key, Count = group.Count() })
                                .OrderByDescending(group => group.Count);

                        VColors.Add(colorCounts.First().Color);
                    }
                }
                bool Enabled = true;
                if (VColors.Count == 0)
                    Enabled = false;
                else
                {
                    var colorCounts = VColors.GroupBy(c => c)
                        .Select(group => new { Color = group.Key, Count = group.Count() })
                        .OrderByDescending(group => group.Count);

                    VColor = colorCounts.First().Color;
                }

                VertexColorEditor ColorEditor = new(Enabled, VColor);
                if (ColorEditor.ShowDialog() == DialogResult.OK)
                {
                    for (int i = 0; i < part.ArraysCount; i++)
                    {
                        GmoTreeArrays arrays = part.Arrays[i];

                        if (ColorEditor.Enabled)
                        {
                            arrays.arrays.Format |= GmoArrayFormat.COLOR_PF8888;
                            for (int j = 0; j < arrays.VertexCount; j++)
                            {
                                GmoVertex v = arrays.arrays.Vertices[j];
                                v.Color = ColorEditor.VertexColor;
                                arrays.arrays.Vertices[j] = v;
                            }
                        }
                        else
                            arrays.arrays.Format &= ~GmoArrayFormat.COLOR_PF8888;
                    }
                    ReloadTree();
                }
            }
        }
        public static void EditArraysVColors(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag is GmoTreeArrays arrays)
            {
                Color VColor = Color.White;
                if (arrays.HasColors)
                {
                    var colorCounts = arrays.arrays.Vertices.GroupBy(x => x.Color)
                            .Select(group => new { Color = group.Key, Count = group.Count() })
                            .OrderByDescending(group => group.Count);

                    VColor = colorCounts.First().Color;
                }
                VertexColorEditor ColorEditor = new(arrays.HasColors, VColor);
                if (ColorEditor.ShowDialog() == DialogResult.OK)
                {
                    if (ColorEditor.Enabled)
                    {
                        arrays.arrays.Format |= GmoArrayFormat.COLOR_PF8888;
                        for (int i = 0; i < arrays.VertexCount; i++)
                        {
                            GmoVertex v = arrays.arrays.Vertices[i];
                            v.Color = ColorEditor.VertexColor;
                            arrays.arrays.Vertices[i] = v;
                        }
                    }
                    else
                        arrays.arrays.Format &= ~GmoArrayFormat.COLOR_PF8888;
                    ReloadTree();
                }
            }
        }
        public static void MoveUp_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag != null)
            {
                if (SelectedNode.Tag is GmoTreePart p)
                    MoveUp(model.Parts, model.Parts.IndexOf(p));
                else if (SelectedNode.Tag is GmoTreeMaterial m)
                    MoveUp(model.Materials, model.Materials.IndexOf(m));
                else if (SelectedNode.Tag is GmoTreeLayer l)
                {
                    GmoTreeMaterial material = (GmoTreeMaterial)SelectedNode.Parent.Tag;
                    MoveUp(material.Layers, material.Layers.IndexOf(l));
                }
                else if (SelectedNode.Tag is GmoTreeTexture t)
                    MoveUp(model.Textures, model.Textures.IndexOf(t));
                else if (SelectedNode.Tag is GmoTreeMotion mot)
                    MoveUp(model.Motions, model.Motions.IndexOf(mot));
                else if (SelectedNode.Tag is GmoTreeAnimation a)
                {
                    GmoTreeMotion motion = (GmoTreeMotion)SelectedNode.Parent.Tag;
                    MoveUp(motion.Animations, motion.Animations.IndexOf(a));
                }
            }
        }
        public static void MoveDown_Click(object? sender, EventArgs e)
        {
            if (SelectedNode?.Tag != null)
            {
                if (SelectedNode.Tag is GmoTreePart p)
                    MoveDown(model.Parts, model.Parts.IndexOf(p));
                else if (SelectedNode.Tag is GmoTreeMaterial m)
                    MoveDown(model.Materials, model.Materials.IndexOf(m));
                else if (SelectedNode.Tag is GmoTreeLayer l)
                {
                    GmoTreeMaterial material = (GmoTreeMaterial)SelectedNode.Parent.Tag;
                    MoveDown(material.Layers, material.Layers.IndexOf(l));
                }
                else if (SelectedNode.Tag is GmoTreeTexture t)
                    MoveDown(model.Textures, model.Textures.IndexOf(t));
                else if (SelectedNode.Tag is GmoTreeMotion mot)
                    MoveDown(model.Motions, model.Motions.IndexOf(mot));
                else if (SelectedNode.Tag is GmoTreeAnimation a)
                {
                    GmoTreeMotion motion = (GmoTreeMotion)SelectedNode.Parent.Tag;
                    MoveDown(motion.Animations, motion.Animations.IndexOf(a));
                }
            }
        }
        public static void MoveUp<T>(List<T> list, int index)
        {
            if (index > 0 && index < list.Count)
            {
                T temp = list[index];
                list[index] = list[index-1];
                list[index-1] = temp;
                ReloadTree();
            }
            else if (index == 0 && list.Count > 1)
            {
                T temp = list[0];

                for (int i = 0; i < list.Count-1; i++)
                {
                    list[i] = list[i+1];
                }
                list[^1] = temp;
                ReloadTree();
            }
        }
        public static void MoveDown<T>(List<T> list, int index)
        {
            if (index >= 0 && index < list.Count-1)
            {
                T temp = list[index];
                list[index] = list[index+1];
                list[index+1] = temp;
                ReloadTree();
            }
            else if (index == list.Count-1 && list.Count > 1)
            {
                T temp = list[^1];

                for (int i = list.Count - 1; i > 0; i--)
                {
                    list[i] = list[i - 1];
                }
                list[0] = temp;
                ReloadTree();
            }
        }
#pragma warning restore CS8601 // Possible null reference assignment.
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning restore CS8604 // Possible null reference argument.
    }
}
