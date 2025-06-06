using AutoMapper;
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
    private readonly ITransactionsRibService _transactionsRibService;
    private readonly IMandatsService _mandatsService;


    public XmlSepaGeneratorService(
        ILogger<XmlSepaGeneratorService> logger,
        IHokenDbContext context,
        IMapper mapper,
        ITransactionsCBService transactionsCBService,
        ILiensSystempayTransactionsService liensSystempayTransactionsService,
        ILotPrelevementsService lotsPrelevementsService,
        ITransactionsRibService transactionsRibService,
        IMandatsService mandatsService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _lotsPrelevementsService = lotsPrelevementsService;
        _transactionsRibService = transactionsRibService;
        _mandatsService = mandatsService;
    }

    public async Task GenerateXml(List<List<TransactionPrelevementSepa>> lotsTransactionsSource, bool firstPrel, CancellationToken cancellationToken = default)
    {
        try
        {
            if (lotsTransactionsSource.Count > 0)
            {
                GroupHeader header = new()
                {
                    MessageId = "MSG20250424-001",
                    CreationDateTime = DateTime.UtcNow,
                    InitiatingPartyName = "HOKEN"
                };

                List<PaymentInfo> paymentInfos = [];
                foreach (List<TransactionPrelevementSepa> lot in lotsTransactionsSource)
                {
                    TransactionRib creditorRib = await _transactionsRibService.GetTransactionRibByIdAsync(lot[0].HokenRibId);
                    Mandat mandat = await _mandatsService.GetMandatByIdAsync(lot[0].MandatId);

                    PaymentInfo paymentInfo = new()
                    {
                        PaymentInfoId = lot[0].LotId.ToString(), // mettre le mandat ID dans le lot? pour les infos du crediteur
                        CreditorName = creditorRib.Titulaire,
                        CreditorAdress = creditorRib.Domiciliation,
                        CreditorCountry = "FR",
                        CreditorIBAN = creditorRib.Iban,
                        CreditorBIC = creditorRib.Bic,
                        CreditorIdentifier = mandat.ICS,
                        RequestedCollectionDate = lot[0].PrelevementDate!.Value.Date,
                        SequenceType = firstPrel ? "FRST" : "RCUR"
                    };

                    foreach (TransactionPrelevementSepa transaction in lot)
                    {
                        mandat = await _mandatsService.GetMandatByIdAsync(transaction.MandatId);
                        TransactionRib clientRib = await _transactionsRibService.GetTransactionRibByIdAsync(mandat.ClientRibId);
                        paymentInfo.Transactions.Add(new DirectDebitTransaction
                        {
                            EndToEndId = mandat.Id.ToString(),
                            MandateId = mandat.RumId,
                            MandateSignatureDate = mandat.DebutDate.DateTime,
                            DebtorName = clientRib.Titulaire,
                            DebtorCountry = "FR",
                            DebtorAdress = clientRib.Domiciliation,
                            DebtorIban = clientRib.Iban,
                            DebtorBic = clientRib.Bic,
                            Amount = (decimal)transaction.Montant,
                            Currency = "EUR",
                            RemittanceInfo = transaction.Libelle
                        });
                    }

                    paymentInfos.Add(paymentInfo);
                }

                System.Xml.Linq.XDocument doc = SepaXmlBuilder.BuildSepaDocument(header, paymentInfos);
                doc.Save("XML_Prelevements_Sepa/PRLV" + DateTimeOffset.Now.ToString("yyyyMMddHHmmss") + "_" + lotsTransactionsSource[0]?[0]?.LotId?.ToString().Substring(0, 6) + ".xml");
            }            
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création du fichier xml.", e);
        }
    }
}