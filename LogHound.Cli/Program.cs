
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

int total = 0;
int success = 0;
int failed = 0;

try
{
    foreach (string line in File.ReadLines(path))
    {
        total++;

        if (LogParser.Parse(line) != null)
            success++;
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
Console.WriteLine("Разобрано: " + success);
Console.WriteLine("Не разобрано: " + failed);

return 0;
