using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelProgrammingC__Homework.Menu
{
    internal class MainMenu : IMenu
    {
        public void Show()
        {
            Console.WriteLine("----<Main Menu>-----" +
                "\n1)File System Menu" +
                "\n2)Menu Linq and Parallel Linq");
        }
    }
}
