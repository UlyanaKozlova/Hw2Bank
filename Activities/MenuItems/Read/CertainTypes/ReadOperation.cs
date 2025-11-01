using DomainModel.Factories;

namespace Activities.ImportExport.Read.CertainTypes
{
    public class ReadOperation : ReadObjects
    {
        protected override string ObjectType => "Operations";
        protected override Factory Factory => new OperationFactory();
    }
}