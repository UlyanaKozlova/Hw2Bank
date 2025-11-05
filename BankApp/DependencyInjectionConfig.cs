using BankApp.Activities;
using BankApp.Activities.MenuItems.Analytics.Counters;
using BankApp.Activities.MenuItems.Analytics.Counters.Export;
using BankApp.Activities.MenuItems.Analytics.Filters;
using BankApp.Activities.MenuItems.Analytics.Filters.CertainFilters;
using BankApp.Activities.MenuItems.Export;
using BankApp.Activities.MenuItems.Export.CertainExports;
using BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects;
using BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects.CertainDeletes;
using BankApp.Activities.MenuItems.ModifyStorage.EditObjects;
using BankApp.Activities.MenuItems.ModifyStorage.EditObjects.CertainEdits;
using BankApp.Activities.MenuItems.ModifyStorage.Read;
using BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders;
using BankApp.Factories;
using BankApp.Factories.Interfaces;
using BankApp.Models;
using BankApp.Read.CertainTypes;
using BankApp.Services;
using BankApp.Services.Interfaces;
using BankApp.Storages;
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
            services.AddSingleton<IBankAccountStorage, BankAccountsStorage>(); 
            services.AddSingleton<IOperationStorage, OperationsStorage>();


            services.AddSingleton<ICategoryService, CategoryService>();
            services.AddSingleton<IBankAccountService, BankAccountService>();
            services.AddSingleton<IOperationService, OperationService>();

            services.AddTransient<ICategoryFactory, CategoryFactory>();
            services.AddTransient<IBankAccountFactory, BankAccountFactory>();
            services.AddTransient<IOperationFactory, OperationFactory>();

            services.AddTransient<ReadAllData>();
            services.AddTransient<MainMenuReadData>();
            services.AddTransient<MainMenuEdit>();
            services.AddTransient<MainMenuDelete>();
            services.AddTransient<MainMenuFilters>();
            services.AddTransient<MainMenuCountings>();
            services.AddTransient<MainMenuExportData>();
            services.AddSingleton<MainMenu>();
            
            services.AddTransient<ReadCategory>();
            services.AddTransient<ReadBankAccount>();
            services.AddTransient<ReadOperation>();
            
            services.AddTransient<FilterByType>();
            services.AddTransient<FilterByCategories>();
            services.AddTransient<FilterByBankAccounts>();
            
            services.AddScoped<ExportProfit>();
            services.AddScoped<ExportByCategory>(); 
            services.AddScoped<ExportByBankAccount>();
            
            services.AddScoped<ExportCategories>();
            services.AddScoped<ExportBankAccounts>(); 
            services.AddScoped<ExportOperations>();
            
            services.AddScoped<EditCategory>();
            services.AddScoped<EditBankAccount>(); 
            services.AddScoped<EditOperation>();
            
            services.AddScoped<DeleteCategory>();
            services.AddScoped<DeleteBankAccount>(); 
            services.AddScoped<DeleteOperation>();
            
            
            services.AddSingleton<ReadFromCsv>();
            
            return services.BuildServiceProvider();
        }
    }
}