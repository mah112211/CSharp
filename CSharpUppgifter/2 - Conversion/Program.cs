using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _2___Conversion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "8";
            Console.WriteLine(text);
            Console.WriteLine(text.GetType());
            int num=(Convert.ToInt32(text));

            Console.WriteLine(num);
            Console.WriteLine(num.GetType());
        }
    }
}
