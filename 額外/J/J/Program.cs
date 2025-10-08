using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace J
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            string input = Console.ReadLine();
            while(input != null)
            {
                string[] value = input.Split(new[] {"],["}, StringSplitOptions.None);
                List<List<int>> data = new List<List<int>>();
                for(int i = 0; i < value.Length; i++)
                    data.Add(value[i].Replace("[", "").Replace("]", "").Split(',').Select(x => int.Parse(x)).ToList());
                bool state = true;
                for (int i = 0; i < data.Count; i++)
                {
                    if (data[i][0] == 1)
                        state = false;
                    data[i][0] = (state) ? 0: 1;                    
                }
                for (int i = 0; i < data[0].Count; i++)
                {
                    if (data[0][i] == 1)
                        state = false;
                    data[0][i] = (state) ? 0 : 1;
                }
                for(int i = 0; i < data.Count; i++)
                {
                    for(int j = 0; j < data[0].Count; j++)
                        data[i][j] = (data[i][j] == 1) ? 0: 1;
                }
                for(int i = 1; i < data.Count; i++)
                {
                    for(int j = 1; j < data[0].Count; j++)
                    {
                        if (data[i][j] == 0)
                        {

                        }                        
                    }
                }


                input = Console.ReadLine();
            }
        }
    }
}
