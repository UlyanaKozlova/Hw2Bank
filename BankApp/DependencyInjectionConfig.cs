using BankApp.Activities;
using BankApp.Activities.MenuItems.Analytics.Countings;
using BankApp.Activities.MenuItems.Delete;
using BankApp.Activities.MenuItems.Edit;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Activities.MenuItems.Read;
using BankApp.Activities.MenuItems.Write;
using BankApp.Services;
using BankApp.Storages;
using DomainModel.Factories;
using DomainModel.Models;
using Microsoft.Extensions.DependencyInjection;

namespace BankApp
{
    public class DependencyInjectionConfig
    {
        public static ServiceProvider ConfigureServices()
        {
            ServiceCollection services = new ServiceCollection();

            // Хранилища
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
            
            
            // Сервисы
            services.AddSingleton<ICategoryService, CategoryService>();
            services.AddSingleton<IBankAccountService, BankAccountService>();
            services.AddSingleton<IOperationService, OperationService>();

            // Фабрики через конкретные интерфейсы
            services.AddTransient<ICategoryFactory, CategoryFactory>();
            services.AddTransient<IBankAccountFactory, BankAccountFactory>();
            services.AddTransient<IOperationFactory, OperationFactory>();
            

            // Меню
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