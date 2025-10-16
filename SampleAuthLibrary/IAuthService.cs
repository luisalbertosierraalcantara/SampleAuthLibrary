using System.Threading.Tasks;
using SampleAuthLibrary.Entities;

namespace SampleAuthLibrary;

public interface IAuthService
{
    Task<DbConnectionResult> ValidateAccessAsync(string loginName, string password);
    Task<DbConnectionResult> ValidateAccessAsyncSP(string loginName, string password);
}
