// namespace BankApp.Activities.MenuItems.Analytics
// {
//     public class AnalyticsHelper
//     {
//         p List<Operation> SetDates(List<Operation> sessionOperations)
//         {
//             Console.Write($"Введите начальную дату периода (формат: {DataFormat}) или Enter для даты по умолчанию: ");
//             string startInput = Console.ReadLine() ?? "";
//
//             Console.Write($"Введите конечную дату периода (формат: {DataFormat}) или Enter для даты по умолчанию: ");
//             string endInput = Console.ReadLine() ?? "";
//
//             bool startDateValid = DateTime.TryParseExact(startInput, DataFormat,
//                 CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime userStartDate);
//
//             bool endDateValid = DateTime.TryParseExact(endInput, DataFormat,
//                 CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime userEndDate);
//
//             StartDate =
//                 (startDateValid && endDateValid && userStartDate < userEndDate) || (startDateValid && !endDateValid)
//                     ? userStartDate
//                     : operations.Min(op => op.Date).Date;
//             EndDate = (startDateValid && endDateValid && userStartDate < userEndDate) ||
//                       (!startDateValid && endDateValid)
//                 ? userEndDate
//                 : operations.Max(op => op.Date).Date;
//             return sessionOperations
//                 .Where(operation => operation.Date.Date >= StartDate.Date && operation.Date.Date <= EndDate.Date)
//                 .ToList();
//         }
//     }
// }


// todo подумать
