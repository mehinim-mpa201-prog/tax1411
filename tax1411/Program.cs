//using System;
//using System.Collections.Generic;
//tax1
//public interface IPayment
//{
//    void Pay(decimal amount);
//    string GetPaymentInfo();
//}
//public class CardPayment : IPayment
//{
//    string cardNumber;

//    public CardPayment(string cardNumber)
//    {
//        this.cardNumber = cardNumber;
//    }

//    public void Pay(decimal amount)
//    {
//        Console.WriteLine($"{amount} azn meblegi kartla odenildi.  Kartin nomresi: {cardNumber}");
//    }

//    public string GetPaymentInfo()
//    {
//        return $"kart odenisi, kart nomresi: {cardNumber}";
//    }
//}

//public class CashPayment : IPayment
//{
//    string cashierName;

//    public CashPayment(string cashierName)
//    {
//        this.cashierName = cashierName;
//    }

//    public void Pay(decimal amount)
//    {
//        Console.WriteLine($"{amount} azn meblegi nagd odenildi. kassirin adi: {cashierName}");
//    }

//    public string GetPaymentInfo()
//    {
//        return $"nagd odenish, kassir: {cashierName}";
//    }
//}
//public class Program
//{
//    public static void Main()
//    {
//        List<IPayment> payments = new List<IPayment>();
//        payments.Add(new CardPayment("4098-5844-9471-5673"));
//        payments.Add(new CashPayment("Elchin"));
//        foreach (var payment in payments)
//        {
//            payment.Pay(101.75m);
//            Console.WriteLine(payment.GetPaymentInfo());
//        }
//    }
//}

//using System;
//using System.Collections.Generic;

//tax2
//public interface IRepository<T>
//{
//    void Add(T item);       
//    void Remove(T item);    
//    List<T> GetAll();        
//}

//public class InMemoryRepository<T> : IRepository<T>
//{
//    private List<T> _items = new List<T>();  

//    public void Add(T item)
//    {
//        _items.Add(item);  //elave edilme
//        Console.WriteLine($"yeni obyekt elave edildi: {item}");
//    }

//    public void Remove(T item)
//    {
//        _items.Remove(item);  //silinme
//        Console.WriteLine($"Obyekt silindi: {item}");
//    }

//    public List<T> GetAll()
//    {
//        return _items;  
//    }
//}

//public class Student
//{
//    public string Name { get; set; }
//    public int Age { get; set; }

//    public Student(string name, int age)
//    {
//        Name = name;
//        Age = age;
//    }
//    public override string ToString()
//    {
//        return $"student: {Name}, age: {Age}";
//    }
//}

//public class Program
//{
//    public static void Main()
//    {

//        IRepository<Student> studentRepository = new InMemoryRepository<Student>();


//        Student student1 = new Student("Mehin", 27);
//        Student student2 = new Student("Haifa", 21);
//        Student student3 = new Student("Aysel", 19);


//        studentRepository.Add(student1);
//        studentRepository.Add(student2);
//        studentRepository.Add(student3);


//        Console.WriteLine("\nbutun sutdentler:");
//        foreach (var student in studentRepository.GetAll())
//        {
//            Console.WriteLine(student);
//        }

//        studentRepository.Remove(student2);

//        Console.WriteLine("\nstudentler silindikden sonra:");
//        foreach (var student in studentRepository.GetAll())
//        {
//            Console.WriteLine(student);
//        }
//    }
//}


using System;
using System.Collections.Generic;
using System.Linq;

namespace Delegate
{
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }

    public delegate bool ProductFilter(Product product);
    public class Program
    {
        public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
        {
            List<Product> filteredProducts = new List<Product>();

            foreach (var product in products)
            {
                if (filter(product))
                {
                    filteredProducts.Add(product);
                }
            }

            return filteredProducts;
        }

        static void Main(string[] args)
        {
            List<Product> products = new List<Product>
            {
                new Product("komputer", 1550),
                new Product("iphone", 2700),
                new Product("planshet", 700),
                new Product("applewatch", 750),
                new Product("airpods", 150)
            };

         
            ProductFilter bahaliFilter = p => p.Price > 500;

            
            ProductFilter iphoneFilter = p => p.Name.Contains("iphone");

           
            ProductFilter kasibFilter = p => p.Price < 300;

            var bahaliProducts = FilterProducts(products, bahaliFilter);
            var iphoneProducts = FilterProducts(products, iphoneFilter);
            var kasibProducts = FilterProducts(products, kasibFilter);

            Console.WriteLine("Bahali Products (Price > 500):");
            foreach (var product in bahaliProducts)
            {
                Console.WriteLine($"- {product.Name}: ${product.Price}");
            }

            Console.WriteLine("\nProducts containing 'iphone':");
            foreach (var product in iphoneProducts)
            {
                Console.WriteLine($"- {product.Name}: ${product.Price}");
            }

            Console.WriteLine("\nKasib Products (Price < 300):");
            foreach (var product in kasibProducts)
            {
                Console.WriteLine($"- {product.Name}: ${product.Price}");
            }
        }
    }
}
