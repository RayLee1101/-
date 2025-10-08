using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> dic = new Dictionary<int, string>();

            dic.Add(1, "one"); //Add 新增
            dic.Add(2, "two");
            dic.Add(3, "three");

            string val = dic[1]; // 取值
            Console.WriteLine(val);

            if (dic.ContainsKey(2)) //判斷是否有此Key值
                Console.WriteLine("Key2存在");

            var key = dic.Keys; //取得Key值的合集
            Console.WriteLine(string.Join(", ", key));

            var value = dic.Values; //取的Value值得合集
            Console.WriteLine(string.Join(", ", value));

            dic.Remove(2); // 移除對應的key值

            if (!dic.TryGetValue(2, out string res)) // 搜尋Key值為2的
                Console.WriteLine("沒有找到 Key 值為 2");
            else
                Console.WriteLine("Key值為2的" + res);

            Console.ReadKey();
        }
    }
}
