using System.Globalization;
using System.Xml.Linq;

namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class SepaXmlBuilder
{
    public static XDocument BuildPrelevementSepaDocument(GroupHeader header,List<PrelevementPaymentInfo> paymentInfos)
    {
        XNamespace ns = "urn:iso:std:iso:20022:tech:xsd:pain.008.001.02";
 
        XElement conteneur = new XElement(ns + "CstmrDrctDbtInitn", BuildPrelevementGroupHeader(header, paymentInfos, ns));
        foreach (PrelevementPaymentInfo pi in paymentInfos)
        {
            conteneur.Add(BuildPrelevementPaymentInfo(pi, ns));
        }

        XDocument doc = new XDocument(
            new XElement(ns + "Document",
                conteneur
            )
        );       

        return doc;
    }

    public static XDocument BuildVirementSepaDocument(GroupHeader header, List<VirementPaymentInfo> paymentInfos)
    {
        XNamespace ns = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.03"; 
        XElement conteneur = new XElement(ns + "CstmrCdtTrfInitn", BuildVirementGroupHeader(header, paymentInfos, ns));

        foreach (VirementPaymentInfo pi in paymentInfos)
        {
            conteneur.Add(BuildVirementPaymentInfo(pi, ns));
        }

        return new XDocument(
            new XElement(ns + "Document", conteneur)
        );
    }

    private static XElement BuildPrelevementGroupHeader(GroupHeader header, List<PrelevementPaymentInfo> paymentInfos, XNamespace ns)
    {
        return new XElement(ns + "GrpHdr",
            new XElement(ns + "MsgId", header.MessageId), // // Identifiant unique du fichier
            new XElement(ns + "CreDtTm", header.CreationDateTime.ToString("yyyy-MM-ddTHH:mm:ss")), // Date/heure de création
            new XElement(ns + "NbOfTxs", paymentInfos.Sum(sousListe => sousListe.Transactions.Count)), // Nombre total de prélèvements
            new XElement(ns + "CtrlSum", paymentInfos.Sum(sousListe => sousListe.Transactions.Sum(e => e.Amount))), // Somme totale de tous les montants
            new XElement(ns + "InitgPty",
                new XElement(ns + "Nm", header.InitiatingPartyName) //Nom du créancier 
            )
        );
    }

    private static XElement BuildVirementGroupHeader(GroupHeader header, List<VirementPaymentInfo> paymentInfos, XNamespace ns)
    {
        return new XElement(ns + "GrpHdr",
            new XElement(ns + "MsgId", header.MessageId), // // Identifiant unique du fichier
            new XElement(ns + "CreDtTm", header.CreationDateTime.ToString("yyyy-MM-ddTHH:mm:ss")), // Date/heure de création
            new XElement(ns + "NbOfTxs", paymentInfos.Sum(sousListe => sousListe.Transactions.Count)), // Nombre total de prélèvements
            new XElement(ns + "CtrlSum", paymentInfos.Sum(sousListe => sousListe.Transactions.Sum(e => e.Amount))), // Somme totale de tous les montants
            new XElement(ns + "InitgPty",
                new XElement(ns + "Nm", header.InitiatingPartyName) //Nom du créancier 
            )
        );
    }

    private static XElement BuildPrelevementPaymentInfo(PrelevementPaymentInfo pi, XNamespace ns)
    {
        
        XElement pmtInf = new XElement(ns + "PmtInf",
            new XElement(ns + "PmtInfId", pi.PaymentInfoId), // Identifiant du lot
            new XElement(ns + "PmtMtd", "DD"), // Méthode de paiement : DD = Direct Debit
            new XElement(ns + "BtchBookg", true), // Virement en lot (batch) ou unitaire
            new XElement(ns + "NbOfTxs", pi.Transactions.Count), // Nombre de transactions dans ce lot
            new XElement(ns + "CtrlSum", pi.Transactions.Sum(t => t.Amount).ToString("F2", CultureInfo.InvariantCulture)), // Somme des montants du lot
            new XElement(ns + "PmtTpInf", // Détail du type de paiement
                new XElement(ns + "SvcLvl", new XElement(ns + "Cd", "SEPA")), 
                new XElement(ns + "LclInstrm", new XElement(ns + "Cd", "CORE")),
                new XElement(ns + "SeqTp", pi.SequenceType)
            ),
            new XElement(ns + "ReqdColltnDt", pi.RequestedCollectionDate.ToString("yyyy-MM-dd")), // Date d’exécution demandée
            new XElement(ns + "Cdtr", // Informations sur le créancier (nom, adresse postale)
                new XElement(ns + "Nm", pi.CreditorName),
                new XElement(ns + "PstlAdr",
                    new XElement(ns + "Ctry", pi.CreditorCountry),
                    new XElement(ns + "AdrLine", pi.CreditorName),
                    new XElement(ns + "AdrLine", pi.CreditorAdress)
                )
            ), 
            new XElement(ns + "CdtrAcct", // Compte bancaire du créancier
                new XElement(ns + "Id", new XElement(ns + "IBAN", pi.CreditorIBAN)), // IBAN du créancier
                new XElement(ns + "Ccy", "EUR")
            ),
            new XElement(ns + "CdtrAgt", // Banque du créancier (via BIC)
                new XElement(ns + "FinInstnId", new XElement(ns + "BIC", pi.CreditorBIC))
            ),
            new XElement(ns + "ChrgBr", "SLEV"),
            new XElement(ns + "CdtrSchmeId", // Identifiant créancier SEPA

                new XElement(ns + "Id",
                    new XElement(ns + "PrvtId",
                        new XElement(ns + "Othr",
                            new XElement(ns + "Id", pi.CreditorIdentifier), // ICS
                            new XElement(ns + "SchmeNm", new XElement(ns + "Prtry", "SEPA"))
                        )
                    )
                )
            )
        );

        foreach (DirectDebitTransaction tx in pi.Transactions)
        {
            pmtInf.Add(
                new XElement(ns + "DrctDbtTxInf",
                    new XElement(ns + "PmtId", // Identifiants du paiement
                        new XElement(ns + "InstrId", tx.EndToEndId), // ID interne (du créancier)
                        new XElement(ns + "EndToEndId", tx.EndToEndId) // ID unique visible par créancier et débiteur
                    ),
                    new XElement(ns + "InstdAmt", // Montant prélevé
                        tx.Amount.ToString("F2", CultureInfo.InvariantCulture),
                        new XAttribute("Ccy", "EUR")
                    ),
                    new XElement(ns + "DrctDbtTx", // Données du mandat
                        new XElement(ns + "MndtRltdInf", // Détail du mandat
                            new XElement(ns + "MndtId", tx.MandateId), // Référence du mandat
                            new XElement(ns + "DtOfSgntr", tx.MandateSignatureDate.ToString("yyyy-MM-dd")), // Date de signature du mandat
                            new XElement(ns + "AmdmntInd", false) // True si le mandat a été modifié depuis sa signature
                        )
                    ),
                    new XElement(ns + "DbtrAgt", // Banque du débiteur (via BIC)
                        new XElement(ns + "FinInstnId", new XElement(ns + "BIC", tx.DebtorBic))
                    ),
                    new XElement(ns + "Dbtr", // Nom et adresse du débiteur
                        new XElement(ns + "Nm", tx.DebtorName),
                        new XElement(ns + "PstlAdr",
                            new XElement(ns + "Ctry", tx.DebtorCountry),
                            new XElement(ns + "AdrLine", tx.DebtorName),
                            new XElement(ns + "AdrLine", tx.DebtorAdress)
                        )
                    ),
                    new XElement(ns + "DbtrAcct", // Compte bancaire débité (IBAN)
                        new XElement(ns + "Id", new XElement(ns + "IBAN", tx.DebtorIban))
                    ),
                    new XElement(ns + "RmtInf", new XElement(ns + "Ustrd", tx.RemittanceInfo)) // Information de facturation (libellé visible)
                )
            );
        }

        return pmtInf;
    }

    private static XElement BuildVirementPaymentInfo(VirementPaymentInfo pi, XNamespace ns)
    {
        XElement pmtInf = new XElement(ns + "PmtInf",
            new XElement(ns + "PmtInfId", pi.PaymentInfoId),
            new XElement(ns + "PmtMtd", "TRF"),
            new XElement(ns + "BtchBookg", true),
            new XElement(ns + "NbOfTxs", pi.Transactions.Count),
            new XElement(ns + "CtrlSum", pi.Transactions.Sum(t => t.Amount).ToString("F2", CultureInfo.InvariantCulture)),
            new XElement(ns + "PmtTpInf",
                new XElement(ns + "SvcLvl", new XElement(ns + "Cd", "SEPA"))
            ),
            new XElement(ns + "ReqdExctnDt", pi.RequestedExecutionDate.ToString("yyyy-MM-dd")),
            new XElement(ns + "Dbtr",
                new XElement(ns + "Nm", pi.DebtorName),
                new XElement(ns + "PstlAdr",
                    new XElement(ns + "Ctry", "FR"),
                    new XElement(ns + "AdrLine", pi.DebtorName),
                    new XElement(ns + "AdrLine", pi.DebtorAdress)
                )
            ),
            new XElement(ns + "DbtrAcct",
                new XElement(ns + "Id", new XElement(ns + "IBAN", pi.DebtorIBAN))
            ),
            new XElement(ns + "DbtrAgt",
                new XElement(ns + "FinInstnId", new XElement(ns + "BIC", pi.DebtorBIC))
            ),
            new XElement(ns + "ChrgBr", "SLEV")
        );

        foreach (CreditTransferTransaction tx in pi.Transactions)
        {
            pmtInf.Add(
                new XElement(ns + "CdtTrfTxInf",
                    new XElement(ns + "PmtId",
                        new XElement(ns + "InstrId", tx.EndToEndId),
                        new XElement(ns + "EndToEndId", tx.EndToEndId)
                    ),
                    new XElement(ns + "Amt",
                        new XElement(ns + "InstdAmt",
                            tx.Amount.ToString("F2", CultureInfo.InvariantCulture),
                            new XAttribute("Ccy", tx.Currency)
                        )
                    ),
                    new XElement(ns + "CdtrAgt",
                        new XElement(ns + "FinInstnId", new XElement(ns + "BIC", tx.CreditorBic))
                    ),
                    new XElement(ns + "Cdtr",
                        new XElement(ns + "Nm", tx.CreditorName),
                        new XElement(ns + "PstlAdr",
                            new XElement(ns + "Ctry", tx.CreditorCountry),
                            new XElement(ns + "AdrLine", tx.CreditorName),
                            new XElement(ns + "AdrLine", tx.CreditorAdress)
                        )
                    ),
                    new XElement(ns + "CdtrAcct",
                        new XElement(ns + "Id", new XElement(ns + "IBAN", tx.CreditorIban))
                    ),
                    new XElement(ns + "RmtInf", new XElement(ns + "Ustrd", tx.RemittanceInfo))
                )
            );
        }

        return pmtInf;
    }
}
