// PersonCsvReader is responsible for reading the CSV file and converting it into a list of Person objects.
// Using CsvHelper library V.34 to read the CSV file and map the data to the Person model.
using dotnet_restAPI.Models;
using CsvHelper;

namespace dotnet_restAPI.Services;

public class PersonCsvReader
{
    public async Task<List<Person>> ReadAsync(CancellationToken cancellationToken = default)
    {
        
        using var csv = CsvReader.FromFile("data//data_kodtest.csv");
        //Get the index of each column in the CSV file.
        var idIndex = csv.GetFieldIndex("Id"); 
        var nameIndex = csv.GetFieldIndex("Name"); 
        var ageIndex = csv.GetFieldIndex("Age"); 
        var emailIndex = csv.GetFieldIndex("Email");
        
        var people = new List<Person>();

        // Read each record from the CSV file asynchronously and create a new Person object for each record.
        while (await csv.ReadAsync(cancellationToken))
        {
            int id = csv.Parse<int>(idIndex);
            string name = csv.GetString(nameIndex);
            int age = csv.Parse<int>(ageIndex);
            string email = csv.GetString(emailIndex);
            
            people.Add(new Person(id, name, age, email));
        }

        return people;
    }
}
