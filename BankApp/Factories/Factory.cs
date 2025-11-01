using BankApp.Models;

namespace DomainModel.Factories
{
    public abstract class Factory
    {
        public abstract List<string> Fields { get; }
        public abstract IIdentifiable FactoryMethod(string[] input);
        public abstract string Name();
    }
}