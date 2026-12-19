namespace MushROMs.Win.Dialogs.BaseForms;

using System.ComponentModel;
using System.Windows.Forms;

using Maseya.Smas.Smb1.AreaData;

public partial class SelectAreaForm : Form
{
    public SelectAreaForm()
    {
        InitializeComponent();
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WorldLevelArea WorldLevelArea
    {
        get
        {
            return trvSelectArea.SelectedNode is not null
                ? (WorldLevelArea)trvSelectArea.SelectedNode.Tag
                : new WorldLevelArea(0, 0, -1);
        }

        set
        {
            foreach (TreeNode node in trvSelectArea.Nodes)
            {
                var wla = (WorldLevelArea)node.Tag;
                if (wla == value)
                {
                    trvSelectArea.SelectedNode = node;
                    return;
                }

                foreach (TreeNode subNode in node.Nodes)
                {
                    var subWla = (WorldLevelArea)subNode.Tag;
                    if (subWla == value)
                    {
                        trvSelectArea.SelectedNode = subNode;
                        return;
                    }
                }
            }

            trvSelectArea.SelectedNode = null;
        }
    }

    public void InitializeWorldAndLevelNodes(WorldTree tree)
    {
        var nodes = new List<TreeNode>();

        for (var world = 0; world < tree.WorldNodes.Count; world++)
        {
            var worldNode = tree.WorldNodes[world];

            for (var level = 0; level < worldNode.LevelNodes.Count; level++)
            {
                // Get level node and its area number. Add to tree.
                var levelNode = worldNode.LevelNodes[level];
                var areaNumber = levelNode.AreaNumber;
                var wla = new WorldLevelArea(world, level, areaNumber);
                var node = new TreeNode(wla.ToString())
                {
                    // Tag this level node with the level's area number (used
                    // for getting the area number).
                    Tag = wla,
                };

                foreach (var subArea in levelNode.SubAreas)
                {
                    var subWla = new WorldLevelArea(
                        world,
                        level,
                        subArea.Area,
                        subArea.Page);
                    var subNode = new TreeNode(subWla.ToString())
                    {
                        Tag = subWla,
                    };

                    _ = node.Nodes.Add(subNode);
                }

                nodes.Add(node);
            }
        }

        trvSelectArea.Nodes.Clear();
        trvSelectArea.Nodes.AddRange([.. nodes]);

        WorldLevelArea = new WorldLevelArea(0, 0);
    }

    private void SelectArea_AfterSelect(object sender, TreeViewEventArgs e)
    {
        btnOk.Enabled = e.Node is not null;
    }

    private void SelectArea_MouseDoubleClick(object sender, MouseEventArgs e)
    {
        if (btnOk.Enabled)
        {
            btnOk.PerformClick();
        }
    }
}
