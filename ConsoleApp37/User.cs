using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp37
{
    internal class User
    {
        public string  Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public User(string name, int age, string email)
        {


            if (name != null)
                Name = name;
            else throw new InvalidDataException();

            if (age <= 0)
            {
                throw new InvalidDataException();
            }
            else Age = age;
            bool isExist=false;
            for(int i=0; i<email.Length; i++)
            {
                if (i == '@')
                {
                    isExist = true;
                }
            }
            if (!isExist)
            {
                throw new InvalidDataException();
            }
            else Email = email;
              
        }
        public void Display()
        {
            Console.WriteLine($"ad: {Name}, yas: {Age}, email: {Email}");
        }
    }
}
