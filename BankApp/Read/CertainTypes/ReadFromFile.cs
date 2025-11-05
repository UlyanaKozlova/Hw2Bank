using BankApp.Factories;

namespace BankApp.Read.CertainTypes
{
    /// <summary>
    ///     Базовый класс для чтения данных из файлов.
    ///     Реализует чтение данных, оставляя парсинг для конкретных типов файлов.
    /// </summary>
    public abstract class ReadFromFile : ReadData
    {
        protected override string ReadAllContent(IFactory creator)
        {
            string objectType = creator.Name();
            return File.ReadAllText(FilePath(objectType));
        }

        private string FilePath(string objectType)
        {
            char separator = Path.DirectorySeparatorChar;
            string[] directoriesStrings = Directory.GetCurrentDirectory().Split(separator);
            string currentPath = string.Join(separator, directoriesStrings, 0, directoriesStrings.Length - 3)
                                 + separator;
            return $"{currentPath}Files{separator}InputFiles{separator}{objectType}{separator}{objectType}.{FileType}";
        }
    }
}