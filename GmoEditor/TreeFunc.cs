using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GmoEditor.GmoTree;
using static GmoEditor.GmoTree.GmoModelTree;
using static GmoEditor.MainForm;

namespace GmoEditor
{
    public static class TreeViewUtils
    {
        public static TreeViewState GetExpandedNodes(this TreeView treeView, string NewNodeName = "", string AddedName = "")
        {
            var expandedNodes = new List<string>();
            string EditedNodePath = string.Empty;
            string OldEditedNodePath = string.Empty;
            if (treeView.SelectedNode != null)
            {
                OldEditedNodePath = treeView.SelectedNode.FullPath;
                EditedNodePath = treeView.SelectedNode.FullPath;
                if (!String.IsNullOrEmpty(NewNodeName))
                {
                    if (EditedNodePath.Contains('\\'))
                        EditedNodePath = EditedNodePath[..(EditedNodePath.LastIndexOf("\\") + 1)] + NewNodeName;
                    else
                        EditedNodePath = NewNodeName;
                }
                if (!String.IsNullOrEmpty(AddedName))
                {
                    EditedNodePath += "\\" + AddedName;
                }
                
            }
            foreach (TreeNode node in treeView.Nodes)
            {
                UpdateExpandedNodes(ref expandedNodes, node, OldEditedNodePath, EditedNodePath);
            }

            return new TreeViewState(expandedNodes, treeView.TopNode, EditedNodePath);
        }

        public static void SetExpandedNodes(this TreeView treeView, TreeViewState state)
        {
            treeView.BeginUpdate();

            foreach (TreeNode node in treeView.Nodes)
            {
                if (state.ExpandedNodes != null)
                {
                    foreach (string nodeState in state.ExpandedNodes)
                    {
                        ExpandNode(node, nodeState);
                    }
                }
            }
            if (!String.IsNullOrEmpty(state.TopNodePath))
                treeView.TopNode = FindNodeFromPath(treeView, state.TopNodePath);
            treeView.SelectedNode = FindNodeFromPath(treeView, state.SelectedNodePath);
            treeView.Focus();

            treeView.EndUpdate();
        }

        private static TreeNode? FindNodeFromPath(TreeView treeView, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            var elements = path.Split(treeView.PathSeparator.ToCharArray()).ToList();

            var curNode = treeView.Nodes.FindByText(elements[0]);
            if (curNode == null)
                return null;

            foreach (var element in elements.Skip(1))
            {
                if (curNode != null && curNode.Nodes.FindByText(element) != null)
                    curNode = curNode.Nodes.FindByText(element);
                else
                    break;
            }

            return curNode;
        }

        private static TreeNode? FindByText(this TreeNodeCollection nodeCollection, string text)
        {
            foreach (TreeNode node in nodeCollection)
                if (node.Text == text)
                    return node;
            return null;
        }

        private static void UpdateExpandedNodes(ref List<string> expandedNodes, TreeNode node, string oldPath = "", string newPath = "")
        {
            if (node.IsExpanded)
            {
                if (!String.IsNullOrEmpty(oldPath) && !String.IsNullOrEmpty(newPath))
                    expandedNodes.Add(node.FullPath.Replace(oldPath, newPath));
                else
                    expandedNodes.Add(node.FullPath);
            }
                
            foreach (TreeNode childNode in node.Nodes)
            {
                if (childNode.IsExpanded)
                    UpdateExpandedNodes(ref expandedNodes, childNode, oldPath, newPath);
            }
        }

        private static void ExpandNode(TreeNode node, string nodeFullPath)
        {
            if (node.FullPath == nodeFullPath)
                node.Expand();
            foreach (TreeNode childNode in node.Nodes)
            {
                if (childNode.Nodes.Count > 0)
                    ExpandNode(childNode, nodeFullPath);
            }
        }
    }

    public class TreeViewState
    {
        public TreeViewState(List<string> expandedNodes, TreeNode topNode, string selectedNodePath = "")
        {
            this.ExpandedNodes = expandedNodes;
            this.TopNodePath = topNode?.FullPath;
            this.SelectedNodePath = selectedNodePath;
        }
        public List<string>? ExpandedNodes = null;
        public string? TopNodePath = "";
        public string SelectedNodePath = "";
        
    }
    public class TreeFunc
    {
        public static void StartUpdate(TreeView treeView)
        {
            treeView.BeginUpdate();
            Cursor.Current = Cursors.WaitCursor;
        }
        public static void EndUpdate(TreeView treeView)
        {
            treeView.EndUpdate();
            Cursor.Current = Cursors.Default;
        }
        public static void NewGmo(TreeView MainTreeView)
        {
            GmoModelTree model = new();
            PopulateGmoTree(MainTreeView, model);
        }
        private static TreeNode CreateRenameableNode(GmoRenameableBDNode node)
        {
            TreeNode output = new(node.Name);
            output.Tag = node;
            node.Node = output;
            Type NodeType = node.GetType();
            output.ContextMenuStrip = new ContextMenuStrip();
            output.ContextMenuStrip.Items.Add("Edit BlindData");
            output.ContextMenuStrip.Items[0].Click += EditBlindData_Click;
            if (NodeType == typeof(GmoTreeMaterial))
            {
                output.ContextMenuStrip.Items.Add("Edit RenderStates");
                output.ContextMenuStrip.Items[1].Click += EditRenderStates_Click;
                output.ContextMenuStrip.Items.Add("Add Layer");
                output.ContextMenuStrip.Items[2].Click += AddLayer_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Move Up");
                output.ContextMenuStrip.Items[4].Click += MoveUp_Click;
                output.ContextMenuStrip.Items.Add("Move Down");
                output.ContextMenuStrip.Items[5].Click += MoveDown_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Export");
                output.ContextMenuStrip.Items[7].Click += ExportMaterial_Click;
                output.ContextMenuStrip.Items.Add("Replace");
                output.ContextMenuStrip.Items[8].Click += ReplaceMaterial_Click;
                output.ContextMenuStrip.Items.Add("Remove");
                output.ContextMenuStrip.Items[9].Click += RemoveMaterial_Click;
            }
            else if (NodeType == typeof(GmoTreeBone))
            {
                output.ContextMenuStrip.Items.Add("Set Parent");
                output.ContextMenuStrip.Items[1].Click += BonesSetParent_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Add Child");
                output.ContextMenuStrip.Items[3].Click += BonesAddChild_Click;
                output.ContextMenuStrip.Items.Add("Remove");
                output.ContextMenuStrip.Items[4].Click += BonesRemove_Click;
            }    
            return output;
        }
        private static TreeNode CreateRenameableNode(GmoRenameableNode node)
        {
            TreeNode output = new(node.Name);
            output.Tag = node;
            node.Node = output;

            Type NodeType = node.GetType();
            if(NodeType == typeof(GmoTreeTexture))
            {
                output.ContextMenuStrip = new ContextMenuStrip();
                output.ContextMenuStrip.Items.Add("Move Up");
                output.ContextMenuStrip.Items[0].Click += MoveUp_Click;
                output.ContextMenuStrip.Items.Add("Move Down");
                output.ContextMenuStrip.Items[1].Click += MoveDown_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Export");
                output.ContextMenuStrip.Items[3].Click += ExportTexture_Click;
                output.ContextMenuStrip.Items.Add("Replace");
                output.ContextMenuStrip.Items[4].Click += ReplaceTexture_Click;
                output.ContextMenuStrip.Items.Add("Remove");
                output.ContextMenuStrip.Items[5].Click += RemoveTexture_Click;
            }
            else if (NodeType == typeof(GmoTreeMotion))
            {
                output.ContextMenuStrip= new ContextMenuStrip();
                output.ContextMenuStrip.Items.Add("Move Up");
                output.ContextMenuStrip.Items[0].Click += MoveUp_Click;
                output.ContextMenuStrip.Items.Add("Move Down");
                output.ContextMenuStrip.Items[1].Click += MoveDown_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Export");
                output.ContextMenuStrip.Items[3].Click += ExportMotion_Click;
                output.ContextMenuStrip.Items.Add("Replace");
                output.ContextMenuStrip.Items[4].Click += ReplaceMotion_Click;
                output.ContextMenuStrip.Items.Add("Remove");
                output.ContextMenuStrip.Items[5].Click += RemoveMotion_Click;
            }
            else if (NodeType == typeof(GmoTreeLayer))
            {
                output.ContextMenuStrip = new ContextMenuStrip();
                output.ContextMenuStrip.Items.Add("Set Texture");
                output.ContextMenuStrip.Items[0].Click += SetTexture_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Move Up");
                output.ContextMenuStrip.Items[2].Click += MoveUp_Click;
                output.ContextMenuStrip.Items.Add("Move Down");
                output.ContextMenuStrip.Items[3].Click += MoveDown_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Remove");
                output.ContextMenuStrip.Items[5].Click += RemoveLayer_Click;
            }
            else if (NodeType == typeof(GmoTreeMesh))
            {
                output.ContextMenuStrip = new ContextMenuStrip();
                output.ContextMenuStrip.Items.Add("Set Material");
                output.ContextMenuStrip.Items[0].Click += SetMaterial_Click;
            }
            else if (NodeType == typeof(GmoTreeArrays))
            {
                output.ContextMenuStrip = new ContextMenuStrip();
                output.ContextMenuStrip.Items.Add("Edit Vertex Colors");
                output.ContextMenuStrip.Items[0].Click += EditArraysVColors;
                output.ContextMenuStrip.Items.Add("Offset Transform");
                output.ContextMenuStrip.Items[1].Click += EditTransform_Click;
            }
            else if (NodeType == typeof(GmoTreePart))
            {
                output.ContextMenuStrip = new ContextMenuStrip();
                output.ContextMenuStrip.Items.Add("Edit Vertex Colors");
                output.ContextMenuStrip.Items[0].Click += EditPartVColors;
                output.ContextMenuStrip.Items.Add("Offset Transform");
                output.ContextMenuStrip.Items[1].Click += EditTransform_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Move Up");
                output.ContextMenuStrip.Items[3].Click += MoveUp_Click;
                output.ContextMenuStrip.Items.Add("Move Down");
                output.ContextMenuStrip.Items[4].Click += MoveDown_Click;
                output.ContextMenuStrip.Items.Add("Remove");
                output.ContextMenuStrip.Items[5].Click += RemovePart_Click;
            }
            /*else if (NodeType == typeof(GmoTreeAnimation))
            {
                output.ContextMenuStrip = new ContextMenuStrip();
                output.ContextMenuStrip.Items.Add("Set Affected");
                //output.ContextMenuStrip.Items[0].Click += SetTexture_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Move Up");
                output.ContextMenuStrip.Items[2].Click += MoveUp_Click;
                output.ContextMenuStrip.Items.Add("Move Down");
                output.ContextMenuStrip.Items[3].Click += MoveDown_Click;
                output.ContextMenuStrip.Items.Add(new ToolStripSeparator());
                output.ContextMenuStrip.Items.Add("Remove");
                output.ContextMenuStrip.Items[5].Click += RemoveAnimation_Click;
            }*/
            return output;
        }
        public static void PopulateGmoTree(TreeView MainTreeView, GmoModelTree model)
        {
            StartUpdate(MainTreeView);
            MainTreeView.Nodes.Clear();
            TreeNode Model = CreateRenameableNode(model);

            TreeNode Bones = new TreeNode("Bones");
            List<GmoTreeBone> TopBones = model.Bones.FindAll(x => x.Parent == null);
            for (int i = 0; i < TopBones.Count; i++)
            {
                TreeNode b = CreateRenameableNode(TopBones[i]);
                AddBoneChildren(b, TopBones[i]);
                Bones.Nodes.Add(b);
            }
            Bones.ContextMenuStrip = new ContextMenuStrip();
            Bones.ContextMenuStrip.Items.Add("Add");
            Bones.ContextMenuStrip.Items[0].Click += BonesAdd_Click;
            Bones.ContextMenuStrip.Items.Add("Remove All");
            Bones.ContextMenuStrip.Items[1].Click += RemoveAllBones_Click;
            Model.Nodes.Add(Bones);


            TreeNode Parts = new TreeNode("Parts");
            for (int i = 0; i < model.Parts.Count; i++)
            {
                TreeNode p = CreateRenameableNode(model.Parts[i]);

                TreeNode Meshes = new("Meshes");
                TreeNode Arrays = new("Arrays");
                for (int j = 0; j < model.Parts[i].Meshes.Count; j++)
                {
                    TreeNode M = CreateRenameableNode(model.Parts[i].Meshes[j]);
                    M.Tag = model.Parts[i].Meshes[j];
                    for (int k = 0; k < model.Parts[i].Meshes[j].DrawArraysCount; k++)
                    {
                        TreeNode DA = new("DrawArrays");
                        DA.Tag = model.Parts[i].Meshes[j].DrawArrays[k];
                        M.Nodes.Add(DA);
                    }
                    Meshes.Nodes.Add(M);
                }
                for (int j = 0; j < model.Parts[i].Arrays.Count; j++)
                    Arrays.Nodes.Add(CreateRenameableNode(model.Parts[i].Arrays[j]));

                Arrays.ContextMenuStrip = new ContextMenuStrip();
                Arrays.ContextMenuStrip.Items.Add("Offset Transform");
                Arrays.ContextMenuStrip.Items[0].Click += EditTransform_Click;
                p.Nodes.Add(Meshes);
                p.Nodes.Add(Arrays);
                Parts.Nodes.Add(p);
            }
            Parts.ContextMenuStrip = new ContextMenuStrip();
            Parts.ContextMenuStrip.Items.Add("Edit Vertex Colors");
            Parts.ContextMenuStrip.Items[0].Click += EditPartsVColors;
            Parts.ContextMenuStrip.Items.Add("Offset Transform");
            Parts.ContextMenuStrip.Items[1].Click += EditTransform_Click;
            Parts.ContextMenuStrip.Items.Add(new ToolStripSeparator());
            Parts.ContextMenuStrip.Items.Add("Add");
            Parts.ContextMenuStrip.Items[3].Click += PartsAdd_Click;
            Parts.ContextMenuStrip.Items.Add("Replace");
            Parts.ContextMenuStrip.Items[4].Click += PartsReplace_Click;
            Parts.ContextMenuStrip.Items.Add("Remove All");
            Parts.ContextMenuStrip.Items[5].Click += RemoveAllParts_Click;
            Model.Nodes.Add(Parts);

            TreeNode Materials = new TreeNode("Materials");
            for (int i = 0; i < model.Materials.Count; i++)
            {
                TreeNode m = CreateRenameableNode(model.Materials[i]);
                for (int j = 0; j < model.Materials[i].LayerCount; j++)
                    m.Nodes.Add(CreateRenameableNode(model.Materials[i].Layers[j]));

                Materials.Nodes.Add(m);
            }
            
            Materials.ContextMenuStrip = new ContextMenuStrip();
            Materials.ContextMenuStrip.Items.Add("Replace All");
            Materials.ContextMenuStrip.Items[0].Click += ReplaceAllMaterials_Click;
            Materials.ContextMenuStrip.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem Add = new("Add");
            Add.DropDownItems.Add("New");
            Add.DropDownItems[0].Click += MaterialsAdd_Click;
            Add.DropDownItems.Add("Import");
            Add.DropDownItems[1].Click += MaterialsImport_Click;
            Materials.ContextMenuStrip.Items.Add(Add);
            Materials.ContextMenuStrip.Items[2].Click += MaterialsAdd_Click;
            Materials.ContextMenuStrip.Items.Add("Export All");
            Materials.ContextMenuStrip.Items[3].Click += MaterialsExportAll_Click;
            Materials.ContextMenuStrip.Items.Add("Remove All");
            Materials.ContextMenuStrip.Items[4].Click += RemoveAllMaterials_Click;
            Model.Nodes.Add(Materials);

            TreeNode Textures = new TreeNode("Textures");
            for (int i = 0; i < model.Textures.Count; i++)
                Textures.Nodes.Add(CreateRenameableNode(model.Textures[i]));

            Textures.ContextMenuStrip = new ContextMenuStrip();
            Textures.ContextMenuStrip.Items.Add("Add");
            Textures.ContextMenuStrip.Items[0].Click += TexturesAdd_Click;
            Textures.ContextMenuStrip.Items.Add("Export All");
            Textures.ContextMenuStrip.Items[1].Click += TexturesExportAll_Click;
            Textures.ContextMenuStrip.Items.Add("Remove All");
            Textures.ContextMenuStrip.Items[2].Click += RemoveAllTextures_Click;
            Model.Nodes.Add(Textures);

            TreeNode Motions = new TreeNode("Motions");
            for (int i = 0; i < model.Motions.Count; i++)
            {
                TreeNode Motion = CreateRenameableNode(model.Motions[i]);
                //Slows down everything substancialy
                //for (int j = 0; j < model.Motions[i].Animations.Count; j++)
                //    Motion.Nodes.Add(CreateRenameableNode(model.Motions[i].Animations[j]));
                Motions.Nodes.Add(Motion);
            }

            Motions.ContextMenuStrip = new ContextMenuStrip();
            Motions.ContextMenuStrip.Items.Add("Add");
            Motions.ContextMenuStrip.Items[0].Click += MotionsAdd_Click;
            ToolStripMenuItem ExpAll = new("Export All");
            ToolStripMenuItem ExpS = new("Export as a single file");
            ToolStripMenuItem ExpM = new("Export as multiple files");
            ExpM.DropDownItems.Add("GMO");
            ExpM.DropDownItems[0].Click += GmoExp;
            ExpM.DropDownItems.Add("GMS");
            ExpM.DropDownItems[1].Click += GmsExp;
            ExpM.DropDownItems.Add("DAE");
            ExpM.DropDownItems[2].Click += DaeExp;
            ExpAll.DropDownItems.Add(ExpM);
            ExpAll.DropDownItems[0].Click += SelectExp;
            ExpAll.DropDownItems.Add(ExpS);
            ExpAll.DropDownItems[1].Click += ExportAllMotionsAsOneFile_Click;
            Motions.ContextMenuStrip.Items.Add(ExpAll);
            Motions.ContextMenuStrip.Items.Add("Remove All");
            Motions.ContextMenuStrip.Items[2].Click += RemoveAllMotions_Click;

            Model.Nodes.Add(Motions);
            MainTreeView.Nodes.Add(Model);


            EndUpdate(MainTreeView);
        }
        static void SelectExp(object? sender, EventArgs e)
        {
            ExportAllMotions_Click();
        }
        static void GmoExp(object? sender, EventArgs e)
        {
            ExportAllMotions_Click(EFormat.Gmo);
        }
        static void GmsExp(object? sender, EventArgs e)
        {
            ExportAllMotions_Click(EFormat.Gms);
        }
        static void DaeExp(object? sender, EventArgs e)
        {
            ExportAllMotions_Click(EFormat.Dae);
        }
        private static void AddBoneChildren(TreeNode b, GmoTreeBone chunk)
        {
            for (int i = 0; i < chunk.ChildrenCount; i++)
            {
                TreeNode b2 = CreateRenameableNode(chunk.Children[i]);
                AddBoneChildren(b2, chunk.Children[i]);
                b.Nodes.Add(b2);
            }
        }

    }
}
