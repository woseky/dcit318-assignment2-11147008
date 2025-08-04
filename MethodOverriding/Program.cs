/*
 Inheritance and Method Overriding
- Define a base class called Animal with a method MakeSound() that prints 
"Some generic sound".
- Create a derived class Dog that overrides the MakeSound() method to print 
"Bark".
- Create another derived class Cat that overrides the MakeSound() method to print 
"Meow".
- In the Main method, create instances of Animal, Dog, and Cat, and call the 
MakeSound() method on each instance.

 */


using System;

namespace InheritanceAndMethodOverriding
{
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

    class Dog: Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }


    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Animal myAnimal = new Animal();
            Console.Write("Animal sound: ");
            myAnimal.MakeSound();
            Console.Write("Dog sound: ");
            Dog myDog = new Dog();
            myDog.MakeSound();
            Console.Write("Cat sound: ");
            Cat myCat = new Cat();
            myCat.MakeSound();
        }
    }
}