// The Person class is used to model the data for a person.
using CsvHelper;

namespace dotnet_restAPI.Models;

// CsvRecord from CsvHelper library is used to map the CSV file data to the Person model.
[CsvRecord]
public partial class Person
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
