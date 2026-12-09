
namespace LogHound.Core;

public class Finding
{
    public string Ip { get; set; } = "";
    public int Count { get; set; }
    public DateTimeOffset First { get; set; }
    public DateTimeOffset Last { get; set; }
}
