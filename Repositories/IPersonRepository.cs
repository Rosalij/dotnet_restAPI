// Interface for the Person repository, defining the contract.
using dotnet_restAPI.Models;

namespace dotnet_restAPI.Repositories;
public interface IPersonRepository
{
    // Retrieves all Person records from the data source asynchronously.
    Task<List<Person>> GetAllAsync(CancellationToken cancellationToken = default);
}

