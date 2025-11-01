using Activities.MenuItems.Analytics;
using DomainModel.Models;

namespace DomainModel.WriteData
{
    public class CsvWriter : FileWriter, IWriter
    {
        public override string Type => "csv";


        public override void Write(Category category)
        {
            if (StringBuilder.Length == 0)
            {
                StringBuilder.Append("id,type,name\n");
            }

            StringBuilder.Append($"{category.Id},{category.Type},{category.Name}\n");
        }

        public override void Write(Operation operation)
        {
            if (StringBuilder.Length == 0)
            {
                StringBuilder.Append("id,type,bank_account_id,amount,date,description,category_id\n");
            }

            StringBuilder.Append(
                $"{operation.Id},{operation.Type},{operation.BankAccountId.Id},{operation.Amount},{operation.Date},{operation.Description},{operation.CategoryId.Id}\n");
        }

        public override void Write(BankAccount bankAccount)
        {
            if (StringBuilder.Length == 0)
            {
                StringBuilder.Append("id,name,balance\n");
            }

            StringBuilder.Append($"{bankAccount.Id},{bankAccount.Name},{bankAccount.Balance}\n");
        }

        public override void Write(CountProfit countProfit)
        {
            throw new NotImplementedException();
        }
    }
}