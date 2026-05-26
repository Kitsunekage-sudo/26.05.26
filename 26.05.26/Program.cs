using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Завдання 1
        DrawSquare(5, '*');

        Console.WriteLine();

        // Завдання 2
        Console.WriteLine(IsPalindrome(1221)); // true
        Console.WriteLine(IsPalindrome(7854)); // false

        Console.WriteLine();

        // Завдання 3
        int[] originalArray = { 1, 2, 6, -1, 88, 7, 6 };
        int[] filterArray = { 6, 88, 7 };

        int[] result = FilterArray(originalArray, filterArray);

        Console.WriteLine("Результат фільтрації:");
        foreach (int number in result)
        {
            Console.Write(number + " ");
        }

        Console.WriteLine("\n");

        // Завдання 4
        Website website = new Website();
        website.InputData();
        website.PrintData();

        Console.WriteLine();

        // Завдання 5
        Magazine magazine = new Magazine();
        magazine.InputData();
        magazine.PrintData();

        Console.WriteLine();

        // Завдання 6
        Store store = new Store();
        store.InputData();
        store.PrintData();
    }

    // Завдання 1
    static void DrawSquare(int sideLength, char symbol)
    {
        for (int i = 0; i < sideLength; i++)
        {
            for (int j = 0; j < sideLength; j++)
            {
                Console.Write(symbol + " ");
            }

            Console.WriteLine();
        }
    }

    // Завдання 2
    static bool IsPalindrome(int number)
    {
        string text = number.ToString();

        for (int i = 0; i < text.Length / 2; i++)
        {
            if (text[i] != text[text.Length - 1 - i])
            {
                return false;
            }
        }

        return true;
    }

    // Завдання 3
    static int[] FilterArray(int[] originalArray, int[] filterArray)
    {
        List<int> result = new List<int>();

        foreach (int number in originalArray)
        {
            bool found = false;

            foreach (int filterNumber in filterArray)
            {
                if (number == filterNumber)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                result.Add(number);
            }
        }

        return result.ToArray();
    }
}

// Завдання 4
class Website
{
    private string name;
    private string path;
    private string description;
    private string ipAddress;

    public void InputData()
    {
        Console.WriteLine("Введіть назву сайту:");
        name = Console.ReadLine();

        Console.WriteLine("Введіть шлях до сайту:");
        path = Console.ReadLine();

        Console.WriteLine("Введіть опис сайту:");
        description = Console.ReadLine();

        Console.WriteLine("Введіть IP-адресу сайту:");
        ipAddress = Console.ReadLine();
    }

    public void PrintData()
    {
        Console.WriteLine("Інформація про веб-сайт:");
        Console.WriteLine($"Назва сайту: {name}");
        Console.WriteLine($"Шлях до сайту: {path}");
        Console.WriteLine($"Опис сайту: {description}");
        Console.WriteLine($"IP-адреса сайту: {ipAddress}");
    }

    public string GetName()
    {
        return name;
    }

    public void SetName(string name)
    {
        this.name = name;
    }

    public string GetPath()
    {
        return path;
    }

    public void SetPath(string path)
    {
        this.path = path;
    }

    public string GetDescription()
    {
        return description;
    }

    public void SetDescription(string description)
    {
        this.description = description;
    }

    public string GetIpAddress()
    {
        return ipAddress;
    }

    public void SetIpAddress(string ipAddress)
    {
        this.ipAddress = ipAddress;
    }
}

// Завдання 5
class Magazine
{
    private string name;
    private int year;
    private string description;
    private string phone;
    private string email;

    public void InputData()
    {
        Console.WriteLine("Введіть назву журналу:");
        name = Console.ReadLine();

        Console.WriteLine("Введіть рік заснування:");
        year = int.Parse(Console.ReadLine());

        Console.WriteLine("Введіть опис журналу:");
        description = Console.ReadLine();

        Console.WriteLine("Введіть контактний телефон:");
        phone = Console.ReadLine();

        Console.WriteLine("Введіть email:");
        email = Console.ReadLine();
    }

    public void PrintData()
    {
        Console.WriteLine("Інформація про журнал:");
        Console.WriteLine($"Назва журналу: {name}");
        Console.WriteLine($"Рік заснування: {year}");
        Console.WriteLine($"Опис журналу: {description}");
        Console.WriteLine($"Контактний телефон: {phone}");
        Console.WriteLine($"Email: {email}");
    }

    public string GetName()
    {
        return name;
    }

    public void SetName(string name)
    {
        this.name = name;
    }

    public int GetYear()
    {
        return year;
    }

    public void SetYear(int year)
    {
        this.year = year;
    }

    public string GetDescription()
    {
        return description;
    }

    public void SetDescription(string description)
    {
        this.description = description;
    }

    public string GetPhone()
    {
        return phone;
    }

    public void SetPhone(string phone)
    {
        this.phone = phone;
    }

    public string GetEmail()
    {
        return email;
    }

    public void SetEmail(string email)
    {
        this.email = email;
    }
}

// Завдання 6
class Store
{
    private string name;
    private string address;
    private string description;
    private string phone;
    private string email;

    public void InputData()
    {
        Console.WriteLine("Введіть назву магазину:");
        name = Console.ReadLine();

        Console.WriteLine("Введіть адресу магазину:");
        address = Console.ReadLine();

        Console.WriteLine("Введіть опис профілю магазину:");
        description = Console.ReadLine();

        Console.WriteLine("Введіть контактний телефон:");
        phone = Console.ReadLine();

        Console.WriteLine("Введіть email:");
        email = Console.ReadLine();
    }

    public void PrintData()
    {
        Console.WriteLine("Інформація про магазин:");
        Console.WriteLine($"Назва магазину: {name}");
        Console.WriteLine($"Адреса: {address}");
        Console.WriteLine($"Опис профілю магазину: {description}");
        Console.WriteLine($"Контактний телефон: {phone}");
        Console.WriteLine($"Email: {email}");
    }

    public string GetName()
    {
        return name;
    }

    public void SetName(string name)
    {
        this.name = name;
    }

    public string GetAddress()
    {
        return address;
    }

    public void SetAddress(string address)
    {
        this.address = address;
    }

    public string GetDescription()
    {
        return description;
    }

    public void SetDescription(string description)
    {
        this.description = description;
    }

    public string GetPhone()
    {
        return phone;
    }

    public void SetPhone(string phone)
    {
        this.phone = phone;
    }

    public string GetEmail()
    {
        return email;
    }

    public void SetEmail(string email)
    {
        this.email = email;
    }
}
