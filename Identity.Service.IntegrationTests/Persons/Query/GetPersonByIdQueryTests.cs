using System;
using System.Threading.Tasks;
using Identity.Service.Application.Queries.Persons;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Identity.Service.IntegrationTests.Persons.Query;

public class GetPersonByIdQueryTests
{
    [Theory]
    public async Task GetPersonByIdQueryTest_ShouldReturnPerson()
    {
        var query = new GetPersonByIdQuery()
        {
            PersonId = Guid.Parse("d7c780fd-0648-4022-9f04-19d826e75998")
        };

        var res = await new ApplicationFactory()
            .WithDevelopmentEnvironment()
            .Send(query);

        ClassicAssert.NotNull(res);
    }
}