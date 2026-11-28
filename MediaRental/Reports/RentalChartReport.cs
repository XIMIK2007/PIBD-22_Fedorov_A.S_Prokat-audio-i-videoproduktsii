using MediaRental.Reports.Builders;
using MediaRental.Repositories;
using Serilog;

namespace MediaRental.Reports;

public sealed class RentalChartReport(IRentalRepository rentals, IConsultantRepository consultants, ILogger logger)
{
    public void Save(string path, DateTime date)
    {
        logger.Information("Отчёт PDF. Дата {Date}", date.Date);
        try
        {
            var names = consultants.ReadConsultants().ToDictionary(x => x.Id, x => x.FullName);
            var groups = rentals.ReadRentals().Where(x => x.RentalDate.Date == date.Date)
                .GroupBy(x => x.ConsultantId)
                .Select(g => new { Id = g.Key, Count = g.Sum(x => x.Items.Count()) })
                .OrderByDescending(x => x.Count).ThenBy(x => x.Id).ToList();
            var labels = groups.Select(x => $"{names[x.Id]} (№{x.Id})").ToArray();
            var values = groups.Select(x => (double)x.Count).ToArray();
            var builder = new PdfBuilder().AddTitle("Выдача дисков по консультантам")
                .AddText($"Дата {date:dd.MM.yyyy}. Всего выдано дисков {groups.Sum(x => x.Count)}.");
            builder.AddPieChart(labels, values);
            foreach (var group in groups)
                builder.AddText($"{names[group.Id]} (№{group.Id}) — {group.Count} дисков");
            builder.Save(path);
            logger.Information("Отчёт PDF сформирован {Path}", path);
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Ошибка формирования отчёта PDF");
            throw;
        }
    }
}
