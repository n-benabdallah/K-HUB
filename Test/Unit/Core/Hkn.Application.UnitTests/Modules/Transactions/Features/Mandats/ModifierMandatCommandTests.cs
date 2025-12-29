using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Features.Mandats;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using System.Reflection;
using System.Runtime.Serialization;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Mandats;

[TestFixture]
public class ModifierMandatCommandTests
{
    private Mock<IMandatsService> _mandatsServiceMock = null!;
    private Mock<ITransactionsRibService> _transactionsRibServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private IRequestHandler<ModifierMandatCommand, Mandat> _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _mandatsServiceMock = new Mock<IMandatsService>();
        _transactionsRibServiceMock = new Mock<ITransactionsRibService>();
        _contextMock = new Mock<IHokenDbContext>();

        var handlerType = typeof(ModifierMandatCommand)
            .GetNestedType("Handler", BindingFlags.NonPublic);

        _handler = (IRequestHandler<ModifierMandatCommand, Mandat>)Activator.CreateInstance(
                       handlerType!,
                       _mandatsServiceMock.Object,
                       _transactionsRibServiceMock.Object,
                       _contextMock.Object)!;
    }

    private static Mandat CreateMandat(Guid hokenRibId, Guid clientRibId)
    {
        // On évite les problèmes de "required" en créant l'objet sans appeler son ctor
        var mandat = (Mandat)FormatterServices.GetUninitializedObject(typeof(Mandat));
        mandat.HokenRibId = hokenRibId;
        mandat.ClientRibId = clientRibId;
        return mandat;
    }

    [Test]
    public async Task Handle_Should_Check_Ribs_Update_Mandat_SaveChanges_And_Return_Result()
    {
        // Arrange
        var hokenRibId = Guid.NewGuid();
        var clientRibId = Guid.NewGuid();

        var mandat = CreateMandat(hokenRibId, clientRibId);
        var updatedMandat = (Mandat)FormatterServices.GetUninitializedObject(typeof(Mandat));

        var cancellationToken = new CancellationTokenSource().Token;

        // Vérification des deux RIB (on se fiche de la valeur retournée dans ce test)
        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(
                hokenRibId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionRib)null!);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(
                clientRibId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionRib)null!);

        _mandatsServiceMock
            .Setup(s => s.UpdateMandatAsync(
                mandat,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedMandat);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new ModifierMandatCommand
        {
            Mandat = mandat
        };

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(updatedMandat));

        _transactionsRibServiceMock.Verify(s =>
                s.GetTransactionRibByIdAsync(
                    hokenRibId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _transactionsRibServiceMock.Verify(s =>
                s.GetTransactionRibByIdAsync(
                    clientRibId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _mandatsServiceMock.Verify(s =>
                s.UpdateMandatAsync(
                    mandat,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
