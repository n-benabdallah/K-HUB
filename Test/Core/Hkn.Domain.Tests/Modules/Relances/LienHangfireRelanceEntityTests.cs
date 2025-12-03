using FluentAssertions;
using Hkn.Domain.Modules.Relances.Entities;
using NUnit.Framework;

namespace Hkn.Domain.Tests.Modules.Relances;

[TestFixture]
public class LienHangfireRelanceEntityTests
{
    [Test]
    public void New_LienHangfireRelanceEntity_Should_Have_Expected_Defaults()
    {
        // Arrange / Act
        var lien = new LienHangfireRelanceEntity
        {
            // Propriété required → on DOIT la définir
            HangfireId = string.Empty
        };

        // Assert – valeurs par défaut
        lien.ModuleId.Should().Be(Guid.Empty);
        lien.HangfireId.Should().BeEmpty(); // On a mis string.Empty, donc on vérifie ça
        lien.DateExecution.Should().Be(default(DateTimeOffset));
    }

    [Test]
    public void LienHangfireRelanceEntity_All_Properties_Should_Be_Settable()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var hangfireId = "job:12345";
        var dateExecution = DateTimeOffset.UtcNow.AddHours(2);

        var lien = new LienHangfireRelanceEntity
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,          // required → ok
            DateExecution = dateExecution
        };

        // Assert
        lien.ModuleId.Should().Be(moduleId);
        lien.HangfireId.Should().Be(hangfireId);
        lien.DateExecution.Should().Be(dateExecution);
    }
}
