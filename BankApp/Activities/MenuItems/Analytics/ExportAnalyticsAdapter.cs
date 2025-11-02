using Activities;
using BankApp.Activities.MenuItems.Filters;
using BankApp.WriteData;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Write
{
    public class ExportAnalyticsAdapter(IWriter writer, IWritable obj) : IMenuItem
    {
        public string Title { get; } = writer.Name;

        public void Execute()
        {
            if (obj is IMenuItem menuItem && obj is not Filter)
            {
                menuItem.Execute();
            }
            writer.Execute(obj);

            if (writer is Writer baseWriter)
            {
                baseWriter.Clear();
            }
        }
        // todo че???
    }
}