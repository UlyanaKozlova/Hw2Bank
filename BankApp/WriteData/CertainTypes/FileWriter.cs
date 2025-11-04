using BankApp.Models;
using BankApp.WriteData.Interfaces;
using System.Security;
using System.Text;

namespace BankApp.WriteData.CertainTypes
{
    public abstract class FileWriter : Writer, IWriter
    {
        public override void Execute(List<IIdentifiable> storage)
        {
            foreach (IIdentifiable item in storage)
            {
                item.Accept(this);
            }

            SaveToFile(GetFileName());
            StringBuilder = new StringBuilder();
        }

        public override void Execute(IWritable obj)
        {
            obj.Accept(this);
            SaveToFile(GetFileName());
        }

        protected string GetFileName()
        {
            Console.Write("Введите название файла для экспорта: ");
            string fileName = Console.ReadLine() ?? "INeedMoney";
            return fileName.Length != 0 ? fileName : "INeedMoney";
        }

        protected void SaveToFile(string fileName)
        {
            string path = OutputPath(fileName);
            try
            {
                string? directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(path, StringBuilder.ToString());
                Console.WriteLine($"Данные успешно экспортированы в: {path}");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is DirectoryNotFoundException || ex is SecurityException)
            {
                Console.WriteLine($"Ошибка при создании и записи в файл: {ex.Message}");
            }
        }

        private string OutputPath(string fileName)
        {
            char separator = Path.DirectorySeparatorChar;
            string[] directoriesStrings = Directory.GetCurrentDirectory().Split(separator);
            string currentPath = string.Join(separator, directoriesStrings, 0, directoriesStrings.Length - 3)
                                 + separator;
            return $"{currentPath}Files{separator}OutputFiles{separator}{fileName}.{Type}";
        }
    }
}