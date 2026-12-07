/*
using System;
using System.IO;
using System.Reflection;

class Task1_IOExceptionHierarchy
{
    static void Main()
    {
        Type baseType = typeof(IOException);
        Console.WriteLine($"Иерархия исключений для {baseType.FullName}:\n");
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] types;
            try 
            { 
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException) 
            { 
                continue; 
            }
            foreach (var type in types)
            {
                if (type.IsSubclassOf(baseType) && !type.IsAbstract)
                {
                    Console.WriteLine($"- {type.FullName}");
                }
            }
        }
    }
}


using System;
using System.IO;
class Task2
{
    static void Main()
    {
        Type t = typeof(FileNotFoundException);
        Console.WriteLine("Исключения, входящие в иерархию, содержащую класс System.IO FileNotFoundException");
        while (t != null && t != typeof(object))
        {
            Console.WriteLine(t.FullName);
            t = t.BaseType;
        }
    }
}

using System;
using System.Reflection;
class Task3
{
    static void Main()
    {
        Type baseType = typeof(ApplicationException);
        Console.WriteLine("Исключения, входящие в иерархию System.ApplicationException");
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException)
            {
                continue;
            }
            foreach (var type in types)
            {
                if (type.IsSubclassOf(baseType) && !type.IsAbstract)
                {
                    Console.WriteLine(type.FullName);
                }
            }
        }
    }
}

using System;
using System.IO;

class Task4
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        //Демонстрация: перехват исключения при открытии несуществующего файла
        try
        {
            string content = File.ReadAllText("nonexistent_file.txt");
            Console.WriteLine(content);
        }
        catch (FileNotFoundException ex)
        {
            //Перехват конкретного типа исключения
            Console.WriteLine($"Файл не найден: {ex.FileName}");
        }
        catch (IOException ex)
        {
            //Перехват более общего исключения ввода-вывода
            Console.WriteLine($"Ошибка ввода-вывода: {ex.Message}");
        }
        catch (Exception ex)
        {
            //Перехват всех остальных исключений
            Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
        }
        finally
        {
            //Выполняется всегда, независимо от того, было исключение или нет
            Console.WriteLine("Блок finally выполнен.");
        }
    }
}

using System;
using System.IO;

class Task5
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        //try-finally (ручное управление ресурсами)
        StreamReader reader1 = null;
        try
        {
            reader1 = new StreamReader("test.txt");
            Console.WriteLine(reader1.ReadLine());
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл не найден (try-finally).");
        }
        finally
        {
            //гарантированное освобождение ресурса
            if (reader1 != null)
                reader1.Dispose();
        }

        //using (эквивалент try-finally, но короче)
        try
        {
            using (var reader2 = new StreamReader("test.txt"))
            {
                Console.WriteLine(reader2.ReadLine());
            } //dispose вызывается автоматически здесь, даже при исключении
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл не найден (using).");
        }
    }
}

using System;

class Task6
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        //отделение логики от обработки ошибок
        try
        {
            var result = Divide(10, 0);
            Console.WriteLine(result);
        }
        catch (DivideByZeroException ex)
        {
            //обработка ошибки в одном месте, а не после каждого вызова
            //исключение содержит тип и сообщение
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        //распространение ошибки вверх по стеку
        try
        {
            MethodA();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Перехвачено на верхнем уровне: {ex.Message}");
        }
    }

    static int Divide(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException("Деление на ноль невозможно.");
        return a / b;
    }

    static void MethodA()
    {
        MethodB(); //исключение из MethodB распространяется сюда и далее
    }

    static void MethodB()
    {
        throw new InvalidOperationException("Что-то пошло не так в MethodB.");
    }
}

using System;

class Task7
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        try
        {
            Console.Write("Введите положительное целое число: ");
            string input = Console.ReadLine();
            int number = int.Parse(input);
            if (number < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Число должно быть положительным.");
            }

            double sqrt = Math.Sqrt(number);
            Console.WriteLine($"Квадратный корень из {number} = {sqrt}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid Number");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Invalid Number");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Invalid Number");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Invalid Number ({ex.Message})");
        }
        finally
        {
            Console.WriteLine("Good Bye");
        }
    }
}

using System;

class Task8
{
    static int ReadNumber(int start, int end)
    {
        if (start > end)
            throw new ArgumentException("Начало диапазона не может быть больше конца.");

        Console.Write($"Введите целое число в диапазоне [{start}…{end}]: ");
        string input = Console.ReadLine();

        int number;
        try
        {
            number = int.Parse(input);
        }
        catch (FormatException)
        {
            throw new FormatException($"'{input}' не является целым числом.");
        }
        catch (OverflowException)
        {
            throw new OverflowException($"Число '{input}' выходит за пределы типа int.");
        }

        if (number < start || number > end)
            throw new ArgumentOutOfRangeException(
                nameof(number),
                number,
                $"Число должно быть в диапазоне [{start}…{end}].");

        return number;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        try
        {
            int previous = 1;

            for (int i = 1; i <= 10; i++)
            {
                int end = 99 - (10 - i);
                int start = previous + 1;

                int a = ReadNumber(start, end);
                Console.WriteLine($"  a{i} = {a}");
                previous = a;
            }

            Console.WriteLine("Все 10 чисел успешно введены.");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Ошибка формата: {ex.Message}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"Переполнение: {ex.Message}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Число вне диапазона: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Некорректный аргумент: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }
    }
}

using System;
using System.IO;

class Task9
{
    static string ReadFileContent(string fileName)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Имя файла не может быть пустым.", nameof(fileName));

        try
        {
            return File.ReadAllText(fileName);
        }
        catch (FileNotFoundException ex)
        {
            throw new FileNotFoundException(
                $"Файл не найден: {fileName}", fileName, ex);
        }
        catch (DirectoryNotFoundException ex)
        {
            throw new DirectoryNotFoundException(
                $"Каталог не найден для файла: {fileName}", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new UnauthorizedAccessException(
                $"Нет прав на чтение файла: {fileName}", ex);
        }
        catch (PathTooLongException ex)
        {
            throw new PathTooLongException(
                $"Слишком длинный путь: {fileName}", ex);
        }
        catch (IOException ex)
        {
            throw new IOException(
                $"Ошибка ввода-вывода при чтении файла: {fileName}", ex);
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введите путь к текстовому файлу: ");
        string path = Console.ReadLine();

        try
        {
            string content = ReadFileContent(path);
            Console.WriteLine("--- Содержимое файла ---");
            Console.WriteLine(content);
            Console.WriteLine("------------------------");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Некорректный аргумент: {ex.Message}");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Файл не найден: {ex.FileName}");
        }
        catch (DirectoryNotFoundException ex)
        {
            Console.WriteLine($"Каталог не найден: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Доступ запрещён: {ex.Message}");
        }
        catch (PathTooLongException ex)
        {
            Console.WriteLine($"Слишком длинный путь: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка ввода-вывода: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }
    }
}


using System;
using System.IO;

class Task10
{
    static byte[] ReadBinaryFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Имя файла не может быть пустым.", nameof(fileName));

        try
        {
            return File.ReadAllBytes(fileName);
        }
        catch (FileNotFoundException ex)
        {
            throw new FileNotFoundException($"Файл не найден: {fileName}", fileName, ex);
        }
        catch (DirectoryNotFoundException ex)
        {
            throw new DirectoryNotFoundException($"Каталог не найден для файла: {fileName}", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new UnauthorizedAccessException($"Нет прав на чтение файла: {fileName}", ex);
        }
        catch (PathTooLongException ex)
        {
            throw new PathTooLongException($"Слишком длинный путь: {fileName}", ex);
        }
        catch (IOException ex)
        {
            throw new IOException($"Ошибка ввода-вывода при чтении файла: {fileName}", ex);
        }
    }
    static void WriteBinaryFile(string fileName, byte[] data)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Имя файла не может быть пустым.", nameof(fileName));
        if (data == null)
            throw new ArgumentNullException(nameof(data), "Данные не могут быть null.");

        try
        {
            File.WriteAllBytes(fileName, data);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new UnauthorizedAccessException($"Нет прав на запись файла: {fileName}", ex);
        }
        catch (DirectoryNotFoundException ex)
        {
            throw new DirectoryNotFoundException($"Каталог не найден для файла: {fileName}", ex);
        }
        catch (PathTooLongException ex)
        {
            throw new PathTooLongException($"Слишком длинный путь: {fileName}", ex);
        }
        catch (IOException ex)
        {
            throw new IOException($"Ошибка ввода-вывода при записи файла: {fileName}", ex);
        }
    }
    static bool AreEqual(byte[] a, byte[] b)
    {
        if (a == null || b == null)
            throw new ArgumentNullException("Один из массивов равен null.");
        if (a.Length != b.Length)
            return false;

        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i])
                return false;
        }
        return true;
    }
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введите путь к исходному бинарному файлу: ");
        string sourcePath = Console.ReadLine();

        Console.Write("Введите путь к файлу-копии: ");
        string destPath = Console.ReadLine();

        try
        {
            byte[] original = ReadBinaryFile(sourcePath);
            Console.WriteLine($"Прочитано байтов: {original.Length}");
            WriteBinaryFile(destPath, original);
            Console.WriteLine($"Данные записаны в: {destPath}");
            byte[] copy = ReadBinaryFile(destPath);
            bool equal = AreEqual(original, copy);

            Console.WriteLine(equal
                ? "Файлы идентичны."
                : "Файлы различаются!");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"Пустой аргумент: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Некорректный аргумент: {ex.Message}");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Файл не найден: {ex.FileName}");
        }
        catch (DirectoryNotFoundException ex)
        {
            Console.WriteLine($"Каталог не найден: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Доступ запрещён: {ex.Message}");
        }
        catch (PathTooLongException ex)
        {
            Console.WriteLine($"Слишком длинный путь: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка ввода-вывода: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }
    }
}

using System;
using System.IO;

public class FileParseException : Exception
{
    public string FileName { get; }
    public int LineNumber { get; }
    public FileParseException() : base("Ошибка разбора файла.") { }
    public FileParseException(string message) : base(message) { }
    public FileParseException(string message, Exception innerException)
        : base(message, innerException) { }
    public FileParseException(string fileName, int lineNumber, string message)
        : base($"Ошибка в файле '{fileName}' на строке {lineNumber}: {message}")
    {
        FileName = fileName;
        LineNumber = lineNumber;
    }
    public FileParseException(string fileName, int lineNumber, string message, Exception innerException)
        : base($"Ошибка в файле '{fileName}' на строке {lineNumber}: {message}", innerException)
    {
        FileName = fileName;
        LineNumber = lineNumber;
    }
}

class Task11
{
    static int[] ReadIntegersFromFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Имя файла не может быть пустым.", nameof(fileName));

        string[] lines;
        try
        {
            lines = File.ReadAllLines(fileName);
        }
        catch (FileNotFoundException ex)
        {
            throw new FileNotFoundException($"Файл не найден: {fileName}", fileName, ex);
        }
        catch (DirectoryNotFoundException ex)
        {
            throw new DirectoryNotFoundException($"Каталог не найден для файла: {fileName}", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new UnauthorizedAccessException($"Нет прав на чтение файла: {fileName}", ex);
        }
        catch (IOException ex)
        {
            throw new IOException($"Ошибка ввода-вывода при чтении файла: {fileName}", ex);
        }

        int[] numbers = new int[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            int lineNumber = i + 1;
            string line = lines[i].Trim();
            if (!int.TryParse(line, out int value))
            {
                throw new FileParseException(
                    fileName,
                    lineNumber,
                    $"Строка не содержит целого числа: '{line}'");
            }

            numbers[i] = value;
        }

        return numbers;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введите путь к текстовому файлу с целыми числами: ");
        string path = Console.ReadLine() ?? "";

        try
        {
            int[] numbers = ReadIntegersFromFile(path);
            Console.WriteLine("Успешно прочитаны числа:");
            Console.WriteLine(string.Join(", ", numbers));
        }
        catch (FileParseException ex)
        {
            Console.WriteLine($"Ошибка разбора файла!");
            Console.WriteLine($"  Файл: {ex.FileName}");
            Console.WriteLine($"  Строка: {ex.LineNumber}");
            Console.WriteLine($"  Сообщение: {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"  Внутренняя ошибка: {ex.InnerException.Message}");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Файл не найден: {ex.FileName}");
        }
        catch (DirectoryNotFoundException ex)
        {
            Console.WriteLine($"Каталог не найден: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Доступ запрещён: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка ввода-вывода: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Некорректный аргумент: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }
    }
}

using System;
using System.IO;

class Task12
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введите полный путь к файлу: ");
        string path = Console.ReadLine() ?? "";

        try
        {
            string content = File.ReadAllText(path);

            Console.WriteLine("Содержимое файла:");
            Console.WriteLine(content);
        }
        catch (ArgumentNullException)
        {
            Console.WriteLine("Ошибка: Путь к файлу не может быть null.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: Некорректный путь к файлу. {ex.Message}");
        }
        catch (PathTooLongException)
        {
            Console.WriteLine("Ошибка: Указанный путь или имя файла слишком длинные.");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("Ошибка: Указанный каталог не найден (возможно, неверный диск).");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Ошибка: Файл не найден по пути: {path}");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Ошибка: Доступ запрещён. У вас нет прав на чтение этого файла или путь указывает на папку.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка ввода-вывода: {ex.Message}");
        }
        catch (NotSupportedException)
        {
            Console.WriteLine("Ошибка: Путь имеет неверный формат.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }
    }
}
*/

using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

class Task13
{
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("--- Загрузка файла из Интернета ---");
        Console.Write("Введите URL файла (например, http://.../image.png): ");
        string url = Console.ReadLine() ?? "";
        string defaultFileName = "downloaded_file";
        if (Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) && !string.IsNullOrEmpty(uri.Segments.Last()))
        {
            defaultFileName = uri.Segments.Last().Trim('/');
        }

        Console.Write($"Введите имя для сохранения (по умолчанию '{defaultFileName}'): ");
        string fileName = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(fileName))
        {
            fileName = defaultFileName;
        }

        try
        {
            Console.WriteLine("Загрузка началась...");
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "CSharp-Downloader");
                byte[] fileBytes = await client.GetByteArrayAsync(url);
                await File.WriteAllBytesAsync(fileName, fileBytes);
                Console.WriteLine($"\nУспех! Файл сохранен как: {Path.GetFullPath(fileName)}");
                Console.WriteLine($"Размер файла: {fileBytes.Length} байт.");
            }
        }
        catch (UriFormatException)
        {
            Console.WriteLine("Ошибка: Введен некорректный URL адрес.");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Сетевая ошибка при скачивании: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Детали: {ex.InnerException.Message}");
            }
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("Ошибка: Время ожидания запроса истекло (таймаут).");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка доступа: Нет прав на запись файла '{fileName}'. Попробуйте другое имя или запустите от имени администратора.");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine($"Ошибка: Папка для сохранения файла '{fileName}' не найдена.");
        }
        catch (PathTooLongException)
        {
            Console.WriteLine("Ошибка: Имя файла или путь слишком длинные.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка ввода-вывода при сохранении файла: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}