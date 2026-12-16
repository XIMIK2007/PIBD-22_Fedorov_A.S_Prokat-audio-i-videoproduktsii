using MediaRental.Reports.Builders;
using MediaRental.Repositories;
using Serilog;

namespace MediaRental.Reports;

public sealed class ReferenceReport(IClientRepository clients, IConsultantRepository consultants,
    IProductRepository products, ILogger logger)
{
    public void Save(string path, bool includeClients, bool includeConsultants, bool includeProducts)
    {
        logger.Information("Отчёт Word. Клиенты {Clients}, консультанты {Consultants}, продукция {Products}",
            includeClients, includeConsultants, includeProducts);
        try
        {
            if (!includeClients && !includeConsultants && !includeProducts)
                throw new ArgumentException("Выберите хотя бы один справочник.");
            var builder = new WordBuilder().AddTitle("Справочники проката");
            if (includeClients)
                builder.AddTitle("Клиенты").AddTable(
                    ["ID", "ФИО", "Телефон", "Почта", "Постоянный"],
                    clients.ReadClients().Select(x => new[] { x.Id.ToString(), x.FullName, x.Phone, x.Email, x.IsRegular ? "Да" : "Нет" }),
                    [500, 2500, 1500, 2800, 1300]);
            if (includeConsultants)
                builder.AddTitle("Продавцы консультанты").AddTable(
                    ["ID", "ФИО", "Телефон"],
                    consultants.ReadConsultants().Select(x => new[] { x.Id.ToString(), x.FullName, x.Phone }),
                    [700, 5000, 2900]);
            if (includeProducts)
                builder.AddTitle("Продукция").AddTable(
                    ["ID", "Название", "Инв. номер", "Тип / формат", "Жанры", "Исполнители / актёры", "Цена в день"],
                    products.ReadProducts().Select(x => new[] { x.Id.ToString(), x.Title, x.InventoryNumber,
                        Forms.FormTools.EnumLabel(x.ProductType) + " / " + Forms.FormTools.EnumLabel(x.DiscFormat),
                        string.Join(", ", Enum.GetValues<Entities.Enums.Genre>().Where(g => g != 0 && x.Genres.HasFlag(g)).Select(g => Forms.FormTools.EnumLabel(g))),
                        x.Performers + " / " + x.Actors, x.DailyPrice.ToString("0.00") }),
                    [400, 2000, 1100, 1100, 1300, 1700, 1000]);
            builder.Save(path);
            logger.Information("Отчёт Word сформирован {Path}", path);
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Ошибка формирования отчёта Word");
            throw;
        }
    }
}
