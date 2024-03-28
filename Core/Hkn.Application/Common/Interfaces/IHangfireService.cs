using Hkn.Application.Modules.Relances.Models;
using System.Linq.Expressions;

namespace Hkn.Application.Common.Interfaces;
public interface IHangfireService
{
    string RegisterScheduledJob<T>(Expression<Func<T, Task>> expression, DateTime startTime);

    void AddOrUpdateRecurringJob<T>(Expression<Func<T, Task>> expression, Relance job);

    void Enqueue<T>(Expression<Func<T, Task>> expression);

    void RemoveScheduledJob(Relance job);

    void RemoveRecurringJob(Relance job);

    Relance GetRecurringJobById(Relance job);

    string GetCronFromFrequence(Relance job);
}
