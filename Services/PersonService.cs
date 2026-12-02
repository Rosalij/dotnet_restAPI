// Service for managing Person entities, getting data from the repository and applying logic.
using dotnet_restAPI.Models;
using dotnet_restAPI.Repositories;

namespace dotnet_restAPI.Services;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _repository;


    public PersonService(IPersonRepository repository) 

    {
        _repository = repository;
    }

    // Retrieves a list of Person objects
    public async Task<List<Person>> GetPeopleAsync(int? count, CancellationToken cancellationToken = default) 
    {
        var people = await _repository.GetAllAsync(cancellationToken);

        // If a count is specified, limit the number of Person objects returned to the specified count.
        if (count is not null)
        {
            people = people.Take(count.Value).ToList();
        }
        return people;
    }

}