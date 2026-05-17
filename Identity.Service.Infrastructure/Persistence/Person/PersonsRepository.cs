using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Identity.Service.Application.Commands.Persons;
using Identity.Service.Application.Common.Interfaces.Persistence;
using Identity.Service.Infrastructure.Common.Interfaces;

namespace Identity.Service.Infrastructure.Persistence.Person;

public class PersonsRepository(
    ISqlConnectionProvider sqlConnectionProvider
) : IPersonsRepository
{
    public async Task<IEnumerable<Domain.Entities.Person.Person>> GetAsync(string sqlFilter, object param)
    {
        const string baseQuery = """
                                 SELECT id,
                                        first_name,
                                        last_name,
                                        email,
                                        phone_number
                                 FROM persons
                                 WHERE id IN (SELECT id FROM TempPersons);
                                 """;

        using var connection = await sqlConnectionProvider.GetConnection();
        var grid = await connection.QueryAsync<Domain.Entities.Person.Person>(sqlFilter + baseQuery, param);

        return grid;
    }

    public async Task<Domain.Entities.Person.Person> GetByIdAsync(Guid id)
    {
        const string sqlFilter = """
                                 CREATE TEMP TABLE TempPersons (id uuid PRIMARY KEY);

                                 INSERT INTO TempPersons (id)
                                 SELECT id FROM persons
                                 WHERE id = :Id;
                                 """;

        object param = new { Id = id };

        var person = (await GetAsync(sqlFilter, param)).FirstOrDefault();

        if (person == null)
        {
            throw new Exception("No person found");
        }

        return person;
    }

    public async Task<IEnumerable<Domain.Entities.Person.Person>> GetByIdsAsync(List<Guid> ids)
    {
        const string sqlFilter = """
                                 CREATE TEMP TABLE TempPersons (id uuid PRIMARY KEY);
                                 INSERT INTO TempPersons (id)
                                 SELECT id FROM persons
                                 WHERE id = Any(:Ids);
                                 """;

        object param = new { Ids = ids };

        return await GetAsync(sqlFilter, param);
    }


    public async Task<Domain.Entities.Person.Person> CreateAsync(CreatePersonCommand command)
    {
        const string createQuery = """
                                   INSERT INTO persons (first_name, last_name, email, phone_number)
                                   VALUES (:FirstName, :LastName, :Email, :PhoneNumber)
                                   RETURNING id;
                                   """;

        using var connection = await sqlConnectionProvider.GetConnection();

        var personId = await connection.QueryFirstOrDefaultAsync<Guid>(createQuery, new
        {
            command.FirstName,
            command.LastName,
            command.Email,
            command.PhoneNumber
        });


        return await GetByIdAsync(personId);
    }
}