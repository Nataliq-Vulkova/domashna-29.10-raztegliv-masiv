using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace domashna_raztegliv_masiv_29._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList<string> list = new ArrayList<string>();

            Console.WriteLine("Lenght = {0}", list.Length);
            Console.WriteLine("Capacity = {0}", list.Capacity);

            list.Add("Под игото");
            list.Add("Бай Ганьо");
            list.Add("Пипи Дългото чорапче");
            list.Add("Малкия принц");
            list.Add("Приключенията на Лукчо");
            list.Add("Алисия в страната на чудесата");

            for (int i = 0; i < list.Length; i++)
            Console.WriteLine(list.Get(i));

            Console.WriteLine("Lenght = {0}", list.Length);
            Console.WriteLine("Capacity = {0}", list.Capacity);

            Console.Write("Remove from list element: ");
            int remove = int.Parse(Console.ReadLine());

            Console.WriteLine("Remove = {0}", list.RemoveAt(remove));

            for (int i = 0; i < list.Length; i++)
            Console.WriteLine(list.Get(i));

            Console.WriteLine("Lenght = {0}", list.Length);
            Console.WriteLine("Capacity = {0}", list.Capacity);

            Console.Write("Enter new value of the element: ");
            int newIndex = int.Parse(Console.ReadLine());
            Console.Write("Enter new name:");
            string newName = Console.ReadLine();
            list.Set(newIndex, newName);     

            for (int i = 0; i < list.Length; i++)
            Console.WriteLine(list.Get(i));

            Console.Write("Enter index for taking: ");
            int takingIndex = int.Parse(Console.ReadLine());
            Console.WriteLine($"Element of index {takingIndex}: {list.Get(takingIndex)}");
            
        }
    }
}
