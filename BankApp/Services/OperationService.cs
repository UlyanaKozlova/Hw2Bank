using BankApp.Models;
using BankApp.Services.Interfaces;
using BankApp.Storages;

namespace BankApp.Services
{
    public class OperationService(IdentifiableStorage<Operation> storage)
        : IdentifiableService<Operation>(storage), IOperationService
    {
        public override void UpdateStorage(Operation operation)
        {
            base.UpdateStorage(operation);

            BankAccount account = operation.BankAccountId;
            account.UpdateBalance(operation.Amount, operation.Type);
        }

        public override void UpdateStorage(List<Operation> operations)
        {
            foreach (Operation operation in operations)
            {
                UpdateStorage(operation);
            }
        }

        public void RemoveByBankAccountId(int bankAccountId)
        {
            List<Operation> operationsToRemove = Storage.Data
                .Where(op => op.BankAccountId.Id == bankAccountId)
                .ToList();

            foreach (Operation operation in operationsToRemove)
            {
                Remove(operation.Id);
            }
        }

        public void RemoveByCategoryId(int categoryId)
        {
            List<Operation> operationsToRemove = Storage.Data
                .Where(op => op.CategoryId.Id == categoryId)
                .ToList();

            foreach (Operation operation in operationsToRemove)
            {
                Remove(operation.Id);
            }
        }
    }
}