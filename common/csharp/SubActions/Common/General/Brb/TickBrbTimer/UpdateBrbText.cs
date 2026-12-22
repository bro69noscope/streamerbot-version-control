using System;

public partial class CPHInline
{
    public bool Execute()
    {
        var start = CPH.GetGlobalVar<DateTime>("sbGlob__BrbStartTime", true);
        var duration = CPH.GetGlobalVar<string>("sbGlob__BrbDuration", true);
        var elapsed = DateTime.Now - start;

        var durationText = int.TryParse(duration, out var mins)
            ? $"{mins} {(mins == 1 ? "min" : "mins")}"
            : $"{duration} mins";

        var text = $"BRB in {durationText}\n" + $"Elapsed: {elapsed:mm\\:ss}";

        CPH.ObsSetGdiText("scene__lounge", "text__brb_in_x_mins", text);
        return true;
    }
}
