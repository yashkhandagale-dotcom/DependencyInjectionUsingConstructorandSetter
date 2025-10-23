using System;

namespace DependencyInjection {

    public class Hammer {
        public void Use() { 
            Console.WriteLine("Hammering nails.");
        }
    }

    public class Saw {
        public void Use() { 
            Console.WriteLine("Cutting wood.");
        }
    }

    //public class Builder
    //{// Dependency Injection via Constructor
    //    private Hammer _hammer;
    //    private Saw _saw;
    //    public Builder(Hammer hammer, Saw saw)
    //    {
    //        _hammer = hammer;
    //        _saw = saw;
    //    }
    //    public void Build()
    //    {
    //        _hammer.Use();
    //        Console.WriteLine("Building a house.");
    //        _saw.Use();
    //        Console.WriteLine("Finishing the house.");
    //    }
    //}

    //setter dependency injection
    public class  Builder
    {
        public Hammer _hammer { get; set; }
        public Saw _saw { get; set; }
        public void Build() { 
           _hammer.Use();
              Console.WriteLine("Building a house.");
              _saw.Use();
                Console.WriteLine("Finishing the house.");
        }
    }




    class Program
    {
        static void Main(string[] args)
        {
            Hammer hammer = new Hammer();
            Saw saw = new Saw();
            Builder builder = new Builder();
            builder._hammer = hammer;
            builder._saw = saw;
            builder.Build();
             
            Console.WriteLine("Hello, World!");
        }
    }
}