using DomainModel.Models;

namespace BankApp.Storages
{
    public class OperationsStorage : IdentifiableStorage<Operation>
    {
        public static void RemoveByBankAccountId(int bankAccountId)
        {
            List<Operation> operationsToRemove = Storage
                .Where(op => op.BankAccountId.Id == bankAccountId)
                .ToList();

            foreach (Operation operation in operationsToRemove)
            {
                Remove(operation.Id);
            }
        }

        public static void RemoveByCategoryId(int categoryId)
        {
            List<Operation> operationsToRemove = Storage
                .Where(op => op.CategoryId.Id == categoryId)
                .ToList();

            foreach (Operation operation in operationsToRemove)
            {
                Remove(operation.Id);
            }
        }
    }
}