
using LogHound.Core;
using Xunit;

public class LogParserTests
{
    [Theory]
    [InlineData("192.168.1.5 - - [01/Dec/2026:10:15:32 +0300] \"GET /index.html HTTP/1.1\" 200 1024")]
    [InlineData("10.0.0.7 - - [01/Dec/2026:10:16:01 +0300] \"POST /login HTTP/1.1\" 401 512")]
    public void CorrectLine(string line)
    {
        Assert.NotNull(LogParser.Parse(line));
    }

    [Fact]
    public void EmptyLine()
    {
        Assert.Null(LogParser.Parse(""));
    }

    [Theory]
    [InlineData("это не строка лога")]
    [InlineData("просто текст")]
    public void WrongLine(string line)
    {
        Assert.Null(LogParser.Parse(line));
    }

    [Theory]
    [InlineData("192.168.1.5 - - [01/Dec/2026:10:15:32 +0300]")]
    [InlineData("10.0.0.7 - - [01/Dec/2026:10:16:01 +0300] \"POST /login")]
    public void IncompleteLine(string line)
    {
        Assert.Null(LogParser.Parse(line));
    }
}
