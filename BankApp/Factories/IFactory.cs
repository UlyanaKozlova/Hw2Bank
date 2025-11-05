namespace BankApp.Factories
{
    /// <summary>
    ///     Интерфейс фабрики для создания объектов банковской системы
    ///     Он определяет единый интерфейс для создания различных типов объектов,
    ///     инкапсулирует процесс создания объектов и их добавления в соответствующие хранилища,
    ///     обеспечивает согласованность данных через валидацию входных параметров.
    /// </summary>
    public interface IFactory
    {
        public List<string> Fields { get; }
        public void FactoryMethod(string[] input);
        public string Name();
    }
}