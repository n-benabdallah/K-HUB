using Hangfire;
using Hangfire.Storage;
using Hkn.Application.Common.Interfaces;
using System.Linq.Expressions;

namespace Hkn.Infrastructure.Hangfire.Services;
public class HangfireService : IHangfireService
{
    public string RegisterScheduledJob<T>(Expression<Func<T, Task>> expression, DateTime startTime)
    {
        TimeSpan intervalle = startTime - DateTime.Now;
        return BackgroundJob.Schedule<T>(expression, intervalle);
    }

    public string GetJobStateById(string id)
    {
        //JobData test = JobStorage.Current.GetConnection().GetJobData(Id);
        return JobStorage.Current.GetConnection().GetJobData(id).State;
    }

    public void AddOrUpdateRecurringJob<T>(Expression<Func<T, Task>> expression, string id, string cron)
    {
        RecurringJob.AddOrUpdate<T>(id, expression, cron, new RecurringJobOptions
        {
            TimeZone = TimeZoneInfo.Local
        });
    }

    public void Enqueue<T>(Expression<Func<T, Task>> expression)
    {
        _ = BackgroundJob.Enqueue<T>(expression);
    }

    public void RemoveScheduledJob(string id)
    {
        _ = BackgroundJob.Delete(id);
    }

    public void RemoveRecurringJob(string id)
    {
        RecurringJob.RemoveIfExists(id);
    }
}
