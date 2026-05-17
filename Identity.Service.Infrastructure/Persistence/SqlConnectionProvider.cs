using System;
using System.Data.Common;
using System.Threading.Tasks;
using Identity.Service.Infrastructure.Common.Interfaces;
using Npgsql;
using Microsoft.Extensions.Configuration;


namespace Identity.Service.Infrastructure.Persistence;

/// <inheritdoc/>>
public class SqlConnectionProvider(IConfiguration configuration) : ISqlConnectionProvider
{
    /// <inheritdoc/>>
    public async Task<DbConnection> GetConnection()
    {
        var connectionString = configuration.GetConnectionString("default");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new Exception($"Connectionstring: 'default' was not found");
        }

        var connection = new NpgsqlConnection(connectionString);

        await connection.OpenAsync();
        return connection;
    }
}