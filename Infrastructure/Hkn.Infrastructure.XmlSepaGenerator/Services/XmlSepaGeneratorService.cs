using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrastructure.XmlSepaGenerator.Models;
using Hkn.Module.Transactions.Interfaces;

namespace Hkn.Infrastructure.XmlSepaGenerator.Services;

public class XmlSepaGeneratorService : IXmlSepaGeneratorService
{
    public async void GenerateXml(LotPrelevements lotSource, CancellationToken cancellationToken = default)
    {
        // TODO : CORRIGER CETTE FONCTION POUR QU'ELLE GENERE LES INFOS A PARTIR DU LOT
        try
        {
            var header = new GroupHeader
            {
                MessageId = "MSG20250424-001",
                CreationDateTime = DateTime.UtcNow,
                InitiatingPartyName = "Ma Société"
            };

            var paymentInfo = new PaymentInfo
            {
                PaymentInfoId = "PMT20250424-01",
                CreditorName = "Ma Société",
                CreditorIBAN = "FR7630004000031234567890143",
                CreditorIdentifier = "FR12ZZZ123456",
                RequestedCollectionDate = DateTime.Today.AddDays(5),
                SequenceType = "RCUR"
            };

            paymentInfo.Transactions.Add(new DirectDebitTransaction
            {
                EndToEndId = Guid.NewGuid().ToString(),
                MandateId = "MANDAT001",
                MandateSignatureDate = new DateTime(2022, 06, 15),
                DebtorName = "Jean Dupont",
                DebtorIban = "FR7630006000011234567890189",
                Amount = 59.90m,
                RemittanceInfo = "Abonnement avril"
            });

            var doc = SepaXmlBuilder.BuildSepaDocument(header, paymentInfo);
            doc.Save("sepa_pain008.xml");

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création du fichier xml.", e);
        }
    }
}
