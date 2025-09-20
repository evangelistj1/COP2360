using System;

public class Bunny

{
    public string Name { get; set; }
    public bool LikesCarrots { get; set; }
    public bool LikesHumans { get; set; }
    public bool Conjunction { get; set; }

    public Bunny() { }

    public Bunny(string name)
    {
        Name = name;
    }

    public enum Conjunctions
    {
        and = 1,
        but = 2
    }


    // Constructor: A special method called when an object is created
    public Bunny(string name, bool likesCarrots = false, bool likesHumans = false)
    {
        Name = name;
        LikesCarrots = likesCarrots;
        LikesHumans = likesHumans;

    }

}



public class Program
{
    public static void Main(string[] args)
    {

        // Creating instances (objects) of the Bunny class
        Bunny b1 = new Bunny("Bugs Bunny", true, false);
        Bunny b2 = new Bunny("Roger Rabbit", true, true);

        // Writing the output

        Bunny.Conjunctions conj1 = Bunny.Conjunctions.but;
        Bunny.Conjunctions conj2 = Bunny.Conjunctions.and;

        Console.WriteLine($"It is {b1.LikesCarrots} that {b1.Name} likes carrots {conj1} it is {b1.LikesHumans} that he likes humans.");
        Console.WriteLine($"It is {b2.LikesCarrots} that {b2.Name} likes carrots {conj2} it is {b2.LikesHumans} that he likes humans.");



    }
}
