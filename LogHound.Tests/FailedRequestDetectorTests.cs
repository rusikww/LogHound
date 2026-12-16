
using LogHound.Core;
using Xunit;

public class FailedRequestDetectorTests
{
    private readonly FailedRequestDetector detector = new();

    private LogEntry Log(string ip, int seconds, int status = 401)
    {
        return new LogEntry
        {
            Ip = ip,
            Time = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero)
                .AddSeconds(seconds),
            Status = status
        };
    }

    [Fact]
    public void ExactlyThreshold()
    {
        var logs = new[]
        {
            Log("1.1.1.1", 0),
            Log("1.1.1.1", 2),
            Log("1.1.1.1", 4)
        };

        var result = detector.Detect(logs, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(10));

        Assert.Single(result);
        Assert.Equal(3, result[0].Count);
    }

    [Fact]
    public void LessThanThreshold()
    {
        var logs = new[]
        {
            Log("1.1.1.1", 0),
            Log("1.1.1.1", 2)
        };

        var result = detector.Detect(logs, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(10));

        Assert.Empty(result);
    }

    [Fact]
    public void OutsideWindow()
    {
        var logs = new[]
        {
            Log("1.1.1.1", 0),
            Log("1.1.1.1", 10),
            Log("1.1.1.1", 20)
        };

        var result = detector.Detect(logs, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(10));

        Assert.Empty(result);
    }

    [Fact]
    public void TwoIps()
    {
        var logs = new[]
        {
            Log("1.1.1.1", 0),
            Log("1.1.1.1", 2),
            Log("1.1.1.1", 4),
            Log("2.2.2.2", 0),
            Log("2.2.2.2", 2)
        };

        var result = detector.Detect(logs, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(10));

        Assert.Single(result);
        Assert.Equal("1.1.1.1", result[0].Ip);
    }

    [Fact]
    public void UnsortedTime()
    {
        var logs = new[]
        {
            Log("1.1.1.1", 5),
            Log("1.1.1.1", 0),
            Log("1.1.1.1", 2)
        };

        var result = detector.Detect(logs, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(10));

        Assert.Single(result);
        Assert.Equal(logs[1].Time, result[0].First);
        Assert.Equal(logs[0].Time, result[0].Last);
    }

    [Fact]
    public void DifferentCodes()
    {
        var logs = new[]
        {
            Log("1.1.1.1", 0, 401),
            Log("1.1.1.1", 2, 403),
            Log("1.1.1.1", 4, 401)
        };

        var both = detector.Detect(logs, new HashSet<int> { 401, 403 }, 3, TimeSpan.FromSeconds(10));
        var only401 = detector.Detect(logs, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(10));

        Assert.Single(both);
        Assert.Empty(only401);
    }
}
