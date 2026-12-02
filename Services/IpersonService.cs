// Interface for the Person service.
using dotnet_restAPI.Models;
namespace dotnet_restAPI.Services;
public interface IPersonService
{
    Task<List<Person>> GetPeopleAsync(int? count, CancellationToken cancellationToken = default);
}