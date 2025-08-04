/*
 * - Define an interface called IMovable with a method Move().
- Create a class Car that implements IMovable and prints "Car is moving" when 
Move() is called.
- Create a class Bicycle that implements IMovable and prints "Bicycle is moving" 
when Move() is called.
- In the Main method, create instances of Car and Bicycle, and call the Move()
method on each instance.

*/


using System;
namespace InterfaceExample
{
    public interface IMovable
    {
        void Move();
    }

    public class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }
   
    public class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            
            IMovable myCar = new Car();
            IMovable myBicycle = new Bicycle();
          
            myCar.Move();
            myBicycle.Move();
        }
    }
}