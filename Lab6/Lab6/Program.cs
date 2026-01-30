using System;
using System.Collections.Generic;



namespace Lab6
{
    internal class Program
    {
        

        static void Main(string[] args)
        {
            //int? a = null;
            //if (a.HasValue)
            //{
            //    a = a.Value;
            //    Console.WriteLine($"Value of a: {a.Value}");
            //}
            //else
            //{
            //    Console.WriteLine("a is null");
            //}

            //    Console.WriteLine(Sum(5, 3));        
            //    Console.WriteLine(Sum(null, 10));    



            //double? a = null;
            //try
            //{
            //    a = double.Parse(Console.ReadLine());
            //}
            //catch
            //{
            //    Console.WriteLine("Imtahan vermeyib");
            //}
            //if (a == null)
            //{

            //}
            //else if (a < 51)
            //{
            //    Console.WriteLine("Kesildiniz");
            //}
            //else if (a >= 51 && a < 71)
            //{
            //    Console.WriteLine("Kafi");
            //}
            //else if (a >= 71 && a <= 90) 
            //{
            //    Console.WriteLine("Yaxsi");
            //}
            //else if (a >= 91 && a <= 100)
            //{
            //    Console.WriteLine("Ela");
            //}
            //else
            //{
            //    Console.WriteLine("Duzgun qiymet daxil edin");
            //}

            //List<Customer> customers = new List<Customer>
            //{
            //    new Customer { Name = "Ali", Surname = "Hesenov", Age = 25 },
            //    new Customer { Name = "Aysel", Surname = "Quliyeva", Age = null },
            //    new Customer { Name = "Murad", Surname = "Rzayev",   Age = 32 },
            //    new Customer {Name = "Nigar", Surname = "Eliyeva", Age = null},
            //    new Customer { Name = "Elvin", Surname = "Memmedov", Age = 28 },
            //    new Customer {Name = "Leyla", Surname = "Kerimova", Age = 40}
            //};


            //var age = customers
            //    .Where(c => c.Age.HasValue)
            //    .ToList();

            //foreach (var c in age)
            //{
            //    Console.WriteLine($"{c.Name} {c.Surname} - {c.Age}");
            //}

            //Console.WriteLine();

            //var agenull = customers.Count(c => !c.Age.HasValue);
            //Console.WriteLine(agenull);

            //Console.WriteLine();

            //var avgage = customers
            //    .Where(c => c.Age.HasValue)
            //    .Average(c => c.Age.Value);
            //Console.WriteLine($"Customers average: {avgage}");

            //try
            //{
            //    Console.WriteLine("Birinci ededi daxil edin: ");
            //    int a = int.Parse(Console.ReadLine());

            //    Console.WriteLine("Ikinci ededi daxil edin: ");
            //    int b = int.Parse(Console.ReadLine());

            //    int c = a / b;
            //    Console.WriteLine($"Netice: {c}");
            //}
            //catch (DivideByZeroException)
            //{
            //    Console.WriteLine("0-a bolme aparila bilmez");
            //}



            //Console.WriteLine("Yasi daxil edin: ");
            //string input = Console.ReadLine();


            //try
            //{  
            //    int a = int.Parse(input);

            //}
            //catch (FormatException)
            //{
            //    Console.WriteLine("Yas reqem formatinda olmalidir!");
            //}
            //finally
            //{
            //    Console.WriteLine("Emeliyyat basa catdi!");
            //}




            //BankAccount account = new BankAccount("AZ123456", 500);

            //try
            //{
            //    account.Money(700);
            //}
            //catch (InsufficientFundsException ex)
            //{
            //    Console.WriteLine(ex.Message);

            //}



            //    Console.Write("Fayl adını daxil edin: ");
            //    string fileName = Console.ReadLine();

            //    try
            //    {
            //        try 
            //        {
            //            string text = File.ReadAllText(fileName);
            //            Console.WriteLine("Faylın məzmunu:");
            //            Console.WriteLine(text);
            //        }
            //        catch (FileNotFoundException ex)
            //        {
            //            LogException(ex);
            //            Console.WriteLine("Xəta: Fayl tapılmadı!");
            //        }
            //        catch (UnauthorizedAccessException ex)
            //        {
            //            LogException(ex);
            //            Console.WriteLine("Xəta: Fayla giriş icazəniz yoxdur!");
            //        }
            //        catch (IOException ex)
            //        {
            //            LogException(ex);
            //            Console.WriteLine("Xəta: IO xətası baş verdi!");
            //        }
            //    }
            //    catch (Exception ex) 
            //    {
            //        LogException(ex);
            //        Console.WriteLine("Gözlənilməz xəta baş verdi!");
            //    }
            //}

            //static void LogException(Exception ex)
            //{
            //    File.AppendAllText(
            //        "error.log",
            //        $"{DateTime.Now} | {ex.GetType().Name} | {ex.Message}{Environment.NewLine}"
            //    );
            //}



            //Animal[] animals = new Animal[]
            //{
            //new Dog("Rex"),
            //new Cat("Mişi"),
            //new Dog("Şarik"),
            //new Cat("Pişik")
            //};

            //foreach (Animal animal in animals)
            //{
            //    animal.MakeSound();
            //}



            //Dog myDog = new Dog("Bobik");
            //Cat myCat = new Cat("Cırtdan");

            //myDog.MakeSound();
            //myCat.MakeSound();


            //List<Shape> shapes = new List<Shape>
            //{
            //new Rectangle(5, 10),
            //new Circle(7),
            //new Triangle(3, 4, 5),
            //new Rectangle(8, 8),
            //new Circle(3.5),
            //new Triangle(6, 8, 10)
            //};


            //foreach (Shape shape in shapes)
            //{
            //    shape.DisplayInfo();
            //}

            //Console.WriteLine("\n" + new string('═', 40));
            //Console.WriteLine("Ümumi statistika:");
            //Console.WriteLine(new string('═', 40));

            //double totalArea = 0;
            //double totalPerimeter = 0;

            //foreach (Shape shape in shapes)
            //{
            //    totalArea += shape.CalculateArea();
            //    totalPerimeter += shape.CalculatePerimeter();
            //}

            //Console.WriteLine($"Ümumi sahe: {totalArea:F2}");
            //Console.WriteLine($"Ümumi perimetr: {totalPerimeter:F2}");
            //Console.WriteLine($"Fiqurlarin sayi: {shapes.Count}");


            //Action<string> printUpperCaseLambda = text =>
            //{
            //    Console.WriteLine(text.ToUpper());
            //};

            //Console.WriteLine("2. Lambda expression ilə:");
            //printUpperCaseLambda("hello world");
            //printUpperCaseLambda("action delegate example");

            //Console.WriteLine("\n" + new string('-', 40) + "\n");


            //Func<int, int, int> add = (a, b) => a + b;
            //Func<int, int, int> subtract = (a, b) => a - b;
            //Func<int, int, int> divide = (a, b) => b != 0 ? a / b : 0;
            //Func<int, int, int> multiply = (a, b) => a * b;

            //Console.WriteLine("2. Digər əməliyyatlar:");
            //int x = 20, y = 5;
            //Console.WriteLine($"{x} + {y} = {add(x, y)}");
            //Console.WriteLine($"{x} - {y} = {subtract(x, y)}");
            //Console.WriteLine($"{x} × {y} = {multiply(x, y)}");
            //Console.WriteLine($"{x} ÷ {y} = {divide(x, y)}");

            //Console.WriteLine("\n" + new string('-', 40) + "\n");



           // List<int> numbers = new List<int>();
           // for (int i = 1; i <= 20; i++)
           // {
           //     numbers.Add(i);
           // }

           // Console.WriteLine("Orijinal list:");
           // Console.WriteLine(string.Join(", ", numbers));
           // Console.WriteLine("\n" + new string('-', 40) + "\n");

            
           // Predicate<int> isEven = number => number % 2 == 0;         
           // Predicate<int> isOdd = number => number % 2 != 0;
           // List<int> evenNumbers = numbers.FindAll(isEven);
           // List<int> oddNumbers = numbers.FindAll(isOdd);

  
            
           // Console.WriteLine(new string('=', 40));
           // Console.WriteLine($"Sayi: {evenNumbers.Count}");
           // Console.WriteLine($"ededler: {string.Join(", ", evenNumbers)}");
        
           //Console.WriteLine("\n" + new string('-', 40) + "\n");

           // Console.WriteLine(new string('=', 40));
           // Console.WriteLine($"Sayi: {oddNumbers.Count}");
           // Console.WriteLine($"ededler: {string.Join(", ", oddNumbers)}");
        

           // Console.WriteLine("\n" + new string('=', 40) + "\n");



        }

        //static int Sum(int? a, int? b)
        //{
        //    int A = a ?? 0;
        //    int B = b ?? 0;

        //    return A + B;
        //} 

    }

}
