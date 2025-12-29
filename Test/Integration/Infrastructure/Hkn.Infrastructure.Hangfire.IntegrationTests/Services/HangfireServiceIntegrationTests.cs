using FluentAssertions;
using Hangfire;
using Hangfire.MemoryStorage;
using Hangfire.Storage;
using Hkn.Infrastructure.Hangfire.Services;

namespace Hkn.Infrastructure.IntegrationTests.Hangfire;

[TestFixture]
public class HangfireServiceIntegrationTests
{
    private HangfireService _service = null!;

    // Petit job "bidon" pour tester les expressions de Hangfire
    public class DummyJob
    {
        public Task ExecuteAsync() => Task.CompletedTask;
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        // On force Hangfire à utiliser un storage en mémoire pour les tests
        GlobalConfiguration.Configuration.UseMemoryStorage();

        _service = new HangfireService();
    }

    [SetUp]
    public void SetUp()
    {
        // On nettoie un minimum entre les tests
        var monitor = JobStorage.Current.GetMonitoringApi();

        // Nettoyage des jobs en file d'attente
        var enqueued = monitor.EnqueuedJobs("default", 0, int.MaxValue);
        foreach (var job in enqueued)
        {
            BackgroundJob.Delete(job.Key);
        }

        // Nettoyage des jobs planifiés
        var scheduled = monitor.ScheduledJobs(0, int.MaxValue);
        foreach (var job in scheduled)
        {
            BackgroundJob.Delete(job.Key);
        }

        // Nettoyage des recurring jobs
        using var connection = JobStorage.Current.GetConnection();
        var recurringJobs = connection.GetRecurringJobs();
        foreach (var r in recurringJobs)
        {
            RecurringJob.RemoveIfExists(r.Id);
        }
    }

    // --------------------------------------------------------------------
    // RegisterScheduledJob
    // --------------------------------------------------------------------

    [Test]
    public void RegisterScheduledJob_Should_Create_Scheduled_Job_With_Correct_Method()
    {
        // Arrange
        var startTime = DateTime.Now.AddMinutes(10);

        // Act
        var jobId = _service.RegisterScheduledJob<DummyJob>(
            j => j.ExecuteAsync(),
            startTime);

        // Assert
        jobId.Should().NotBeNullOrWhiteSpace();

        using var connection = JobStorage.Current.GetConnection();
        var jobData = connection.GetJobData(jobId);

        jobData.Should().NotBeNull();
        jobData!.Job.Should().NotBeNull();
        jobData.Job.Type.Should().Be(typeof(DummyJob));
        jobData.Job.Method.Name.Should().Be(nameof(DummyJob.ExecuteAsync));
        jobData.State.Should().Be("Scheduled");
    }

    // --------------------------------------------------------------------
    // GetJobStateById
    // --------------------------------------------------------------------

    [Test]
    public void GetJobStateById_Should_Return_Current_State()
    {
        // Arrange
        var jobId = BackgroundJob.Enqueue<DummyJob>(j => j.ExecuteAsync());

        // Act
        var state = _service.GetJobStateById(jobId);

        // Assert
        state.Should().NotBeNullOrWhiteSpace();
        state.Should().BeOneOf("Enqueued", "Scheduled", "Processing", "Succeeded", "Failed");
    }

    // --------------------------------------------------------------------
    // Enqueue
    // --------------------------------------------------------------------

    [Test]
    public void Enqueue_Should_Push_Job_In_Default_Queue()
    {
        // Act
        _service.Enqueue<DummyJob>(j => j.ExecuteAsync());

        // Assert
        var monitor = JobStorage.Current.GetMonitoringApi();
        var enqueued = monitor.EnqueuedJobs("default", 0, 10);

        enqueued.Should().NotBeEmpty();
        enqueued.Any(j =>
                j.Value.Job.Type == typeof(DummyJob) &&
                j.Value.Job.Method.Name == nameof(DummyJob.ExecuteAsync))
            .Should()
            .BeTrue();
    }

    // --------------------------------------------------------------------
    // AddOrUpdateRecurringJob
    // --------------------------------------------------------------------

    [Test]
    public void AddOrUpdateRecurringJob_Should_Register_Recurring_Job_With_Id_And_Cron()
    {
        // Arrange
        var id = "relance-recurring-test";
        var cron = Cron.Daily();

        // Act
        _service.AddOrUpdateRecurringJob<DummyJob>(j => j.ExecuteAsync(), id, cron);

        // Assert
        using var connection = JobStorage.Current.GetConnection();
        var recurringJobs = connection.GetRecurringJobs();

        var job = recurringJobs.SingleOrDefault(x => x.Id == id);
        job.Should().NotBeNull();
        job!.Cron.Should().Be(cron);

        // On vérifie aussi la TimeZone configurée dans le service
        job.TimeZoneId.Should().Be(TimeZoneInfo.Local.Id);
    }

    // --------------------------------------------------------------------
    // RemoveScheduledJob
    // --------------------------------------------------------------------
    [Test]
    public void RemoveScheduledJob_Should_Mark_Job_As_Deleted()
    {
        // Arrange
        var start = DateTime.Now.AddMinutes(5);

        var id = _service.RegisterScheduledJob<HangfireServiceIntegrationTests.DummyJob>(
            j => j.ExecuteAsync(),
            start);

        // Sanity check : le job existe bien avant suppression
        using (var beforeConn = JobStorage.Current.GetConnection())
        {
            var beforeData = beforeConn.GetJobData(id);
            beforeData.Should().NotBeNull();
            beforeData!.State.Should().Be("Scheduled");
        }

        // Act
        _service.RemoveScheduledJob(id);

        // Assert
        using var conn = JobStorage.Current.GetConnection();
        var jobData = conn.GetJobData(id);

        jobData.Should().NotBeNull();
        jobData!.State.Should().Be("Deleted");
    }

    [Test]
    public void RemoveScheduledJob_Should_Remove_Job_From_ScheduledList()
    {
        // Arrange
        var start = DateTime.Now.AddMinutes(5);

        var id = _service.RegisterScheduledJob<HangfireServiceIntegrationTests.DummyJob>(
            j => j.ExecuteAsync(),
            start);

        var monitor = JobStorage.Current.GetMonitoringApi();

        var scheduledBefore = monitor.ScheduledJobs(0, int.MaxValue);
        scheduledBefore
            .Select(j => j.Key)
            .Should()
            .Contain(id);

        // Act
        _service.RemoveScheduledJob(id);

        // Assert
        var scheduledAfter = monitor.ScheduledJobs(0, int.MaxValue);
        scheduledAfter
            .Select(j => j.Key)
            .Should()
            .NotContain(id);
    }


    // --------------------------------------------------------------------
    // RemoveRecurringJob
    // --------------------------------------------------------------------

    [Test]
    public void RemoveRecurringJob_Should_Remove_Recurring_Job()
    {
        // Arrange
        var id = "relance-recurring-delete";
        RecurringJob.AddOrUpdate<DummyJob>(id, j => j.ExecuteAsync(), Cron.Daily());

        using (var connection = JobStorage.Current.GetConnection())
        {
            connection.GetRecurringJobs().Any(r => r.Id == id).Should().BeTrue();
        }

        // Act
        _service.RemoveRecurringJob(id);

        // Assert
        using (var connection = JobStorage.Current.GetConnection())
        {
            connection.GetRecurringJobs().Any(r => r.Id == id).Should().BeFalse();
        }
    }
}
