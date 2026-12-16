
using System.Globalization;

if (args.Length < 2 || args.Length > 3)
{
    Console.WriteLine("Укажите путь, количество строк и необязательный seed");
    return 1;
}

string path = args[0];

if (!int.TryParse(args[1], out int count) || count < 17)
{
    Console.WriteLine("Количество строк должно быть не меньше 17");
    return 1;
}

int? seed = null;

if (args.Length == 3)
{
    if (!int.TryParse(args[2], out int number))
    {
        Console.WriteLine("Неверный seed");
        return 1;
    }

    seed = number;
}

Random random = seed.HasValue ? new Random(seed.Value) : new Random();

string[] ips = new string[25];

for (int i = 0; i < ips.Length; i++)
{
    ips[i] = "10.0.0." + (i + 1);
}

string[] methods = { "GET", "POST", "PUT" };
string[] paths = { "/", "/index.html", "/login", "/admin", "/about" };

DateTimeOffset start = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.FromHours(3));
try
{
    using StreamWriter writer = new StreamWriter(path);

    for (int i = 0; i < count; i++)
    {
        string ip;
        string method;
        string requestPath;
        int status;

        if (i < 8)
        {
            ip = "10.0.0.1";
            method = "POST";
            requestPath = "/login";
            status = 401;
        }
        else
        {
            ip = ips[random.Next(ips.Length)];
            method = methods[random.Next(methods.Length)];
            requestPath = paths[random.Next(paths.Length)];
            status = 200;
        }

        DateTimeOffset time = start.AddSeconds(i);

        string date = time.ToString("dd/MMM/yyyy:HH:mm:ss", CultureInfo.InvariantCulture);

        string zone = time.ToString("zzz").Replace(":", "");

        int size = random.Next(100, 2000);

        string line = $"{ip} - - [{date} {zone}] " + $"\"{method} {requestPath} HTTP/1.1\" {status} {size}";

        writer.WriteLine(line);
    }
}
catch (Exception)
{
    Console.WriteLine("Ошибка записи файла");
    return 1;
}

Console.WriteLine("Создано строк: " + count);

return 0;
