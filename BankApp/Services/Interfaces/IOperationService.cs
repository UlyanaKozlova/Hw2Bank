using BankApp.Models;

namespace BankApp.Services.Interfaces
{
    public interface IOperationService: IService<Operation>
    {
        void RemoveByBankAccountId(int bankAccountId);
        void RemoveByCategoryId(int categoryId);
    }
}