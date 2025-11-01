using Activities.ImportExport.Read;
using DomainModel.Factories;

namespace Activities.MenuItems.Read.CertainTypes
{
    public class ReadCategory : ReadObjects
    {
        protected override string ObjectType => "Categories";
        protected override Factory Factory => new CategoryFactory();
    }
}