using System;
using System.Security.Cryptography;

namespace Linq
{

    abstract class Figura
    {
        public abstract void GetArea();
        public abstract void GetPerimeter();

        public void Print()
        {
            Console.WriteLine("Hello world");
        }
    }
    //interface IEnumarable
    //{
    //    object current;
    //    void MoveNext();
    //    void Reset();
    //}
    class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public override string ToString()
        {
            return $" {Name}. {Category}";
        }
    }
    class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public override string ToString()
        {
            return $"Product :  {Name}. Age :  {Age} ";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Methods
            string[] soft = { "Blue", "Grey", "Yellow", "Cyan", "Grey", "Yellow" };
            string[] hard = { "Yellow", "Magenta", "White", "Blue" };

            IEnumerable<string> strings;

            ////показує чим перша колекція відрізняється від другої
            //strings = soft.Except(hard);

            ////спільні елементи для двох колекцій
            //strings = soft.Intersect(hard);

            ////об*єднуємо дві колекції без повторень
           // strings = soft.Union(hard);

            //об*єднуємо дві колекції з дублюванням даних
           // strings = soft.Concat(hard);

            //видаляє дублікати
            strings = soft.Distinct();

            foreach (string s in strings)
                Console.WriteLine(s);
            #endregion



            Product[] products = new Product[]
            {
                new Product(){ Name = "Apple", Category = "Food"},
                new Product(){ Name = "Apple", Category = "Food"},
                new Product(){ Name = "Apple", Category = "Food"},
                new Product(){ Name = "Phone", Category = "Tech"},
                new Product(){ Name = "Laptop", Category = "Tech"},
                new Product(){ Name = "Banana", Category = "Food"},
                new Product(){ Name = "Pelmen", Category = "Food"},
            };

            var res = products.Select(product => product);
            foreach (var p in res)
            {
                Console.WriteLine(p);
            }

            var group_product = products.GroupBy(p => p.Category);
            foreach (IGrouping<string,Product> product in group_product)
            {
                Console.Write(product.Key + " - ");
                foreach (Product item in product)
                {
                    Console.Write(item.Name + " ");
                }
                Console.WriteLine();
            }

            int[] numbers = new int[] { 5, -78, 14, 21, -6, 3, 8, -95, 78, 45, 22, 36, 85, 86 };

            List<User> users = new List<User>()
            {
                new User(){Name="Bob", Age = 23},
                new User(){Name="Tom", Age = 8},
                new User(){Name="Bill", Age = 12 }
            };

            var result = numbers.Count();
            Console.WriteLine($"Count = {result}");
            //result = numbers.Where(num=>num % 2 == 0 && num > 0).Count();
            result = numbers.Count(num => num%2== 0 && num > 0);
            Console.WriteLine($"Count = {result}");

            Console.WriteLine(numbers.Sum());
            Console.WriteLine(users.Sum(u=> u.Age));

            Console.WriteLine(numbers.Average());
            Console.WriteLine(users.Average(u => u.Age));

            Console.WriteLine(numbers.Max());
            Console.WriteLine(users.Max(u => u.Age));
            Console.WriteLine(users.Max(u => u.Name));

            Console.WriteLine(numbers.Min());
            Console.WriteLine(users.Min(u => u.Age));
            Console.WriteLine(users.Min(u => u.Name));




            //Linq - Language Integrated Query
            //Linq to Objects  (Ling === Collection)
            //IEnumerable
            //int[] == Array
            /*
             * Linq to Objects
             * Linq to Entities
             * Linq to Sql
             * Linq to DataSet
             */
            //int[] arr = new int[] { 5, -78, 14, 21, -6, 3, 8, -95,78,45,22,36,85,86 };

            /* linque query*/
            //IEnumerable<int> query = from i in 
            //                             arr select i;
            //IEnumerable<int> query = from i in
            //                             arr
            //                         select i*-1;

            //IEnumerable<int> query = from i in arr
            //                         where i%2 == 0
            //                         select i * -1;

            //IEnumerable<int> query = from i in arr
            //                         where i % 2 == 0                                     
            //                         orderby Math.Abs(i) ascending //descending
            //                         select i * -1;

            //Console.WriteLine("Query  array");
            //foreach (var item in query)
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine("\nOriginal array");
            //foreach (var item in arr)
            //{
            //    Console.Write(item+ " ");
            //}


            //Console.WriteLine();

            ////ConvertData() - start;  ConvertData - address
            ///* linque method*/
            ////var result = arr.Select(ConvertData);
            ////var result = arr.Select(delegate(int item) { return item * -1; });
            ////var result = arr.Select(item => { return item * -1; });
            ////var result = arr.Select(item =>  item * -1);
            ////var result = arr.Select(item =>  item);
            ////var result = arr.Select(item =>  item);


            ////filtered
            ////var result = arr.Where(item => item%2 ==0).Select(item =>  item);
            ////foreach (var item in result)
            ////{
            ////    Console.Write(item + " ");
            ////}
            //Console.WriteLine("Method OrderBy");
            ////ordered
            ////var result = arr.Where(item => item % 2 == 0).OrderBy(i => i);
            //var result = arr.Where(item => item % 2 == 0).OrderByDescending(i => i);
            //foreach (var item in result)
            //{
            //    Console.Write(item + " ");
            //}

            //Console.WriteLine();
            //string[] words = { "orange", "blue", "yellow", "black", "pink" };


            ////filtered
            //var res = from word in words
            //          where word.Length == 4
            //          select word;

            ////res = words.Where(word => word.Length == 4).Select(item => item);
            //res = words.Where(word => word.Length == 4);
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}


        }
        static int ConvertData(int item)
        {
            return item*-1;
        }
    }
}
