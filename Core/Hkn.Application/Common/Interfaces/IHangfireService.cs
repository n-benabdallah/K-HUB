using System.Linq.Expressions;

namespace Hkn.Application.Common.Interfaces;
public interface IHangfireService
{
    string RegisterScheduledJob<T>(Expression<Func<T, Task>> expression, DateTime startTime);
    void AddOrUpdateRecurringJob<T>(Expression<Func<T, Task>> expression, string id, string cron);
    void Enqueue<T>(Expression<Func<T, Task>> expression);
    void RemoveScheduledJob(string id);
    void RemoveRecurringJob(string id);
    string GetJobStateById(string id);
}
