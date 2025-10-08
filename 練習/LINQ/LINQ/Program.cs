using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> lists = new List<int>() { 9, 7, 8, 5, 6, 3, 4, 2, 1, 0 };

            var Where = lists.Where(x => x > 5); // Where 篩選
            Console.WriteLine("Where：" + string.Join(",", Where));

            var Select = lists.Select(x => x + 1); // Select 做出相同操作
            Console.WriteLine("Select：" + string.Join(",", Select));

            var OrderBy = lists.OrderBy(x => x); // OrderBy 升冪排序
            Console.WriteLine("OrderBy：" + string.Join(",", OrderBy));

            var OrderByDescending = lists.OrderByDescending(x => x); // OrderByDescnding 降冪排序
            Console.WriteLine("OrderByDescending：" + string.Join(",", OrderByDescending));

            var First = lists.First(x => x < 3); // First 找出第一個符合的
            Console.WriteLine("First：" + First);

            var FirstOrDefault = lists.FirstOrDefault(x => x > 100); // FirstOrDefault 類似 First 但不符合會回傳 0
            Console.WriteLine("FirstOrDefault：" + FirstOrDefault);

            var Count = lists.Count(x => x > 3); // Count 統計符合的數量
            Console.WriteLine("Count：" + string.Join(",", Count));

            var Any = lists.Any(x => x > 3); // Any 回傳是否有符合的資料 bool
            Console.WriteLine("Any：" + string.Join(",", Any));

            var All = lists.All(x => x > 3); // All 判斷是否所有都符合
            Console.WriteLine("All：" + string.Join(",", All));

            var Skip = lists.Skip(5); // Skip 取出從第 x 個之後的資料
            Console.WriteLine("Skip：" + string.Join(",", Skip));

            var Take = lists.Take(5); // Take 取出前 x 個資料
            Console.WriteLine("Take：" + string.Join(",", Take));

            var GroupBy = lists.GroupBy(x => x > 5); // GroupBy 將其依條件分組
            foreach(var Group in GroupBy)
                Console.WriteLine("GroupBy：" + string.Join(",", Group));

            Console.ReadKey();
        }
    }
}
