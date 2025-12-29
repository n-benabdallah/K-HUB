using AutoMapper;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Mappings;
using Microsoft.Extensions.Logging.Abstractions;
using System.Runtime.Serialization;

namespace Hkn.Application.UnitTests.Modules.Transactions.Mappings;

[TestFixture]
public class TransactionProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        var configuration = new MapperConfiguration(
            cfg =>
            {
                cfg.AddProfile<TransactionProfile>();
            },
            NullLoggerFactory.Instance // adapté à ta version actuelle où ça compile
        );

        _mapper = configuration.CreateMapper();
    }

    [Test]
    public void Should_Map_Montant_From_MontantInitial_In_CreerAbonnementPremierPaiementCommand()
    {
        // Arrange
        var sourceType = typeof(CreerAbonnementPremierPaiementCommand);
        var destType = typeof(CreerTransactionPrelevementCBCommand);

        // On évite les problèmes de "required" en instanciant sans appeler le ctor
        var source = (CreerAbonnementPremierPaiementCommand)FormatterServices
            .GetUninitializedObject(sourceType);

        var montantInitialProp = sourceType.GetProperty("MontantInitial");
        Assert.That(montantInitialProp, Is.Not.Null,
            "La propriété MontantInitial n'existe pas sur CreerAbonnementPremierPaiementCommand");

        // On met une valeur entière, convertie dynamiquement au bon type (decimal, double, etc.)
        var rawValue = 123;
        var valueToSet = Convert.ChangeType(rawValue, montantInitialProp!.PropertyType);
        montantInitialProp.SetValue(source, valueToSet);

        // Act
        var dest = _mapper.Map<CreerTransactionPrelevementCBCommand>(source);

        // Assert
        var montantProp = destType.GetProperty("Montant");
        Assert.That(montantProp, Is.Not.Null,
            "La propriété Montant n'existe pas sur CreerTransactionPrelevementCBCommand");

        var mappedValue = montantProp!.GetValue(dest);
        var expectedValue = Convert.ChangeType(rawValue, montantProp.PropertyType);

        Assert.That(mappedValue, Is.EqualTo(expectedValue),
            "Montant devrait être mappé depuis MontantInitial.");
    }
}
