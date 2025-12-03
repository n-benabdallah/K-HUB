using FluentAssertions;
using Hkn.Module.Relances.Models;

namespace Hkn.Module.Relances.Tests.Models;

[TestFixture]
public class LienHangfireRelanceModelTests
{
    [Test]
    public void New_LienHangfireRelance_Should_Have_Default_Values()
    {
        // Arrange / Act
        var lien = new LienHangfireRelance
        {
            // HangfireId est required, on doit le renseigner
            HangfireId = string.Empty
        };

        // Assert
        lien.ModuleId.Should().Be(Guid.Empty);
        lien.HangfireId.Should().BeEmpty();
        lien.DateExecution.Should().Be(default(DateTimeOffset));
    }

    [Test]
    public void LienHangfireRelance_All_Properties_Should_Be_Settable()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var hangfireId = "job-123";
        var dateExecution = DateTimeOffset.UtcNow.AddHours(1);

        // Act
        var lien = new LienHangfireRelance
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = dateExecution
        };

        // Assert
        lien.ModuleId.Should().Be(moduleId);
        lien.HangfireId.Should().Be(hangfireId);
        lien.DateExecution.Should().Be(dateExecution);
    }
}
