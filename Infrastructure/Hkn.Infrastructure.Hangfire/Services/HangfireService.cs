using Hangfire;
using Hangfire.Storage;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;
using System.Linq.Expressions;

namespace Hkn.Infrastructure.Hangfire.Services;
public class HangfireService : IHangfireService
{
    public string RegisterScheduledJob<T>(Expression<Func<T, Task>> expression, DateTime startTime)
    {
        TimeSpan intervalle = startTime - DateTime.Now;
        return BackgroundJob.Schedule<T>(expression, intervalle);
    }

    public string GetCronFromFrequence(Relance relance)
    {
        if (relance.DebutDate == null)
        {
            throw new Exception("Pas de date renseignée");
        }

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

    public string RescheduleJob(string jobId)
    {
        JobData job = JobStorage.Current.GetConnection().GetJobData(jobId);

        if (job == null)
        {
            throw new Exception("Cette tâche n'existe pas");
        }

        
        return "'ok'";
    }

    public string GetjobStateById(string Id)
    {

        JobData test = JobStorage.Current.GetConnection().GetJobData(Id);
        return JobStorage.Current.GetConnection().GetJobData(Id).State;

    }
    public void AddOrUpdateRecurringJob<T>(Expression<Func<T, Task>> expression, Relance relance)
    {
        RecurringJob.AddOrUpdate<T>(relance.Id.ToString(), expression, GetCronFromFrequence(relance), new RecurringJobOptions
        {
            TimeZone = TimeZoneInfo.Local
        });
    }

    public void Enqueue<T>(Expression<Func<T, Task>> expression)
    {
        _ = BackgroundJob.Enqueue<T>(expression);
    }

    public void RemoveScheduledJob(Relance relance)
    {
        _ = BackgroundJob.Delete(relance.Id.ToString());
    }

    public void RemoveRecurringJob(Relance relance)
    {
        RecurringJob.RemoveIfExists(relance.Id.ToString());
    }
}
