
namespace LogHound.Core;

public class FailedRequestDetector
{
    public IReadOnlyList<Finding> Detect(IEnumerable<LogEntry> entries, ISet<int> codes, int threshold, TimeSpan window)
    {
        if (threshold < 1)
            throw new ArgumentOutOfRangeException(nameof(threshold));

        List<Finding> result = new List<Finding>();

        if (codes.Count == 0)
            return result;

        var groups = entries.Where(e => codes.Contains(e.Status)).GroupBy(e => e.Ip);

        foreach (var group in groups)
        {
            var logs = group.OrderBy(e => e.Time).ToList();

            for (int i = 0; i <= logs.Count - threshold; i++)
            {
                int last = i + threshold - 1;

                if (logs[last].Time - logs[i].Time <= window)
                {
                    result.Add(new Finding
                    {
                        Ip = group.Key,
                        Count = threshold,
                        First = logs[i].Time,
                        Last = logs[last].Time
                    });

                    break;
                }
            }
        }

        return result;
    }
}
