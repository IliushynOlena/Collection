using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata;

namespace Collection
{

    class User
    {
        private string login;
        private string email;
        private string password;

        public void Print()
        {

        }
        private void SaveToDabase()
        {

        }
    }
    /*
     * Generics
     * Class
     * Structures
     * collection
     * methods
     * interface
     * delegate
     
     */
    class Dictionary
    {
        void AddTranslate() { }

    }
    internal class Program
    {
      
        static void ShowObject<T>(T a)
        {
            Console.WriteLine(a);
        }
        static bool CompareHasCode<T1, T2>(T1 a1, T2 a2) 
        {
            return a1.GetHashCode() == a2.GetHashCode();
        }

        static TRes Multy<T1, T2, TRes>(T1 a, T2 b)
        {
            TRes res = (dynamic) a * (dynamic)b;
            return res;
        }
        static void Main(string[] args)
        {



            //double res = Multy<int,float,double>(5, 3.14f);
            //Console.WriteLine(res);

            //decimal res2 = Multy<double, float, decimal>(5, 3.14f);
            //Console.WriteLine(res);

            //ShowObject(1);
            //ShowObject<double>(3.14);
            //ShowObject("hello");
            //CompareHasCode<int,float>(1,2.3f);

            Dictionary<string, string> countries = new Dictionary<string, string>();

            countries.Add("UK", "Ukraine");
            countries.Add("GB", "Great Britain");
            countries.Add("BR", "Brasile");

            foreach (KeyValuePair<string,string> c in countries)
            {

                Console.WriteLine($"Key : {c.Key}. Value : {c.Value}");
            }

            Dictionary<string, List<string>> dic = new Dictionary<string, List<string>>();
           List<string> translate = new List<string>();
            translate.Add("transl1");
            translate.Add( "transl2");
            translate.Add("transl3");
            dic.Add("run", translate);

            foreach (KeyValuePair<string, List<string>> c in dic)
            {

                Console.WriteLine($"Key : {c.Key}. ");
                Console.WriteLine($" Value :");
                foreach (var word in c.Value)
                {
                    Console.WriteLine(word);
                }
            }

            Console.WriteLine(dic.Count);
            //dic.Remove("run");
            //Console.WriteLine(dic.Count);
            string word1 = "run";

            if ( dic.ContainsKey(word1) )
            {

                List<string> translate1 = dic[word1];
                translate1.Remove("traslate 1");
                foreach (var word in translate1)
                {
                    Console.WriteLine(word);
                }
                dic.Remove(word1);
                dic.Add(word1, new List<string>());
            }

            dic["run"].Add("translate 3");

            Console.WriteLine("----------------------");
            if (dic.ContainsKey(word1))
            {
                foreach (var item in dic[word1])
                {
                    Console.WriteLine(item);
                }
                
            }






                /*
                object obj = new object();  

                ArrayList array = new ArrayList();
                Console.WriteLine($"Length: {array.Count}");
                Console.WriteLine($"Capacity: {array.Capacity}");

                ArrayList arr2 = new ArrayList(50);
                arr2.Add(11);
                arr2.Add("hello");
                arr2.Add(true);
                arr2.Add(3.14);

                //Console.WriteLine((int)arr2[1]*5);
                Console.WriteLine($"Length: {arr2.Count}");
                Console.WriteLine($"Capacity: {arr2.Capacity}");
                ArrayList arr3 = new ArrayList(new int[] { 1, 2, 3, 4 });
                Console.WriteLine($"Length: {arr3.Count}");
                Console.WriteLine($"Capacity: {arr3.Capacity}");

                List<int> list = new List<int>();
                list.Add(11);

                List<User> users = new List<User>();
                users.Add(new User());

                Queue<int> q = new Queue<int>();
                q.Enqueue(11);
                q.Dequeue(); 

                Stack<int> stack = new Stack<int>();


                */




            }
    }
}
