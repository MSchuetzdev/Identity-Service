using System.Threading.Tasks;
using Identity.Service.Application.Commands.Persons;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Identity.Service.IntegrationTests.Persons.Command;

public class CreatePersonCommandTests
{
    [Theory]
    public async Task CreatePersonCommand_ShouldCreatePerson()
    {
        var command = new CreatePersonCommand()
        {
            FirstName = "Miguel",
            LastName = "Schütz",
            Email = "schuetzmigueldev@gmail.com",
            PhoneNumber = "12345"
        };

        var res = await new ApplicationFactory()
            .WithDevelopmentEnvironment()
            .Send(command);

        ClassicAssert.IsNotNull(res);
    }
}