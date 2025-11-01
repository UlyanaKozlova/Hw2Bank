using DomainModel.WriteData;

namespace BankApp.Models
{
    public interface IIdentifiable : IWritable
    {
        public int Id { get; }
    }
}