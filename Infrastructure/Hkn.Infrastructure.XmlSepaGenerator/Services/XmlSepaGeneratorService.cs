using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrastructure.XmlSepaGenerator.Models;
using Hkn.Module.Transactions.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Infrastructure.XmlSepaGenerator.Services;

public class XmlSepaGeneratorService : IXmlSepaGeneratorService
{
    private readonly ILogger<XmlSepaGeneratorService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILotPrelevementsService _lotsPrelevementsService;
    //private readonly ITransactionsService _transactionsService; // Dépendance de services circulaire
    private readonly IMandatsService _mandatsService;


    public XmlSepaGeneratorService(
        ILogger<XmlSepaGeneratorService> logger,
        IHokenDbContext context,
        IMapper mapper,
        ITransactionsCBService transactionsCBService,
        ILiensSystempayTransactionsService liensSystempayTransactionsService,
        ILotPrelevementsService lotsPrelevementsService,
        //ITransactionsService transactionsService,
        IMandatsService mandatsService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _lotsPrelevementsService = lotsPrelevementsService;
        //_transactionsService = transactionsService;
        _mandatsService = mandatsService;
    }

    public async Task GenerateXml(List<TransactionPrelevementSepa> lotTransactionsSource, bool firstPrel, CancellationToken cancellationToken = default)
    {
        // TODO : CORRIGER CETTE FONCTION POUR QU'ELLE GENERE LES INFOS A PARTIR DU LOT
        try
        {
            GroupHeader header = new()
            {
                MessageId = "MSG20250424-001", // ?
                CreationDateTime = DateTime.UtcNow,
                InitiatingPartyName = "HOKEN"
            };

            PaymentInfo paymentInfo = new()
            {
                PaymentInfoId = "PMT20250424-01",
                CreditorName = "HOKEN",
                CreditorIBAN = "FR7630004000031234567890143",
                CreditorBIC = "CMCIFR2B",
                CreditorIdentifier = "FR12ZZZ123456",
                RequestedCollectionDate = DateTime.Today.AddDays(5),
                SequenceType = firstPrel ? "FRST" : "RCUR"
            };

            foreach (TransactionPrelevementSepa transaction in lotTransactionsSource)
            {
                //TransactionPrelevementSepa transaction = await _transactionsService.GetTransactionPrelevementSepaByIdAsync(transactionId);
                Mandat mandat = await _mandatsService.GetMandatByIdAsync(transaction.MandatId);
                TransactionRib clientRib = new TransactionRib() { Titulaire = "Client", Bic = "CCBPFRPPGRE", Iban = "FR7616807004313651661821374", Domiciliation = "69100-VILLEURBANNE-FRANCE", Type = CoordonneesBancairesType.Defaut, Id = Guid.NewGuid() };

                paymentInfo.Transactions.Add(new DirectDebitTransaction
                {
                    EndToEndId = "FR93ZZZ868A00-2730-0000470207",
                    MandateId = "022145-1",
                    MandateSignatureDate = mandat.DebutDate.DateTime,
                    DebtorName = clientRib.Titulaire,
                    DebtorIban = clientRib.Iban,
                    Amount = ((decimal)transaction.Montant),
                    Currency = "EUR",
                    RemittanceInfo = transaction.Libelle
                });
            }

            System.Xml.Linq.XDocument doc = SepaXmlBuilder.BuildSepaDocument(header, paymentInfo);
            doc.Save("sepa_pain008.xml");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création du fichier xml.", e);
        }
    }
}