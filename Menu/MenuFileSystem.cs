using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelProgrammingC__Homework.Menu
{
    class MenuFileSystem : IMenu
    {
        public void Show()
        {
            Console.WriteLine("----<File System Menu>-----" + 
                "\n1)Add New User in File" +
                "\n2)Delete User From File" +
                "\n3)Show all users in File"+
                "\n--------------------------");
        }
    }
}
