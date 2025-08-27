namespace InheritanceDemoCSharp_63;

public class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }

    public void Greet()
    {
        Console.WriteLine($"Hello, my name is {FirstName} {LastName}.");
    }
}