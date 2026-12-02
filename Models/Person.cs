// The Person class is used to model the data for a person in the application.
namespace dotnet_restAPI.Models;

public class Person
{
    public int Id { get; }
    public string Name { get; }
    public int Age { get; }
    public string Email { get; }

    
    public Person(int id, string name, int age, string email)
    {
        Id = id;
        Name = name;
        Age = age;
        Email = email;
    }
}
