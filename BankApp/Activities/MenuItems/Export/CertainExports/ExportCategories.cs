using BankApp.Activities.MenuItems.Export.Adapter;
using BankApp.Models;
using BankApp.Services.CategoriesService;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Export.CertainExports
{
    public class ExportCategories(
        IExportStorageAdapterFactory adapterFactory,
        CsvWriter csvWriter,
        JsonWriter jsonWriter,
        YamlWriter yamlWriter,
        ConsoleWriter consoleWriter,
        ICategoryService categoryService)
        : ExportObjects(adapterFactory, csvWriter, jsonWriter, yamlWriter, consoleWriter)
    {
        protected override string ObjectType => "категории";
        protected override List<IIdentifiable> Storage => categoryService.GetAll().Cast<IIdentifiable>().ToList();
    }
}