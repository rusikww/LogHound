
using LogHound.Core;

if (args.Length == 0)
{
    Console.WriteLine("Укажите путь к файлу");
    return 1;
}

string path = args[0];

if (!File.Exists(path))
{
    Console.WriteLine("Файл не найден");
    return 1;
}

HashSet<int> codes = new() { 401 };
int threshold = 5;
int window = 60;
string? reportPath = null;

for (int i = 1; i < args.Length; i += 2)
{
    if (i + 1 >= args.Length)
    {
        Console.WriteLine("Не указано значение параметра");
        return 1;
    }

    string value = args[i + 1];

    if (args[i] == "--codes")
    {
        codes.Clear();

        foreach (string code in value.Split(','))
        {
            if (!int.TryParse(code, out int number))
            {
                Console.WriteLine("Неверный код");
                return 1;
            }

            codes.Add(number);
        }
    }
    else if (args[i] == "--threshold")
    {
        if (!int.TryParse(value, out threshold) || threshold < 1)
        {
            Console.WriteLine("Неверный threshold");
            return 1;
        }
    }
    else if (args[i] == "--window")
    {
        if (!int.TryParse(value, out window) || window < 0)
        {
            Console.WriteLine("Неверный window");
            return 1;
        }
    }
    else if (args[i] == "--report")
    {
        reportPath = value;
    }
    else
    {
        Console.WriteLine("Неизвестный параметр");
        return 1;
    }
}

List<LogEntry> entries = new();
int total = 0;
int failed = 0;

try
{
    foreach (string line in File.ReadLines(path))
    {
        total++;

        LogEntry? entry = LogParser.Parse(line);

        if (entry != null)
            entries.Add(entry);
        else
            failed++;
    }
}
catch (Exception)
{
    Console.WriteLine("Ошибка чтения файла");
    return 1;
}

Console.WriteLine("Всего строк: " + total);
Console.WriteLine("Разобрано: " + entries.Count);
Console.WriteLine("Не разобрано: " + failed);

var detector = new FailedRequestDetector();

var findings = detector.Detect(
    entries,
    codes,
    threshold,
    TimeSpan.FromSeconds(window)
);

foreach (var finding in findings)
{
    Console.WriteLine(
        finding.Ip + ": " + finding.Count + " запросов"
    );
}

if (reportPath != null)
{
    try
    {
        using var writer = new StreamWriter(reportPath);

        writer.WriteLine("ip,count,first,last");

        foreach (var finding in findings)
        {
            writer.WriteLine($"{finding.Ip},{finding.Count},{finding.First:O},{finding.Last:O}");
        }
    }
    catch (Exception)
    {
        Console.WriteLine("Ошибка записи отчёта");
        return 1;
    }
}

return 0;
