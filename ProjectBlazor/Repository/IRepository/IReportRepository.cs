using ProjectBlazor.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectBlazor.Repository.IRepository
{
    public interface IReportRepository
    {
        Task<IssueReport> CreateAsync(IssueReport issueReport);
        Task<IssueReport> UpdateAsync(IssueReport issueReport);
        Task<bool> DeleteAsync(int id);
        Task<IssueReport?> GetAsync(int id);
        Task<IEnumerable<IssueReport>> GetAllAsync();
    }
}
