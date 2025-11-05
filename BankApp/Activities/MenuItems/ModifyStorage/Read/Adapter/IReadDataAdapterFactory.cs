using BankApp.Factories;
using BankApp.Read;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.Adapter
{
    public interface IReadDataAdapterFactory
    {
        ReadDataAdapter Create(IFactory factory, IReadData readData);
    }
}