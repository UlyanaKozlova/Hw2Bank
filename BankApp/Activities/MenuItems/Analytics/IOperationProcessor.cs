using DomainModel.WriteData;

namespace BankApp.Activities
{
    public interface IOperationProcessor:IWritable
    {
        string Title { get; }
        string ProcessorType { get; }
        DateTime StartDate { get; }
        DateTime EndDate { get; }
        void Execute();
    }
}