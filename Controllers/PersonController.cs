// The PersonController class is responsible for handling HTTP requests related to the Person model.
using dotnet_restAPI.Models;
using dotnet_restAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_restAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class PersonController : ControllerBase
{
    // Dependency injection of PersonCsvReader Service to read data from CSV file.
    private readonly PersonCsvReader _personCsvReader;
    public PersonController(PersonCsvReader personCsvReader)
    { 
        _personCsvReader = personCsvReader;
    }

    // GET api/person
    [HttpGet]
    public ActionResult<List<Person>> Get()
    {
        var people = _personCsvReader.Read();
        return Ok(people);
    }
}


