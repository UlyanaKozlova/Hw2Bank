using BankApp.WriteData.Interfaces;

namespace BankApp.Models
{
    public interface IIdentifiable : IWritable
    {
        public int Id { get; }
    }
}