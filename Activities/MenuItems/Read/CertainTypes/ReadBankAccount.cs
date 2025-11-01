using DomainModel.Factories;

namespace Activities.ImportExport.Read.CertainTypes
{
    public class ReadBankAccount : ReadObjects
    {
        protected override string ObjectType => "Bank Accounts";
        protected override Factory Factory => new BankAccountFactory();
    }
}