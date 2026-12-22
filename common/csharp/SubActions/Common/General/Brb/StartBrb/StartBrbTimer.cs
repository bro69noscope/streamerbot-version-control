using BroStreamerTools;
using BroStreamerTools.Logging;

public partial class CPHInline
{
    public bool Execute()
    {
        CPH.TryGetArg("sbArg__DebugThis", out bool debugEnabled);

        if (
            !CPH.TryGetArg("sbArg__BrbDuration", out string brbDuration)
            || string.IsNullOrEmpty(brbDuration)
        )
        {
            BroLogger.Error("sbArg__BrbDuration arg missing");
            return false;
        }

        if (debugEnabled)
            BroLogger.Debug(typeof(BrbManager).Assembly.FullName);

        BrbManager.Start(CPH, brbDuration, debugEnabled);
        return true;
    }
}
