using Hangfire;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;

namespace Hkn.Module.Relances.Helpers;
internal static class RelanceHelpers
{
    public static string GetCronFromFrequence(Relance relance)
    {
        if (relance.DebutDate == null)
        {
            throw new Exception("Pas de date renseignée");
        }

        // TODO : changer les crons en déclaration mauelle
        return relance.Frequence switch
        {
            RelanceFrequence.Quotidien => Cron.Daily(relance.DebutDate.Value.Hour),
            RelanceFrequence.QuotidienJO => $"0 {relance.DebutDate.Value.Hour} * * 1-5",
            RelanceFrequence.Hebdomadaire => Cron.Weekly(relance.DebutDate.Value.DayOfWeek, relance.DebutDate.Value.Hour),
            RelanceFrequence.BiMensuel => $"0 {relance.DebutDate.Value.Hour} {relance.DebutDate.Value.Day},{relance.DebutDate.Value.AddDays(14).Day} * *",
            RelanceFrequence.Mensuel => Cron.Monthly(relance.DebutDate.Value.Day, relance.DebutDate.Value.Hour),
            _ => Cron.Never(),
        };
    }
}
