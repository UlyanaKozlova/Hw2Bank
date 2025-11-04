using DomainModel.Models;

namespace BankApp.Services
{
    public interface IOperationService: IService<Operation>
    {
        void RemoveByBankAccountId(int bankAccountId);
        void RemoveByCategoryId(int categoryId);
    }
}