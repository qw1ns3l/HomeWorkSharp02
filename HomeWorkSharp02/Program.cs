using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp02
{

    // вариант 1 — Точка
    class Point
    {
        public double X, Y, Z;

        public Point() { }

        public Point(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public void MoveBy(double dx, double dy, double dz)
        {
            X += dx;
            Y += dy;
            Z += dz;
        }

        public void Print()
        {
            Console.WriteLine($"Точка: ({X}, {Y}, {Z})");
        }
    }

    // вариант 2 — Пользователь
    class User
    {
        public string LastName, FirstName, MiddleName;
        public int Age;

        public User() { }

        public User(string ln, string fn, string mn, int age)
        {
            LastName = ln;
            FirstName = fn;
            MiddleName = mn;
            Age = age;
        }

        public string GetFullName()
        {
            return $"{LastName} {FirstName} {MiddleName}";
        }
    }

    //вариант 3 — ПК
    class Computer
    {
        public string Model;
        public double Cpu;
        public int Ram;
        public int Hdd;

        public Computer() { }

        public Computer(string model, double cpu, int ram, int hdd)
        {
            Model = model;
            Cpu = cpu;
            Ram = ram;
            Hdd = hdd;
        }

        public string Info()
        {
            return $"ПК: {Model}, CPU: {Cpu} GHz, RAM: {Ram} GB, HDD: {Hdd} GB";
        }
    }

    // вариант 4 — Ноутбук
    class Laptop
    {
        public string Model;
        public double Cpu;
        public int Ram;
        public int Hdd;
        public double Weight;

        public Laptop() { }

        public Laptop(string model, double cpu, int ram, int hdd, double weight)
        {
            Model = model;
            Cpu = cpu;
            Ram = ram;
            Hdd = hdd;
            Weight = weight;
        }

        public string Info()
        {
            return $"Ноутбук: {Model}, CPU: {Cpu} GHz, RAM: {Ram} GB, HDD: {Hdd} GB, Вес: {Weight} кг";
        }
    }

 
    //вариант 1

    class MethodBook
    {
        private string title;
        private string author;
        private int year;
        private int pages;
        private string publisher;

        public MethodBook(string t, string a, int y, int p, string pub)
        {
            title = t;
            author = a;
            year = y;
            pages = p;
            publisher = pub;
        }

        public string GetTitle() => title;
        public string GetAuthor() => author;

        public string GetInfo()
        {
            return $"Книга: {title}, Автор: {author}, Год: {year}, Страницы: {pages}, Издательство: {publisher}";
        }
    }

    class FeaturesBook
    {
        private string author;
        private int year;
        private int pages;

        public string Title { get; set; } 
        public string Author => author;  
        public string Publisher { get; }  

        public int Year
        {
            get { return year; }
            set { year = value; }
        }

        public int Pages
        {
            get { return pages; }
            set { pages = value; }
        }

        public FeaturesBook(string title, string author, int year, int pages, string publisher)
        {
            Title = title;
            this.author = author;
            this.year = year;
            this.pages = pages;
            Publisher = publisher;
        }

        public string Info
        {
            get
            {
                return $"Книга: {Title}, Автор: {Author}, Год: {Year}, Страницы: {Pages}, Издательство: {Publisher}";
            }
        }
    }

    class Program
    {
        static void Main()
        {

            // точка
            Point p1 = new Point(1, 2, 3);
            p1.MoveBy(1, 1, 1);
            p1.Print();

            // пользователь
            User u1 = new User("Якимов", "Матвей", "Игоревич", 20);
            Console.WriteLine(u1.GetFullName());

            // Пк
            Computer c1 = new Computer("Dell", 3.5, 16, 512);
            Console.WriteLine(c1.Info());

            // ноутбук
            Laptop l1 = new Laptop("HP", 3.2, 8, 256, 2.5);
            Console.WriteLine(l1.Info());

            // книга
            MethodBook mb = new MethodBook("1984", "Оруэлл", 1949, 300, "Penguin");
            Console.WriteLine(mb.GetInfo());

            FeaturesBook fb = new FeaturesBook("Мастер и Маргарита", "Булгаков", 1967, 400, "Эксмо");
            Console.WriteLine(fb.Info);

            Console.ReadLine();
        }
    }
}
