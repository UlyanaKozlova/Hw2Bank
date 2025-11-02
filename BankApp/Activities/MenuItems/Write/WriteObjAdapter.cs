using Activities;
using BankApp.Activities.MenuItems.Filters;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Write
{
    public class WriteObjAdapter : IMenuItem
    {
        private readonly IWriter _writer;
        private readonly IWritable _obj;

        public WriteObjAdapter(IWriter writer, IWritable obj)
        {
            _writer = writer;
            _obj = obj;
            Title = writer.Name;
        }

        public string Title { get; }

        public void Execute()
        {
            if (_obj is IMenuItem menuItem && !(_obj is FilterOperations))
            {
                menuItem.Execute();
            }

            // Экспортируем результат
            _writer.Execute(_obj);
        
            // Очищаем StringBuilder после использования
            if (_writer is Writer baseWriter)
            {
                baseWriter.Clear();
            }
        }
    }
}