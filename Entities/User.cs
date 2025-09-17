using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelProgrammingC__Homework.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public void ToString()
        {
            Console.WriteLine($"Id: {Id} and Name: {Name}");
        }
    }

   
}
