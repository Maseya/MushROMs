namespace MushROMs.Core.Views;

using Maseya.Smas.Smb1.AreaData;

public interface ISelectAreaView
{
    WorldLevelArea WorldLevelArea
    {
        get;
        set;
    }

    void InitializeWorldAndLevelNodes(WorldTree tree);

    bool Prompt();
}
