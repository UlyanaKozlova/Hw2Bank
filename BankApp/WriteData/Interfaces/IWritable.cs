namespace BankApp.WriteData.Interfaces
{
    /// <summary>
    ///     Интерфейс для объектов, поддерживающих экспорт.
    /// </summary>
    public interface IWritable
    {
        void Accept(IWriter writer);
    }
}