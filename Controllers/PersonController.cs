// The PersonController class is responsible for handling HTTP requests related to the Person model.
using dotnet_restAPI.Models;
using dotnet_restAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_restAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class PersonController : ControllerBase
{
    // Dependency injection of PersonService Service to read data from CSV file.
    private readonly IPersonService _personService;
    public PersonController(IPersonService personService)
    {
        _personService = personService;
    }

    // GET api/person?limit={limit}
    [HttpGet]
    public async Task<ActionResult<List<Person>>> GetLimited([FromQuery] int? limit, CancellationToken cancellationToken)
    {
        if (limit < 0 || limit is 0)
        {
            return Problem(detail: "Limit has to be set to a positive number", statusCode: StatusCodes.Status400BadRequest);
        }

        var persons = await _personService.GetPeopleAsync(limit, cancellationToken);

        if (persons is null || persons.Count is 0)
        {
            return NoContent();
        }

        return Ok(persons);
    }
}