using System.Diagnostics;
using System.Text;

Console.WriteLine("=== ПАРАЛЛЕЛЬНОЕ ЧТЕНИЕ ФАЙЛОВ ===\n");

// Чтение трех конкретных файлов параллельно
await ProcessThreeFilesParallel();

Console.WriteLine("\n=== ЧТЕНИЕ ВСЕХ ФАЙЛОВ В ПАПКЕ ===\n");

// Чтение всех файлов из папки
string folderPath = @"C:\TestFiles"; // Укажите путь к своей папке
                                     // Если папки нет, создадим тестовые файлы
if (!Directory.Exists(folderPath))
    folderPath = CreateTestFiles();

await ProcessAllFilesInFolder(folderPath);

static async Task ProcessThreeFilesParallel()
{
    // Создадим тестовые файлы если их нет
    string[] filePaths = CreateTestFilesIfNeeded();

    var stopwatch = Stopwatch.StartNew();

    // Создаем задачи для параллельного чтения
    Task<int> task1 = CountSpacesInFileAsync(filePaths[0]);
    Task<int> task2 = CountSpacesInFileAsync(filePaths[1]);
    Task<int> task3 = CountSpacesInFileAsync(filePaths[2]);

    // Ожидаем завершения всех задач
    await Task.WhenAll(task1, task2, task3);

    stopwatch.Stop();

    Console.WriteLine($"Файл 1: {task1.Result} пробелов");
    Console.WriteLine($"Файл 2: {task2.Result} пробелов");
    Console.WriteLine($"Файл 3: {task3.Result} пробелов");
    Console.WriteLine($"Общее количество пробелов: {task1.Result + task2.Result + task3.Result}");
    Console.WriteLine($"Время выполнения (3 файла): {stopwatch.ElapsedMilliseconds} мс");
}

// Метод для обработки всех файлов в папке
static async Task ProcessAllFilesInFolder(string folderPath)
{
    if (!Directory.Exists(folderPath))
    {
        Console.WriteLine($"Папка {folderPath} не существует!");
        return;
    }

    // Получаем все файлы в папке
    string[] allFiles = Directory.GetFiles(folderPath);

    if (allFiles.Length == 0)
    {
        Console.WriteLine("В папке нет файлов!");
        return;
    }

    Console.WriteLine($"Найдено файлов: {allFiles.Length}");

    var stopwatch = Stopwatch.StartNew();

    // Создаем список задач для каждого файла
    var tasks = new List<Task<FileResult>>();

    foreach (string filePath in allFiles)
    {
        tasks.Add(ProcessFileAsync(filePath));
    }

    // Ожидаем завершения всех задач
    FileResult[] results = await Task.WhenAll(tasks);

    stopwatch.Stop();

    // Выводим результаты
    int totalSpaces = 0;
    foreach (var result in results)
    {
        Console.WriteLine($"{Path.GetFileName(result.FileName)}: {result.SpaceCount} пробелов");
        totalSpaces += result.SpaceCount;
    }

    Console.WriteLine($"\nОбщее количество пробелов: {totalSpaces}");
    Console.WriteLine($"Всего файлов обработано: {results.Length}");
    Console.WriteLine($"Время выполнения (все файлы): {stopwatch.ElapsedMilliseconds} мс");

    // Сравнение с последовательным выполнением
    Console.WriteLine("\n=== СРАВНЕНИЕ С ПОСЛЕДОВАТЕЛЬНЫМ ВЫПОЛНЕНИЕМ ===");
    await ProcessFilesSequentially(folderPath);
}

// Асинхронный метод для подсчета пробелов в файле
static async Task<int> CountSpacesInFileAsync(string filePath)
{
    try
    {
        // Асинхронно читаем весь файл
        string content = await File.ReadAllTextAsync(filePath, Encoding.UTF8);

        // Подсчитываем пробелы
        int spaceCount = content.Count(c => c == ' ');
        return spaceCount;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при чтении файла {filePath}: {ex.Message}");
        return 0;
    }
}

// Асинхронный метод для обработки файла (возвращает объект с результатом)
static async Task<FileResult> ProcessFileAsync(string filePath)
{
    try
    {
        // Асинхронно читаем файл
        string content = await File.ReadAllTextAsync(filePath, Encoding.UTF8);

        // Подсчитываем пробелы
        int spaceCount = content.Count(c => c == ' ');

        // Для демонстрации параллельности добавим небольшую задержку
        // (в реальном коде это не нужно)
        await Task.Delay(50);

        return new FileResult
        {
            FileName = filePath,
            SpaceCount = spaceCount,
            FileSize = content.Length
        };
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при обработке файла {filePath}: {ex.Message}");
        return new FileResult
        {
            FileName = filePath,
            SpaceCount = 0,
            FileSize = 0,
            Error = ex.Message
        };
    }
}

// Метод для последовательной обработки файлов (для сравнения производительности)
static async Task ProcessFilesSequentially(string folderPath)
{
    string[] allFiles = Directory.GetFiles(folderPath);

    var stopwatch = Stopwatch.StartNew();

    int totalSpaces = 0;
    foreach (string filePath in allFiles)
    {
        int spaces = await CountSpacesInFileAsync(filePath);
        totalSpaces += spaces;

        // Искусственная задержка для наглядности
        await Task.Delay(50);
    }

    stopwatch.Stop();

    Console.WriteLine($"Последовательная обработка:");
    Console.WriteLine($"  Общее количество пробелов: {totalSpaces}");
    Console.WriteLine($"  Время выполнения: {stopwatch.ElapsedMilliseconds} мс");
    Console.WriteLine($"  Обработано файлов: {allFiles.Length}");
}

// Создание тестовых файлов (если их нет)
static string[] CreateTestFilesIfNeeded()
{
    string basePath = @"C:\TestFiles";

    if (!Directory.Exists(basePath))
    {
        Directory.CreateDirectory(basePath);
    }

    string[] filePaths = new string[3];

    // Создаем файлы с разным содержанием
    filePaths[0] = Path.Combine(basePath, "file1.txt");
    File.WriteAllText(filePaths[0], "Это тестовый файл номер один. В нем несколько пробелов.");

    filePaths[1] = Path.Combine(basePath, "file2.txt");
    File.WriteAllText(filePaths[1],
        "Второй файл с большим количеством текста. " +
        "Здесь больше пробелов, потому что предложений несколько. " +
        "Каждое предложение разделено пробелами.");

    filePaths[2] = Path.Combine(basePath, "file3.txt");
    File.WriteAllText(filePaths[2],
        "Третий файл\n" +
        "С переносами строк\n" +
        "И пробелами  в   середине\n" +
        "И    даже    несколькими     подряд");

    Console.WriteLine("Созданы тестовые файлы:");
    Console.WriteLine($"  1. {filePaths[0]}");
    Console.WriteLine($"  2. {filePaths[1]}");
    Console.WriteLine($"  3. {filePaths[2]}");

    return filePaths;
}

// Создание тестовых файлов для папки
static string CreateTestFiles()
{
    string basePath = Path.Combine(Path.GetTempPath(), "ParallelFilesTest");

    if (Directory.Exists(basePath))
    {
        Directory.Delete(basePath, true);
    }

    Directory.CreateDirectory(basePath);

    // Создаем 10 тестовых файлов
    for (int i = 1; i <= 10; i++)
    {
        string filePath = Path.Combine(basePath, $"test_file_{i}.txt");

        // Генерируем разное количество пробелов в каждом файле
        StringBuilder content = new StringBuilder();
        content.AppendLine($"Файл номер {i}");

        for (int j = 0; j < i * 5; j++)
        {
            content.Append($"Строка {j} с пробелами ");
        }

        File.WriteAllText(filePath, content.ToString());
    }

    Console.WriteLine($"Создано 10 тестовых файлов в папке: {basePath}");
    return basePath;
}


// Класс для хранения результатов обработки файла
class FileResult
{
    public string? FileName { get; set; }
    public int SpaceCount { get; set; }
    public int FileSize { get; set; }
    public string? Error { get; set; }
}

// обработка с использованием Parallel.ForEach
class ParallelFileProcessor
{
    public static async Task ProcessWithParallelForEach(string folderPath)
    {
        string[] allFiles = Directory.GetFiles(folderPath);

        Console.WriteLine("\n=== ОБРАБОТКА С Parallel.ForEach ===");
        var stopwatch = Stopwatch.StartNew();

        // Используем потокобезопасную коллекцию для результатов
        var results = new System.Collections.Concurrent.ConcurrentBag<FileResult>();
        int totalSpaces = 0;

        // Parallel.ForEach для параллельной обработки
        Parallel.ForEach(allFiles, filePath =>
        {
            try
            {
                string content = File.ReadAllText(filePath, Encoding.UTF8);
                int spaceCount = content.Count(c => c == ' ');

                // Используем Interlocked для потокобезопасного увеличения счетчика
                System.Threading.Interlocked.Add(ref totalSpaces, spaceCount);

                results.Add(new FileResult
                {
                    FileName = filePath,
                    SpaceCount = spaceCount,
                    FileSize = content.Length
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обработке {filePath}: {ex.Message}");
            }
        });

        stopwatch.Stop();

        Console.WriteLine($"Обработано файлов: {results.Count}");
        Console.WriteLine($"Общее количество пробелов: {totalSpaces}");
        Console.WriteLine($"Время выполнения (Parallel.ForEach): {stopwatch.ElapsedMilliseconds} мс");
    }

    // Метод с ограничением степени параллелизма
    public static async Task ProcessWithLimitedParallelism(string folderPath, int maxDegreeOfParallelism)
    {
        string[] allFiles = Directory.GetFiles(folderPath);

        Console.WriteLine($"\n=== ОБРАБОТКА С ОГРАНИЧЕНИЕМ ({maxDegreeOfParallelism} потоков) ===");
        var stopwatch = Stopwatch.StartNew();

        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = maxDegreeOfParallelism
        };

        int totalSpaces = 0;
        Parallel.ForEach(allFiles, options, filePath =>
        {
            try
            {
                string content = File.ReadAllText(filePath, Encoding.UTF8);
                int spaceCount = content.Count(c => c == ' ');
                System.Threading.Interlocked.Add(ref totalSpaces, spaceCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        });

        stopwatch.Stop();

        Console.WriteLine($"Общее количество пробелов: {totalSpaces}");
        Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");
    }
}
    