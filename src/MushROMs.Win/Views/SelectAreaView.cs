namespace MushROMs.Win.Views;

using System.ComponentModel;

using Maseya.Smas.Smb1.AreaData;

using MushROMs.Core.Views;

public partial class SelectAreaView : EditorDialogBase, ISelectAreaView
{
    public SelectAreaView()
        : base()
    {
        InitializeComponent();
    }

    public SelectAreaView(IContainer container)
        : base(container)
    {

        InitializeComponent();
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WorldLevelArea WorldLevelArea
    {
        get
        {
            return selectAreaDialog.WorldLevelArea;
        }

        set
        {
            selectAreaDialog.WorldLevelArea = value;
        }
    }

    public void InitializeWorldAndLevelNodes(WorldTree tree)
    {
        selectAreaDialog.InitializeWorldAndLevelNodes(tree);
    }

    public bool Prompt()
    {
        return selectAreaDialog.ShowDialog(Owner) == DialogResult.OK;
    }
}
