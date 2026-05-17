using System.Threading.Tasks;
using Identity.Service.Application.Commands.Persons;
using Identity.Service.Application.Queries.Persons;
using Microsoft.AspNetCore.Mvc;
using TimeWarp.Mediator;

namespace Identity.Service.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class PersonsController(
    IMediator mediator
) : Controller
{
    [HttpPost]
    public async Task<IActionResult> CreatePerson(CreatePersonCommand command)
    {
        var person = await mediator.Send(command);
        return Ok(person);
    }

    [HttpGet("{personId}")]
    public async Task<IActionResult> GetPersonById(GetPersonByIdQuery query)
    {
        var person = await mediator.Send(query);
        return Ok(person);
    }

    [HttpGet]
    public async Task<IActionResult> GetPersonsByIds(GetPersonsByIdsQuery query)
    {
        var persons = await mediator.Send(query);
        return Ok(persons);
    }
}