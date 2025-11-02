namespace BankApp.Activities.MenuItems.Analytics
{
    public interface IAnalyzer
    {
        string Title { get; }
        string AnalyticsType { get; }
        void Calculate();
    }
}