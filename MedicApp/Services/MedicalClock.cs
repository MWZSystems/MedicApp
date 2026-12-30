using Microsoft.Extensions.Options;
namespace MedicApp.Services;

public class MedicalClock(IOptions<MedicalOptions> options, TimeProvider time)
{
    // Windows todavía da a Chihuahua UTC-7. Su hora es fija, UTC-6, desde el 30 de octubre de 2022; en «Etc/GMT+6» el signo va al revés.
    public TimeZoneInfo Zone { get; } = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZoneId == "America/Chihuahua" ? "Etc/GMT+6" : options.Value.TimeZoneId);
    public DateTime UtcNow => time.GetUtcNow().UtcDateTime;
    public DateTime Local(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);
    public DateTime ToUtc(DateTime local)
    {
        local = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        if (Zone.IsInvalidTime(local) || Zone.IsAmbiguousTime(local))
        {
            throw new MedicalRuleException("InvalidTime");
        }
        return TimeZoneInfo.ConvertTimeToUtc(local, Zone);
    }
}
