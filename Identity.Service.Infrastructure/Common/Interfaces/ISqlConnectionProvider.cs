using System.Data.Common;
using System.Threading.Tasks;

namespace Identity.Service.Infrastructure.Common.Interfaces;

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