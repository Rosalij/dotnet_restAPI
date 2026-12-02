//  CsvPersonRepository is responsible for reading data from a CSV file
//  It implements the IPersonRepository interface for retrieving Person data.
//  Using CsvHelper library V.34 to read the CSV file and map the data to the Person model.
using dotnet_restAPI.Models;
using CsvHelper;

namespace dotnet_restAPI.Repositories;

public class CsvPersonRepository : IPersonRepository
{
    // Retrieves all Person records from the CSV file asynchronously.
    public async Task<List<Person>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var path = "data//data_kodtest.csv";
        var info = new FileInfo(path);

        // If the CSV file is empty, return an empty list of Person objects.
        if (info.Length == 0)
        {   
            return new List<Person>();
        }

        using var csv = CsvReader.FromFile(path);

        //Get the index of each column in the CSV file.
        var idIndex = csv.GetFieldIndex("Id"); 
        var nameIndex = csv.GetFieldIndex("Name"); 
        var ageIndex = csv.GetFieldIndex("Age"); 
        var emailIndex = csv.GetFieldIndex("Email");
        
        var persons = new List<Person>();

        // Read each record from the CSV file asynchronously and create a new Person object for each record.
        while (await csv.ReadAsync(cancellationToken))
        {
            int id = csv.Parse<int>(idIndex);
            string name = csv.GetString(nameIndex);
            int age = csv.Parse<int>(ageIndex);
            string email = csv.GetString(emailIndex);
            
            persons.Add(new Person(id, name, age, email));
        }

        return persons;
    }
}
