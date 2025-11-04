using BankApp.Storages;
using DomainModel.Models;

namespace BankApp
{
    public class OperationService
    {
        public static void AddOperation(Operation operation)
        {
            OperationsStorage.Storage.Add(operation);
            OperationsStorage.Ids.Add(operation.Id);
            
            BankAccount account = operation.BankAccountId;
            account.UpdateBalance(operation.Amount, operation.Type);
        }
        
        public static void AddOperations(List<Operation> operations)
        {
            foreach (Operation operation in operations)
            {
                AddOperation(operation);
            }
        }
    }
}