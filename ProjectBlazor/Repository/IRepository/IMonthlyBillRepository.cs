

namespace ProjectBlazor.Repository
{
    public interface IMonthlyBillRepository
    {
        Task<MonthlyBill> Create(MonthlyBill bill);
        Task<MonthlyBill> Get(int id);
        Task<List<MonthlyBill>> GetAll();
        Task<MonthlyBill> Update(MonthlyBill bill);
        Task<bool> Delete(int id);
    }
}
