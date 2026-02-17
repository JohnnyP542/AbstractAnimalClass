using System;

namespace AbstractAnimalClass
{
    abstract class Animal
    {

        public abstract string Name { get; set; }

        public abstract string Describe();

        public string whatAmI()
        {
            return "I am an animal";
        }
    }

    class Dog : Animal
    {

        public override string Name { get; set; }

        public string Breed { get; set; }
        public int Age { get; set; }

        public Dog()
        {
            Name = "Elvis";
            Breed = "Australian Shepherd";
            Age = 5;
        }

        public Dog(string name, string breed, int age)
        {
            Name = name;
            Breed = breed;
            Age = age;
        }

        public override string Describe()
        {
            return $"Name: {Name}, Breed: {Breed}, Age: {Age}";
        }

        public void DisplayInfo()
        {
            Console.WriteLine(Describe());
            Console.WriteLine(whatAmI());
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Dog dog1 = new Dog();
            Console.WriteLine("Dog 1 Info:");
            dog1.DisplayInfo();
            Console.WriteLine();

            Dog dog2 = new Dog("Rocky", "Miniature Pincher", 11);
            Console.WriteLine("Dog 2 Info:");
            dog2.DisplayInfo();
        }
    }
}
