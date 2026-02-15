using Identity.Service.Api.Handlers.Interfaces;
using Identity.Service.Api.Models.Request.Person;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Service.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class PersonsController(IPersonsHandler personsHandler) : Controller
{
    [HttpPost]
    public async Task<IActionResult> CreatePerson(CreatePersonRequest request)
    {
        var person = await personsHandler.CreateAsync(request);
        return Ok(person);
    }
}