using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp37
{
    public class InvalidUserDataException :Exception
    {
        public InvalidUserDataException(string message): base(message)
        {
            Console.WriteLine("Enter right data");
        }
    }
}
