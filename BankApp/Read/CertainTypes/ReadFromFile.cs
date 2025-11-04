using BankApp.Read;
using DomainModel.Factories;

namespace DomainModel.Read.CertainTypes
{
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