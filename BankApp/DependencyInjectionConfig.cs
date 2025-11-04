using BankApp.Activities;
using BankApp.Activities.MenuItems.Analytics.Counters;
using BankApp.Activities.MenuItems.Analytics.Filters;
using BankApp.Activities.MenuItems.Export;
using BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects;
using BankApp.Activities.MenuItems.ModifyStorage.EditObjects;
using BankApp.Activities.MenuItems.ModifyStorage.Read;
using BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders;
using BankApp.Factories;
using BankApp.Factories.Interfaces;
using BankApp.Models;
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

            services.AddSingleton<CategoriesStorage>();
            services.AddSingleton<BankAccountsStorage>();
            services.AddSingleton<OperationsStorage>();
            services.AddSingleton<IStorage<Category>, CategoriesStorage>();
            services.AddSingleton<IStorage<BankAccount>, BankAccountsStorage>();
            services.AddSingleton<IStorage<Operation>, OperationsStorage>();
            services.AddSingleton<IdentifiableStorage<Category>>(provider =>
                provider.GetRequiredService<CategoriesStorage>());
            services.AddSingleton<IdentifiableStorage<BankAccount>>(provider =>
                provider.GetRequiredService<BankAccountsStorage>());
            services.AddSingleton<IdentifiableStorage<Operation>>(provider =>
                provider.GetRequiredService<OperationsStorage>());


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

            return services.BuildServiceProvider();
        }
    }
}