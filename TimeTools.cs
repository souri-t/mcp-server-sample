using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpTimeServer;

[McpServerToolType]
public static class TimeTools
{
    [McpServerTool, Description("現在の時刻を取得します。")]
    public static string GetCurrentTime()
    {
        return DateTimeOffset.Now.ToString();
    }

    [McpServerTool, Description("指定されたタイムゾーンの現在の時刻を取得します。")]
    public static string GetTimeInTimeZone(string timeZone)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
            return TimeZoneInfo.ConvertTime(DateTimeOffset.Now, tz).ToString();
        }
        catch
        {
            return "指定されたタイムゾーンが見つかりません。";
        }
    }
}
