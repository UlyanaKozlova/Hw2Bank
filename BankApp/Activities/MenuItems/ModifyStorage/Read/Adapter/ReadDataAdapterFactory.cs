using BankApp.Factories;
using BankApp.Read;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.Adapter
{
    /// <summary>
    ///     Фабрика для создания адаптеров для чтения данных.
    /// </summary>
    public class ReadDataAdapterFactory : IReadDataAdapterFactory
    {
        public ReadDataAdapter Create(IFactory factory, IReadData readData)
        {
            return new ReadDataAdapter(factory, readData);
        }
    }
}