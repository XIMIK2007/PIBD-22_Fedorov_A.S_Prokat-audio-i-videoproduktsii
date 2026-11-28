using MediaRental.Reports.Builders;
using MediaRental.Repositories;
using Serilog;

namespace MediaRental.Reports;

public sealed class OperationsReport(IConsultantRepository consultants, IRentalRepository rentals,
    IRentalReturnRepository returns, ILogger logger)
{
    public void Save(string path, int consultantId, DateTime start, DateTime end)
    {
        logger.Information("Отчёт Excel. Консультант {ConsultantId}, период {Start} — {End}", consultantId, start, end);
        try
        {
            if (start.Date > end.Date)
                throw new ArgumentException("Начало периода не может быть позже окончания.");
            var consultant = consultants.ReadConsultantById(consultantId)
                ?? throw new ArgumentException("Выберите консультанта.");
            var allRentals = rentals.ReadRentals().ToList();
            var byId = allRentals.ToDictionary(x => x.Id);
            var issued = allRentals.Where(x => x.ConsultantId == consultantId &&
                x.RentalDate.Date >= start.Date && x.RentalDate.Date <= end.Date)
                .Select(x => new OperationRow(x.RentalDate, "Выдача", x.Id, x.Items.Count(), 0, 0m));
            var received = returns.ReadRentalReturns().Where(x => x.ConsultantId == consultantId &&
                x.ReturnDate.Date >= start.Date && x.ReturnDate.Date <= end.Date)
                .Select(x => new OperationRow(x.ReturnDate, "Возврат", x.RentalId, 0,
                    byId[x.RentalId].Items.Count(), x.PaidAmount));
            var rows = issued.Concat(received).OrderBy(x => x.Date).ThenBy(x => x.RentalId).ToList();
            new ExcelBuilder()
                .AddTitle("Операции продавца консультанта")
                .AddText(consultant.FullName)
                .AddText($"Период с {start:dd.MM.yyyy} по {end:dd.MM.yyyy}")
                .AddTable(["Дата", "Операция", "Номер проката", "Выдано дисков", "Возвращено дисков", "Выручка, руб."],
                    rows.Select(x => new object?[] { x.Date, x.Kind, x.RentalId, x.Issued, x.Returned, x.Revenue }),
                    ["Итого", "", "", rows.Sum(x => x.Issued), rows.Sum(x => x.Returned), rows.Sum(x => x.Revenue)])
                .Save(path);
            logger.Information("Отчёт Excel сформирован {Path}, строк {Count}", path, rows.Count);
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Ошибка формирования отчёта Excel");
            throw;
        }
    }

    private sealed record OperationRow(DateTime Date, string Kind, int RentalId, int Issued, int Returned, decimal Revenue);
}
