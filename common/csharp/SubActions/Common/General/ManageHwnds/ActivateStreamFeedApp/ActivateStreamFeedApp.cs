using BroStreamerTools.Ahk;

public partial class CPHInline
{
    public bool Execute()
    {
        CPH.TryGetArg("sbArg__DebugThis", out bool debug);
        return AhkClient.Send("ActivateStreamFeedApp", debug);
    }
}
