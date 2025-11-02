using System;
using System.Collections.Generic;
using System.IO;

class Sluzhbovets : IComparable<Sluzhbovets>
{
    public int ID { get; set; }
    public string Prizvyshche { get; set; }
    public string Pidrozdil { get; set; }
    public string Posada { get; set; }
    public double Oklad { get; set; }

    public Sluzhbovets(int id, string priz, string pidr, string pos, double ok)
    {
        ID = id;
        Prizvyshche = priz;
        Pidrozdil = pidr;
        Posada = pos;
        Oklad = ok;
    }

    public int CompareTo(Sluzhbovets other)
    {
        return Prizvyshche.CompareTo(other.Prizvyshche);
    }

    public override string ToString()
    {
        return $"ID: {ID}, {Prizvyshche}, {Pidrozdil}, {Posada}, Оклад: {Oklad} грн";
    }
}

class SortByOklad : IComparer<Sluzhbovets>
{
    public int Compare(Sluzhbovets a, Sluzhbovets b)
    {
        return a.Oklad.CompareTo(b.Oklad);
    }
}

class Program
{
    static List<Sluzhbovets> spysok = new List<Sluzhbovets>();
    static string filePath = "sluzhbovci.txt";

    static void Main()
    {
        LoadFromFile();

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1. Додати службовця");
            Console.WriteLine("2. Переглянути список");
            Console.WriteLine("3. Видалити службовця");
            Console.WriteLine("4. Знайти службовця");
            Console.WriteLine("5. Сортувати за прізвищем");
            Console.WriteLine("6. Сортувати за окладом");
            Console.WriteLine("7. Вихід");
            Console.Write("Оберіть дію: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddSluzhbovets();
                    break;
                case "2":
                    ShowAll();
                    break;
                case "3":
                    RemoveSluzhbovets();
                    break;
                case "4":
                    SearchSluzhbovets();
                    break;
                case "5":
                    SortByPrizvyshche();
                    break;
                case "6":
                    SortByOkladMethod();
                    break;
                case "7":
                    SaveToFile();
                    Console.WriteLine("Дані збережено. Вихід...");
                    return;
                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }
        }
    }

    static void AddSluzhbovets()
    {
        Console.Write("Введіть ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Введіть прізвище: ");
        string priz = Console.ReadLine();

        Console.Write("Введіть підрозділ: ");
        string pidr = Console.ReadLine();

        Console.Write("Введіть посаду: ");
        string pos = Console.ReadLine();

        Console.Write("Введіть оклад: ");
        double ok = double.Parse(Console.ReadLine());

        spysok.Add(new Sluzhbovets(id, priz, pidr, pos, ok));
        Console.WriteLine("Службовця додано!");
    }

    static void ShowAll()
    {
        if (spysok.Count == 0)
        {
            Console.WriteLine("Список порожній!");
            return;
        }

        Console.WriteLine("=== Список службовців ===");
        foreach (var s in spysok)
            Console.WriteLine(s);

        Console.WriteLine($"\nВсього службовців: {spysok.Count}");
        double suma = 0;
        foreach (var s in spysok)
            suma += s.Oklad;

        Console.WriteLine($"Загальна сума окладів: {suma} грн");
    }

    static void RemoveSluzhbovets()
    {
        Console.Write("Введіть прізвище службовця для видалення: ");
        string priz = Console.ReadLine();

        var found = spysok.Find(s => s.Prizvyshche == priz);
        if (found != null)
        {
            spysok.Remove(found);
            Console.WriteLine("Службовця видалено.");
        }
        else
            Console.WriteLine("Службовця не знайдено.");
    }

    static void SearchSluzhbovets()
    {
        Console.Write("Введіть прізвище службовця для пошуку: ");
        string priz = Console.ReadLine();

        var found = spysok.Find(s => s.Prizvyshche == priz);
        if (found != null)
            Console.WriteLine("Знайдено: " + found);
        else
            Console.WriteLine("Службовця не знайдено.");
    }

    static void SortByPrizvyshche()
    {
        spysok.Sort();
        Console.WriteLine("Відсортовано за прізвищем:");
        ShowAll();
    }

    static void SortByOkladMethod()
    {
        spysok.Sort(new SortByOklad());
        Console.WriteLine("Відсортовано за окладом:");
        ShowAll();
    }

    static void SaveToFile()
    {
        using (StreamWriter sw = new StreamWriter(filePath))
        {
            foreach (var s in spysok)
                sw.WriteLine($"{s.ID};{s.Prizvyshche};{s.Pidrozdil};{s.Posada};{s.Oklad}");
        }
    }

    static void LoadFromFile()
    {
        if (!File.Exists(filePath)) return;

        foreach (var line in File.ReadAllLines(filePath))
        {
            var parts = line.Split(';');
            if (parts.Length == 5)
            {
                int id = int.Parse(parts[0]);
                string priz = parts[1];
                string pidr = parts[2];
                string pos = parts[3];
                double ok = double.Parse(parts[4]);
                spysok.Add(new Sluzhbovets(id, priz, pidr, pos, ok));
            }
        }
    }
}
