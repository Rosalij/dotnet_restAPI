// PersonCsvReader is responsible for reading the CSV file and converting it into a list of Person objects.
// Using CsvHelper library V.34 to read the CSV file and map the data to the Person model.
using dotnet_restAPI.Models;
using CsvHelper;

namespace dotnet_restAPI.Services;

public class PersonCsvReader
{
    public List<Person> Read()
    {
        
        using var reader = CsvReader.FromFile("data//data_kodtest.csv");
        //Get the index of each column in the CSV file.
        var idIndex = reader.GetFieldIndex("Id"); 
        var nameIndex = reader.GetFieldIndex("Name"); 
        var ageIndex = reader.GetFieldIndex("Age"); 
        var emailIndex = reader.GetFieldIndex("Email");
        
        var people = new List<Person>();

        // Read each record from the CSV file and create a new Person object for each record.
        while (reader.Read())
        {
            int id = reader.Parse<int>(idIndex);
            string name = reader.GetString(nameIndex);
            int age = reader.Parse<int>(ageIndex);
            string email = reader.GetString(emailIndex);
            
            people.Add(new Person(id, name, age, email));
        }

        return people;
    }
}
