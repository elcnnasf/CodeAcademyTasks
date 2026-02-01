using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class DataList<T>
    {
        private T[] datas = new T[0];

        public void Add(T item)
        {
            Array.Resize(ref datas, datas.Length + 1);
            datas[datas.Length - 1] = item;
        }

        public void PrintAll()
        {
            foreach (var data in datas)
            {
                Console.WriteLine(data);
            }
        }
    }
}
