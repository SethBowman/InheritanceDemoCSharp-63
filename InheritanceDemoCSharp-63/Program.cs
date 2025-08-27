namespace InheritanceDemoCSharp_63;

class Program
{
    static void Main(string[] args)
    {
        var jim = new Student();
        jim.FirstName = "Jim";
        jim.LastName = "Jones";
        jim.Age = 17;

        var john = new BackEndDeveloper();
        john.FirstName = "John";
    }
}