namespace DomainModel.Factories
{
    public interface IFactory
    {
        public  List<string> Fields { get; }
        public  void FactoryMethod(string[] input);
        public string Name();
    }
}