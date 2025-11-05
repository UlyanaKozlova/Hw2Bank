using BankApp.Factories;
using System.Security;

namespace BankApp.Read
{
    /// <summary>
    ///     Абстрактный базовый класс для чтения данных - шаблонный паттерн.
    ///     Определяет скелет алгоритма чтения данных, оставляя реализацию конкретных шагов наследникам,
    ///     позволяет легко добавлять новые источники данных без дублирования кода
    /// </summary>
    public abstract class ReadData : IReadData
    {
        protected abstract string FileType { get; }
        public string Title => $"Импортировать данные из {FileType}";

        /// <summary>
        ///     Шаблонный метод
        ///     Неизменяемая часть алгоритма - обеспечивает согласованное поведение
        ///     для всех наследников и централизованную обработку ошибок.
        /// </summary>
        public void Read(IFactory factory)
        {
            try
            {
                string content = ReadAllContent(factory);
                ParseData(content, factory);
                Console.WriteLine("Данные успешно импортированы!");
            }
            catch (Exception x) when (x is DirectoryNotFoundException or IOException or UnauthorizedAccessException
                                          or NotSupportedException or SecurityException)
            {
                Console.WriteLine("Проблема с импортом данных" + x.Message);
            }
            catch (NullReferenceException x)
            {
                Console.WriteLine(x.Message);
            }
        }

        protected abstract string ReadAllContent(IFactory creator);
        protected abstract void ParseData(string content, IFactory factory);
    }
}