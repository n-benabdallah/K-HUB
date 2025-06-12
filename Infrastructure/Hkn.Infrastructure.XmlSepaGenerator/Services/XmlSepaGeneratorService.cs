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
        _transactionsRibService = transactionsRibService;
        _mandatsService = mandatsService;
    }

    public async Task GenerateXmlPrelevement(List<List<TransactionPrelevementSepa>> lotsTransactionsSource, bool firstPrel, CancellationToken cancellationToken = default)
    {
        try
        {
            if (lotsTransactionsSource.Count > 0)
            {
                GroupHeader header = new()
                {
                    MessageId = "PREL" + DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                    CreationDateTime = DateTime.UtcNow,
                    InitiatingPartyName = "HOKEN"
                };

                List<PrelevementPaymentInfo> paymentInfos = [];
                foreach (List<TransactionPrelevementSepa> lot in lotsTransactionsSource)
                {
                    TransactionRib creditorRib = await _transactionsRibService.GetTransactionRibByIdAsync(lot[0].HokenRibId);
                    Mandat mandat = await _mandatsService.GetMandatByIdAsync(lot[0].MandatId);

                    PrelevementPaymentInfo paymentInfo = new()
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

                System.Xml.Linq.XDocument doc = SepaXmlBuilder.BuildPrelevementSepaDocument(header, paymentInfos);
                doc.Save("XML_Prelevements_Sepa/PRLV" + DateTimeOffset.Now.ToString("yyyyMMddHHmmss") + "_" + lotsTransactionsSource[0]?[0]?.LotId?.ToString().Substring(0, 6) + ".xml");
            }            
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création du fichier xml.", e);
        }
    }

    public async Task GenerateXmlVirement(List<List<TransactionVirement>> lotTransactionsSource, CancellationToken cancellationToken = default)
    {
        try
        {
            if (lotTransactionsSource.Count > 0)
            {
                GroupHeader header = new()
                {
                    MessageId = "VIR" + DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                    CreationDateTime = DateTime.UtcNow,
                    InitiatingPartyName = "HOKEN"
                };

                List<VirementPaymentInfo> paymentInfos = [];

                foreach (List<TransactionVirement> lot in lotTransactionsSource)
                {
                    TransactionRib debtorRib = await _transactionsRibService.GetTransactionRibByIdAsync(lot[0].HokenRibId);

                    VirementPaymentInfo paymentInfo = new()
                    {
                        PaymentInfoId = lot[0].LotId.ToString()/*.Substring(0, lot[0].LotId.ToString().Length-2)*/,
                        DebtorName = debtorRib.Titulaire,
                        DebtorAdress = debtorRib.Domiciliation,
                        DebtorCountry = "FR",
                        DebtorIBAN = debtorRib.Iban,
                        DebtorBIC = debtorRib.Bic,
                        RequestedExecutionDate = lot[0].VirementDate!.Value.Date, // date de virement précisée
                        Currency = "EUR"
                    };

                    foreach (TransactionVirement transaction in lot)
                    {
                        TransactionRib beneficiaryRib = await _transactionsRibService.GetTransactionRibByIdAsync(transaction.ClientRibId);

                        paymentInfo.Transactions.Add(new CreditTransferTransaction
                        {
                            EndToEndId = transaction.Id.ToString()/*.Substring(0, transaction.Id.ToString().Length - 2)*/,
                            CreditorName = beneficiaryRib.Titulaire,
                            CreditorCountry = "FR",
                            CreditorAdress = beneficiaryRib.Domiciliation,
                            CreditorIban = beneficiaryRib.Iban,
                            CreditorBic = beneficiaryRib.Bic,
                            Amount = (decimal)transaction.Montant,
                            Currency = "EUR",
                            RemittanceInfo = transaction.Libelle
                        });
                    }

                    paymentInfos.Add(paymentInfo);
                }

                System.Xml.Linq.XDocument doc = SepaXmlBuilder.BuildVirementSepaDocument(header, paymentInfos);
                doc.Save("XML_Virements_Sepa/VIR" + DateTimeOffset.Now.ToString("yyyyMMddHHmmss") + "_" + lotTransactionsSource[0]?[0]?.LotId?.ToString().Substring(0, 6) + ".xml");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création du fichier de virement SEPA.", e);
        }
    }
}