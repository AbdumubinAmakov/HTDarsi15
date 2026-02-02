namespace HTDarsi15;

public class Dog
{
    public string Name{get;set;}=string.Empty;
    public string Breed{get;set;}=string.Empty;

    public int Age{get;set;}

    public Dog(){}
    public Dog(string name, string breed, int age)
    {
        Name=name;
        Breed=breed;
        Age=age;
    }

    public void ToStrin()
    {
        System.Console.WriteLine($"{Name}, {Breed}, {Age}");
    }


}
