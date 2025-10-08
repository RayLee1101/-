using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            numbers = numbers.Where(x => x % 2 == 0).ToList();
            Console.WriteLine(string.Join(" ",numbers));
            
            List<string> names = new List<string> { "Alice", "Bob", "Charlie", "David", "Eve", "Frank" };
            char startsWithLetter = 'D';
            names = names.Where(x => x[0] == startsWithLetter).ToList();
            Console.WriteLine(string.Join(" ", names));
            
            List<string> words = new List<string> { "apple", "banana", "cherry", "date", "fig" };
            words = words.OrderByDescending(x => x.Length).ToList();
            Console.WriteLine(words[0]);
            
            List<string> firstList = new List<string> { "apple", "banana", "cherry" };
            List<string> secondList = new List<string> { "date", "fig", "grape" };
            var List = firstList.Concat(secondList);
            Console.WriteLine(string.Join(" ", List));
            
            numbers = new List<int> { 1, 2, 3, 4, 2, 3, 1, 5 };
            var _numbers = numbers.GroupBy(x => x).Where(x => x.Count() == 1).Select(x => x.Key);
            foreach(var number in _numbers)
                Console.WriteLine(string.Join(" ", number));
            Console.Read();
        }
    }
}
