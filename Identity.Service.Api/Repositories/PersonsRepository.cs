using Dapper;
using Identity.Service.Api.Helper.Interfaces;
using Identity.Service.Api.Models.Person;
using Identity.Service.Api.Models.Request.Person;
using Identity.Service.Api.Repositories.Interfaces;

namespace Identity.Service.Api.Repositories;

public class PersonsRepository(
    ISqlConnectionProvider sqlConnectionProvider
) : IPersonsRepository
{
    public async Task<IEnumerable<Person>> GetAsync(string sqlFilter, object param)
    {
        const string baseQuery = """
                                 SELECT id, first_name, last_name, email, phone_number
                                 FROM persons 
                                 WHERE id IN (SELECT id FROM TempPersons); 
                                 """;

        using var connection = await sqlConnectionProvider.GetConnection();

        var grid = await connection.QueryAsync<Person>(sqlFilter + baseQuery, param);

        return grid;
    }

    public async Task<Person> GetByIdAsync(Guid id)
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


    public async Task<Person> CreateAsync(CreatePersonRequest request)
    {
        const string createQuery = """
                                   INSERT INTO persons (first_name, last_name, email, phone_number)
                                   VALUES (:FirstName, :LastName, :Email, :PhoneNumber)
                                   RETURNING id;
                                   """;

        using var connection =  await sqlConnectionProvider.GetConnection();


        var personId = await connection.QueryFirstOrDefaultAsync<Guid>(createQuery, new
        {
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber
        });

        
        return await GetByIdAsync(personId);
        
    }
}