using Hangfire;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;

namespace Hkn.Module.Relances.Helpers;
internal static class RelanceHelpers
{
    public static string GetCronFromFrequence(Relance relance)
    {
        // Expressions générées grâce au site https://www.freeformatter.com/cron-expression-generator-quartz.html 
        // Penser à enlever les deux extrêmités (secondes et années) pour que ça corresponde à notre format
        return relance.Frequence switch
        {
            RelanceFrequence.Quotidien => $"0 {relance.DebutDate.Hour} ? * *",
            RelanceFrequence.QuotidienJO => $"0 {relance.DebutDate.Hour} * * 1-5",
            RelanceFrequence.Hebdomadaire => $"0 {relance.DebutDate.Hour} ? * {relance.DebutDate.DayOfWeek}",
            RelanceFrequence.BiMensuel => $"0 {relance.DebutDate.Hour} {relance.DebutDate.Day},{relance.DebutDate.AddDays(14).Day} * *",
            RelanceFrequence.Mensuel => $"0 {relance.DebutDate.Hour} {relance.DebutDate.Day} * ?",
            _ => Cron.Never(),
        };
    }
}
