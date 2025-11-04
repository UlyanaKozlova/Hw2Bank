namespace BankApp.WriteData.Interfaces
{
    public interface IWritable
    {
        void Accept(IWriter writer);
    }
}