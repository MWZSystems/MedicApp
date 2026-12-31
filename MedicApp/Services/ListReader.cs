using MedicApp.Models.Entities;
using MedicApp.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Trainify.Data;
namespace MedicApp.Services;

public class ListReader(TrainifyDbContext shared, MedicalClock clock)
{
    public async Task<ListPage<T>> PageAsync<T>(IQueryable<T> query, Microsoft.AspNetCore.Mvc.Controller controller, string? search, CancellationToken ct) where T : MedicalRecord
    {
        var items = await query.ToPageAsync(controller);
        var info = (PageInfo)controller.ViewData[Paging.ViewDataKey()]!;
        return new ListPage<T> { Items = items, Total = info.Total, Page = info.Number, Query = search ?? "" };
    }

    public async Task<Dictionary<int, string>> NamesAsync(IEnumerable<int> ids, CancellationToken ct)
    {
        var keys = ids.Distinct().ToArray();
        return await shared.People.AsNoTracking().Where(x => keys.Contains(x.Id)).Select(x => new { x.Id, Name = x.EmployeeNumber + " · " + x.FirstName + " " + (x.LastName ?? "") }).ToDictionaryAsync(x => x.Id, x => x.Name, ct);
    }
    /// <summary>Periodo de la consulta en UTC y los dos filtros de fecha que lo muestran en la pantalla.</summary>
    public (DateTime Start, DateTime End, ListFilter From, ListFilter To) Range(DateTime? from, DateTime? to)
    {
        var start = (from ?? clock.Local(clock.UtcNow).Date.AddDays(-30)).Date;
        var end = (to ?? start.AddDays(60)).Date.AddDays(1);
        if (end <= start || (end - start).TotalDays > 93) { throw new MedicalRuleException("InvalidRange"); }
        static string Day(DateTime value) => value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        return (clock.ToUtc(start), clock.ToUtc(end), new("from", "From", Date: true, DefaultValue: Day(start)), new("to", "To", Date: true, DefaultValue: Day(end.AddDays(-1))));
    }
}
