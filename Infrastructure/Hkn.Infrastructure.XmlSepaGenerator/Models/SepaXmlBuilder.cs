using System.Globalization;
using System.Xml.Linq;

namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class SepaXmlBuilder
{
    public static XDocument BuildSepaDocument(GroupHeader header, PaymentInfo paymentInfo)
    {
        XNamespace ns = "urn:iso:std:iso:20022:tech:xsd:pain.008.001.02";

        var doc = new XDocument(
            new XElement(ns + "Document",
                new XElement(ns + "CstmrDrctDbtInitn",
                    BuildGroupHeader(header, paymentInfo, ns),
                    BuildPaymentInfo(paymentInfo, ns)
                )
            )
        );

        return doc;
    }

    private static XElement BuildGroupHeader(GroupHeader header, PaymentInfo paymentInfo, XNamespace ns)
    {
        return new XElement(ns + "GrpHdr",
            new XElement(ns + "MsgId", header.MessageId),
            new XElement(ns + "CreDtTm", header.CreationDateTime.ToString("yyyy-MM-ddTHH:mm:ss")),
            new XElement(ns + "NbOfTxs", paymentInfo.Transactions.Count),
            new XElement(ns + "CtrlSum", paymentInfo.Transactions.Sum(t => t.Amount).ToString("F2", CultureInfo.InvariantCulture)),
            new XElement(ns + "InitgPty",
                new XElement(ns + "Nm", header.InitiatingPartyName)
            )
        );
    }

    private static XElement BuildPaymentInfo(PaymentInfo pi, XNamespace ns)
    {
        var pmtInf = new XElement(ns + "PmtInf",
            new XElement(ns + "PmtInfId", pi.PaymentInfoId),
            new XElement(ns + "PmtMtd", "DD"),
            new XElement(ns + "BtchBookg", true),
            new XElement(ns + "NbOfTxs", pi.Transactions.Count),
            new XElement(ns + "CtrlSum", pi.Transactions.Sum(t => t.Amount).ToString("F2", CultureInfo.InvariantCulture)),
            new XElement(ns + "PmtTpInf",
                new XElement(ns + "SvcLvl", new XElement(ns + "Cd", "SEPA")),
                new XElement(ns + "LclInstrm", new XElement(ns + "Cd", "CORE")),
                new XElement(ns + "SeqTp", pi.SequenceType)
            ),
            new XElement(ns + "ReqdColltnDt", pi.RequestedCollectionDate.ToString("yyyy-MM-dd")),
            new XElement(ns + "Cdtr", new XElement(ns + "Nm", pi.CreditorName)),
            new XElement(ns + "CdtrAcct",
                new XElement(ns + "Id", new XElement(ns + "IBAN", pi.CreditorIBAN))
            ),
            new XElement(ns + "CdtrSchmeId",
                new XElement(ns + "Id",
                    new XElement(ns + "PrvtId",
                        new XElement(ns + "Othr",
                            new XElement(ns + "Id", pi.CreditorIdentifier),
                            new XElement(ns + "SchmeNm", new XElement(ns + "Prtry", "SEPA"))
                        )
                    )
                )
            )
        );

        foreach (var tx in pi.Transactions)
        {
            pmtInf.Add(
                new XElement(ns + "DrctDbtTxInf",
                    new XElement(ns + "PmtId", new XElement(ns + "EndToEndId", tx.EndToEndId)),
                    new XElement(ns + "InstdAmt",
                        tx.Amount.ToString("F2", CultureInfo.InvariantCulture),
                        new XAttribute("Ccy", "EUR")
                    ),
                    new XElement(ns + "DrctDbtTx",
                        new XElement(ns + "MndtRltdInf",
                            new XElement(ns + "MndtId", tx.MandateId),
                            new XElement(ns + "DtOfSgntr", tx.MandateSignatureDate.ToString("yyyy-MM-dd"))
                        )
                    ),
                    new XElement(ns + "DbtrAgt",
                        new XElement(ns + "FinInstnId", new XElement(ns + "Othr", new XElement(ns + "Id", "NOTPROVIDED")))
                    ),
                    new XElement(ns + "Dbtr", new XElement(ns + "Nm", tx.DebtorName)),
                    new XElement(ns + "DbtrAcct",
                        new XElement(ns + "Id", new XElement(ns + "IBAN", tx.DebtorIban))
                    ),
                    new XElement(ns + "RmtInf", new XElement(ns + "Ustrd", tx.RemittanceInfo))
                )
            );
        }

        return pmtInf;
    }
}