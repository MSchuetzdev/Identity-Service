using System.Data.Common;

namespace Identity.Service.Api.Helper.Interfaces;

/// <summary>
/// Provider for sql connection
/// </summary>
public interface ISqlConnectionProvider
{
    /// <summary>
    /// Creates a new connection to database
    /// </summary>
    /// <returns></returns>
    Task<DbConnection> GetConnection(); 
}