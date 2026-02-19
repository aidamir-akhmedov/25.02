using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Box<T>
{
    private readonly T _content;
    public const string Purpose = "Storage";

    public Box(T content)
    {
        _content = content;
    }

    public T GetContentOrDefault(T defaultValue)
    {
        if (_content == null)
            return defaultValue;

        if (typeof(T).IsValueType && _content.Equals(default(T)))
            return defaultValue;

        return _content;
    }

    public override string ToString()
    {
        return "Box: " + (_content?.ToString() ?? "empty");
    }
}


public class Shape
{
    public readonly string Color;

    public Shape(string color)
    {
        Color = color ?? "Unknown";
    }

    public virtual double GetArea() => 0;
}

public class Circle : Shape
{
    public readonly double Radius;

    public Circle(string color, double radius) : base(color)
    {
        Radius = radius;
    }

    public override double GetArea() => Math.PI * Radius * Radius;
}

public class Rectangle : Shape
{
    public readonly double Width;
    public readonly double Height;

    public Rectangle(string color, double width, double height) : base(color)
    {
        Width = width;
        Height = height;
    }

    public override double GetArea() => Width * Height;
}

public abstract class Vehicle
{
    public const int MaxSpeedLimit = 300;
    public readonly int Speed;

    protected Vehicle(int speed)
    {
        Speed = speed > MaxSpeedLimit ? MaxSpeedLimit : speed;
    }

    public abstract string GetInfo();
}

public class Car : Vehicle
{
    public string FuelType;

    public Car(int speed, string fuelType) : base(speed)
    {
        FuelType = fuelType;
    }

    public override string GetInfo() => $"Car: speed {Speed}, fuel: {FuelType}";
}

public class Bicycle : Vehicle
{
    public bool HasGears;

    public Bicycle(int speed, bool hasGears) : base(speed)
    {
        HasGears = hasGears;
    }

    public override string GetInfo() => $"Bicycle: speed {Speed}, gears: {(HasGears ? "yes" : "no")}";
}

public static class VehicleHelper
{
    public static void PrintInfo<T>(T vehicle) where T : Vehicle
    {
        Console.WriteLine(vehicle.GetInfo());
    }
}

public class Worker
{
    public readonly string Name;
    public readonly decimal BasePay;

    public Worker(string name, decimal basePay)
    {
        Name = name;
        BasePay = basePay;
    }

    public virtual decimal CalculatePay(int hoursWorked) => BasePay * hoursWorked;
}

public class Manager : Worker
{
    public readonly decimal Bonus;

    public Manager(string name, decimal basePay, decimal bonus) : base(name, basePay)
    {
        Bonus = bonus;
    }

    public override decimal CalculatePay(int hoursWorked) => base.CalculatePay(hoursWorked) + Bonus;
}

public class Intern : Worker
{
    public Manager? Mentor;

    public Intern(string name, decimal basePay) : base(name, basePay) { }

    public override decimal CalculatePay(int hoursWorked)
    {
        if (Mentor != null)
            return base.CalculatePay(hoursWorked) + 0.2m * Mentor.CalculatePay(hoursWorked);

        return base.CalculatePay(hoursWorked);
    }
}


public abstract class Storage<TKey, TValue>
{
    public const int DefaultCapacity = 10;
    protected readonly Dictionary<TKey, TValue> _items = new Dictionary<TKey, TValue>();

    public abstract void Add(TKey key, TValue value);

    public virtual TValue? Get(TKey key)
    {
        return _items.TryGetValue(key, out TValue? value) ? value : default;
    }
}

public class StringKeyedStorage<TValue> : Storage<string, TValue>
{
    public override void Add(string key, TValue value)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));

        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be empty or whitespace");

        if (_items.Count >= DefaultCapacity)
            throw new InvalidOperationException("Storage is full");

        _items[key] = value;
    }
}

public abstract class Comparator<T>
{
    public abstract int Compare(T x, T y);
}

public class IntComparator : Comparator<int>
{
    public override int Compare(int x, int y) => x.CompareTo(y);
}

public class StringLengthComparator : Comparator<string>
{
    public override int Compare(string x, string y) => x.Length.CompareTo(y.Length);
}

public class Pair<T>
{
    public readonly T First;
    public readonly T Second;

    public Pair(T first, T second)
    {
        First = first;
        Second = second;
    }

    public T GetLarger(Comparator<T> comparator)
    {
        return comparator.Compare(First, Second) >= 0 ? First : Second;
    }
}


public abstract class Logger
{
    public readonly string Name;
    public const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

    protected Logger(string name)
    {
        Name = name;
    }

    public abstract void Log(string message);
}

public class ConsoleLogger : Logger
{
    public ConsoleLogger(string name) : base(name) { }

    public override void Log(string message)
    {
        Console.WriteLine($"[{Name}] {message}");
    }
}

public class FileLogger : Logger
{
    public FileLogger(string name) : base(name) { }

    public override void Log(string message)
    {
        string fileName = $"{Name}_{DateTime.Now:yyyyMMdd}.log";
        File.AppendAllText(fileName, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}\n");
    }
}

public class TimestampLogger<T> : Logger where T : Logger
{
    private readonly T _inner;

    public TimestampLogger(T inner) : base(inner?.Name ?? "Timestamped")
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public override void Log(string message)
    {
        string timestamp = DateTime.Now.ToString(DateTimeFormat);
        _inner.Log($"[{timestamp}] {message}");
    }
}

public abstract class Figure
{
    public readonly string Color;

    protected Figure(string color)
    {
        Color = color;
    }

    public abstract double GetArea();
}

public abstract class FigureComparator
{
    public abstract int Compare(Figure a, Figure b);
}

public class AreaComparator : FigureComparator
{
    public override int Compare(Figure a, Figure b)
    {
        return a.GetArea().CompareTo(b.GetArea());
    }
}

public static class FigureHelper
{
    public static T? FindMax<T>(T[] items, FigureComparator comparator) where T : Figure
    {
        if (items == null || items.Length == 0)
            return null;

        T max = items[0];
        for (int i = 1; i < items.Length; i++)
        {
            if (comparator.Compare(items[i], max) > 0)
                max = items[i];
        }
        return max;
    }
}

public class Stack<T> where T : class
{
    public const int DefaultSize = 10;
    private readonly T[] _items;
    private int _top = 0;

    public Stack(int size = DefaultSize)
    {
        _items = new T[size];
    }

    public void Push(T item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        if (_top >= _items.Length)
            throw new InvalidOperationException("Stack is full");

        _items[_top++] = item;
    }

    public T? Pop()
    {
        if (_top == 0)
            return null;

        return _items[--_top];
    }

    public T? Peek()
    {
        if (_top == 0)
            return null;

        return _items[_top - 1];
    }

    public override string ToString()
    {
        if (_top == 0)
            return "Stack: empty";

        var elements = new string[_top];
        for (int i = 0; i < _top; i++)
            elements[i] = _items[i]?.ToString() ?? "null";

        return "Stack: " + string.Join(", ", elements);
    }
}

public class Person
{
    public string Name { get; set; }
    public Person(string name) => Name = name;
    public override string ToString() => Name;
}

public class LibraryItem
{
    public readonly Guid Id;
    public readonly string Title;
    public string? Description { get; set; }

    public LibraryItem(string title)
    {
        if (string.IsNullOrEmpty(title))
            throw new ArgumentException("Title cannot be empty");

        Id = Guid.NewGuid();
        Title = title;
    }

    public virtual string GetInfo() => $"{Title} (ID: {Id})";
}

public class Book : LibraryItem
{
    public readonly string Author;

    public Book(string title, string author) : base(title)
    {
        Author = author;
    }

    public override string GetInfo() => $"{Title} by {Author} (ID: {Id})";
}

public class Magazine : LibraryItem
{
    public readonly int IssueNumber;

    public Magazine(string title, int issueNumber) : base(title)
    {
        IssueNumber = issueNumber;
    }

    public override string GetInfo() => $"{Title}, Issue #{IssueNumber} (ID: {Id})";
}

public abstract class Catalog<T> where T : LibraryItem
{
    public const int MaxItems = 1000;
    protected readonly Dictionary<Guid, T> _items = new Dictionary<Guid, T>();

    public abstract void Add(T item);

    public virtual T? FindById(Guid id)
    {
        return _items.TryGetValue(id, out T? item) ? item : null;
    }
}

public class LibraryCatalog<T> : Catalog<T> where T : LibraryItem
{
    public override void Add(T item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        if (_items.ContainsKey(item.Id))
            throw new InvalidOperationException($"Item with ID {item.Id} already exists");

        if (_items.Count >= MaxItems)
            throw new InvalidOperationException("Catalog is full");

        _items[item.Id] = item;
    }
}

public static class CatalogExtensions
{
    public static Book[] FindBooksByAuthor(Catalog<Book> catalog, string author)
    {
        var result = new List<Book>();

        foreach (var item in catalog._items.Values)
        {
            if (item.Author == author)
                result.Add(item);
        }

        return result.ToArray();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 1");
        Box<int> box1 = new Box<int>(42);
        Box<int> box2 = new Box<int>(0);
        Box<string> box3 = new Box<string>("Hello");
        Box<string> box4 = new Box<string>(null);

        Console.WriteLine(box1);
        Console.WriteLine($"GetContentOrDefault: {box1.GetContentOrDefault(100)}");
        Console.WriteLine(box2);
        Console.WriteLine($"GetContentOrDefault: {box2.GetContentOrDefault(100)}");
        Console.WriteLine(box3);
        Console.WriteLine(box4);

        Console.WriteLine("\nЗадача 2");
        Shape[] shapes = {
            new Circle("Red", 5),
            new Rectangle("Blue", 4, 6),
            new Circle("Green", 3),
            new Rectangle("Yellow", 2, 8)
        };

        foreach (var shape in shapes)
        {
            Console.WriteLine($"Color: {shape.Color}, Area: {shape.GetArea():F2}");
        }

        Console.WriteLine("\nЗадача 3");
        Car car = new Car(250, "Petrol");
        Bicycle bike = new Bicycle(30, true);

        VehicleHelper.PrintInfo(car);
        VehicleHelper.PrintInfo(bike);

        Console.WriteLine("\nЗадача 4");
        Manager manager = new Manager("Иван", 1000, 5000);
        Intern intern1 = new Intern("Петр", 500);
        Intern intern2 = new Intern("Мария", 500) { Mentor = manager };

        Worker[] workers = { manager, intern1, intern2 };
        int hours = 160;
        foreach (var worker in workers)
        {
            Console.WriteLine($"{worker.Name}: {worker.CalculatePay(hours)} руб.");
        }

        Console.WriteLine("\nЗадача 5");
        var storage = new StringKeyedStorage<int>();
        storage.Add("one", 1);
        storage.Add("two", 2);
        Console.WriteLine($"Get 'one': {storage.Get("one")}");
        Console.WriteLine($"Get 'three': {storage.Get("three")}");

        try
        {
            storage.Add(null, 3);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\nЗадача 6");
        Pair<int> intPair = new Pair<int>(10, 20);
        Console.WriteLine($"Larger int: {intPair.GetLarger(new IntComparator())}");

        Pair<string> stringPair = new Pair<string>("short", "very long string");
        Console.WriteLine($"Larger by length: {stringPair.GetLarger(new StringLengthComparator())}");

        Console.WriteLine("\nЗадача 7");
        var consoleLogger = new ConsoleLogger("Test");
        var timestampedLogger = new TimestampLogger<ConsoleLogger>(consoleLogger);
        timestampedLogger.Log("Test message");

        Console.WriteLine("\nЗадача 8");
        Figure[] figures = {
            new Circle("Red", 5),
            new Rectangle("Blue", 4, 6),
            new Circle("Green", 3),
            new Rectangle("Yellow", 2, 8)
        };

        Figure maxFigure = FigureHelper.FindMax(figures, new AreaComparator());
        Console.WriteLine($"Max area: {maxFigure?.GetArea():F2}, Color: {maxFigure?.Color}");

        Console.WriteLine("\nЗадача 9");
        Stack<string> stringStack = new Stack<string>(5);
        stringStack.Push("first");
        stringStack.Push("second");
        stringStack.Push("third");
        Console.WriteLine(stringStack);
        Console.WriteLine($"Pop: {stringStack.Pop()}");
        Console.WriteLine($"Peek: {stringStack.Peek()}");
        Console.WriteLine(stringStack);

        Stack<Person> personStack = new Stack<Person>();
        personStack.Push(new Person("Alice"));
        personStack.Push(new Person("Bob"));
        Console.WriteLine(personStack);

        Console.WriteLine("\nЗадача 10");
        var catalog = new LibraryCatalog<Book>();

        var book1 = new Book("1984", "George Orwell");
        var book2 = new Book("Animal Farm", "George Orwell");
        var book3 = new Book("Brave New World", "Aldous Huxley");

        catalog.Add(book1);
        catalog.Add(book2);
        catalog.Add(book3);

        var orwellBooks = CatalogExtensions.FindBooksByAuthor(catalog, "George Orwell");
        Console.WriteLine("Books by George Orwell:");
        foreach (var book in orwellBooks)
        {
            Console.WriteLine($"- {book.GetInfo()}");
        }

        try
        {
            catalog.Add(book1);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}