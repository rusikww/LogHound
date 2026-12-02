
using System.Globalization;

namespace LogHound.Core;

public static class LogParser
{
    public static LogEntry? Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        string[] parts = line.Split(' ');

        if (parts.Length != 10)
            return null;

        if (parts[1] != "-" || parts[2] != "-")
            return null;

        if (!parts[3].StartsWith("["))
            return null;

        string date = parts[3].Substring(1);
        string zone = parts[4].TrimEnd(']');

        if (zone.Length != 5)
            return null;

        zone = zone.Insert(3, ":");

        if (!DateTimeOffset.TryParseExact(
            date + " " + zone,
            "dd/MMM/yyyy:HH:mm:ss zzz",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTimeOffset time))
            return null;

        if (!parts[5].StartsWith("\""))
            return null;

        if (!parts[7].EndsWith("\""))
            return null;

        if (!parts[7].StartsWith("HTTP/"))
            return null;

        if (!int.TryParse(parts[8], out int status))
            return null;

        if (!int.TryParse(parts[9], out int size) || size < 0)
            return null;

        if (status < 100 || status > 599)
            return null;

        return new LogEntry
        {
            Ip = parts[0],
            Time = time,
            Method = parts[5].TrimStart('"'),
            Path = parts[6],
            Status = status
        };
    }
}
