using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelProgrammingC__Homework.Menu
{
    internal class MenuLinqPLinq : IMenu
    {
        public void Show()
        {
            Console.WriteLine("-----<Menu of Linq and Parallel Linq>-----" +
                "\n1)Linq method" +
                "\n2)Parallel Linq method"
                + "\n--------------------");

        }
    }
}
