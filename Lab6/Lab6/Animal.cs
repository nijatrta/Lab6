using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    public class Animal
    {
        public string Name { get; set; }

        public Animal(string name)
        {
            Name = name;
        }

       
        public virtual void MakeSound()
        {
            Console.WriteLine($"{Name} bir səs çıxarır");
        }
    }

    public class Dog : Animal
    {
        public Dog(string name) : base(name)
        {
        }

       
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} deyir: Hav hav!");
        }
    }

    public class Cat : Animal
    {
        public Cat(string name) : base(name)
        {
        }

       
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} deyir: Miyav miyav!");
        }
    }

}
