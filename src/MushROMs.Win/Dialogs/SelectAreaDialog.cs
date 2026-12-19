namespace MushROMs.Win.Dialogs;

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

using BaseForms;

using Maseya.Smas.Smb1.AreaData;

using MushROMs.Core.Views;
using MushROMs.Win.Controls;

public sealed class SelectAreaDialog : DialogProxy
{
    public SelectAreaDialog()
    {
        InitializeComponent();
    }

    public SelectAreaDialog(IContainer container)
    {
        container.Add(this);
        InitializeComponent();
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WorldLevelArea WorldLevelArea
    {
        get
        {
            return SelectAreaForm.WorldLevelArea;
        }

        set
        {
            SelectAreaForm.WorldLevelArea = value;
        }
    }

    public void InitializeWorldAndLevelNodes(WorldTree tree)
    {
        SelectAreaForm.InitializeWorldAndLevelNodes(tree);
    }

    protected override Form BaseForm
    {
        get
        {
            return SelectAreaForm;
        }
    }

    private SelectAreaForm SelectAreaForm
    {
        get;
        set;
    }

    [MemberNotNull(nameof(SelectAreaForm))]
    private void InitializeComponent()
    {
        SelectAreaForm = new SelectAreaForm();
    }
}
