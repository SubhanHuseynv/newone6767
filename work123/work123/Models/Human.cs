using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work123.Models
{
    internal class Human
    {
        private string _name;
        private string _surname;
        private int _age;


        public string Name 
        {
            get { return _name; }

            set
            {
                if(value.Length > 2)
                {
                    _name = value;
                }
            }
        }

        public string Surname
        {
            get { return _surname; }
            set
            {
                if (value.Length > 2)
                {
                    _surname = value;
                }
            }
        }
        public int Age
        {
            get { return _age; }
            set { 
                if (Age > 18)
                {
                    _age = value;
                }

                }
        }
        public override string ToString()
        {
            return Name;
        }


        public virtual void PrintInfo()
        {
            Console.WriteLine($"Name: {Name}  Surname: {Surname}  Age: {Age}");
        }



    }
}
