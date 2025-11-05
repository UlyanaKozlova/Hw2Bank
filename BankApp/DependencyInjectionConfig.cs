using BankApp.Activities;
using BankApp.Activities.MenuItems.Analytics.Adapter;
using BankApp.Activities.MenuItems.Analytics.Counters;
using BankApp.Activities.MenuItems.Analytics.Counters.Export;
using BankApp.Activities.MenuItems.Analytics.Filters;
using BankApp.Activities.MenuItems.Analytics.Filters.CertainFilters;
using BankApp.Activities.MenuItems.Export;
using BankApp.Activities.MenuItems.Export.Adapter;
using BankApp.Activities.MenuItems.Export.CertainExports;
using BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects;
using BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects.CertainDeletes;
using BankApp.Activities.MenuItems.ModifyStorage.EditObjects;
using BankApp.Activities.MenuItems.ModifyStorage.EditObjects.CertainEdits;
using BankApp.Activities.MenuItems.ModifyStorage.Read;
using BankApp.Activities.MenuItems.ModifyStorage.Read.Adapter;
using BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders;
using BankApp.Factories.BankAccountsFactory;
using BankApp.Factories.CategoriesFactory;
using BankApp.Factories.OperationsFactory;
using BankApp.Read.CertainTypes;
using BankApp.Services.BankAccountsService;
using BankApp.Services.CategoriesService;
using BankApp.Services.OperationsService;
using BankApp.Storages.BankAccountsStorage;
using BankApp.Storages.CategoriesStorage;
using BankApp.Storages.OperationsStorage;
using BankApp.WriteData.CertainTypes;
using Microsoft.Extensions.DependencyInjection;

namespace BankApp
{
    public class DependencyInjectionConfig
    {
        public static ServiceProvider ConfigureServices()
        {
            ServiceCollection services = new();

            // Storages
            services.AddSingleton<ICategoryStorage, CategoryStorage>();
            services.AddSingleton<IBankAccountStorage, BankAccountStorage>();
            services.AddSingleton<IOperationStorage, OperationStorage>();

            // Services
            services.AddSingleton<ICategoryService, CategoryService>();
            services.AddSingleton<IBankAccountService, BankAccountService>();
            services.AddSingleton<IOperationService, OperationService>();

            // Factories
            services.AddTransient<ICategoryFactory, CategoryFactory>();
            services.AddTransient<IBankAccountFactory, BankAccountFactory>();
            services.AddTransient<IOperationFactory, OperationFactory>();

            services.AddSingleton<MainMenu>();

            // MainMenuCommands
            services.AddTransient<ReadAllData>();
            services.AddTransient<MainMenuReadData>();
            services.AddTransient<MainMenuEdit>();
            services.AddTransient<MainMenuDelete>();
            services.AddTransient<MainMenuFilters>();
            services.AddTransient<MainMenuCounters>();
            services.AddTransient<MainMenuExportData>();

            //Filters
            services.AddTransient<FilterByType>();
            services.AddTransient<FilterByCategories>();
            services.AddTransient<FilterByBankAccounts>();

            // Export Analytics
            services.AddScoped<ExportProfit>();
            services.AddScoped<ExportByCategory>();
            services.AddScoped<ExportByBankAccount>();

            // Export Objects
            services.AddScoped<ExportCategories>();
            services.AddScoped<ExportBankAccounts>();
            services.AddScoped<ExportOperations>();

            // EditObjects
            services.AddScoped<EditCategory>();
            services.AddScoped<EditBankAccount>();
            services.AddScoped<EditOperation>();

            // DeleteObjects
            services.AddScoped<DeleteCategory>();
            services.AddScoped<DeleteBankAccount>();
            services.AddScoped<DeleteOperation>();

            // Import from different types
            services.AddTransient<IReadDataAdapterFactory, ReadDataAdapterFactory>();
            services.AddTransient<ReadFromCsv>();
            services.AddTransient<ReadFromJson>();
            services.AddTransient<ReadFromYaml>();
            services.AddTransient<ReadFromConsole>();

            // Import Objects
            services.AddTransient<ReadCategory>();
            services.AddTransient<ReadBankAccount>();
            services.AddTransient<ReadOperation>();

            // Export from different types
            services.AddTransient<IExportStorageAdapterFactory, ExportStorageAdapterFactory>();
            services.AddTransient<IExportAnalyticsAdapterFactory, ExportAnalyticsAdapterFactory>();
            services.AddTransient<CsvWriter>();
            services.AddTransient<JsonWriter>();
            services.AddTransient<YamlWriter>();
            services.AddTransient<ConsoleWriter>();

            // Export Objects
            services.AddScoped<ExportCategories>();
            services.AddScoped<ExportBankAccounts>();
            services.AddScoped<ExportOperations>();

            return services.BuildServiceProvider();
        }
    }
}