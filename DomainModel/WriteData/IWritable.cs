namespace DomainModel.WriteData
{
    public interface IWritable
    {
        void Accept(IWriter writer);
    }
}