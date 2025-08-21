using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionPrelevementSepaCommand : IRequest<TransactionPrelevementSepa>
{
    public required TransactionStatut Statut { get; set; }
    public required TransactionType Type { get; set; }
    public required float Montant { get; set; }
    public required TransactionDevise Devise { get; set; } = TransactionDevise.Euro;
    public string Libelle { get; set; }
    public Guid HokenRibId { get; set; }
    public DateTimeOffset? TransactionDate { get; set; }
    public Guid MandatId { get; set; }
    public DateTimeOffset? TransfertDate { get; set; }
    public DateTimeOffset? PrelevementDate { get; set; }
    //public Guid? LotId { get; set; }
    public Guid DossierId { get; set; }

    private class Handler : IRequestHandler<CreerTransactionPrelevementSepaCommand, TransactionPrelevementSepa>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context, IMapper mapper)
        {
            _transactionsServices = transactionsService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<TransactionPrelevementSepa> Handle(CreerTransactionPrelevementSepaCommand request, CancellationToken cancellationToken)
        {
            try
            {
                TransactionPrelevementSepa dtoTransactionPrelevementSepa = _mapper.Map<TransactionPrelevementSepa>(request);

                dtoTransactionPrelevementSepa.Id = Guid.NewGuid(); // MOCK  à changer quand il y aura LienTransaction
                dtoTransactionPrelevementSepa.Mode = TransactionMode.Prelevement;

                TransactionPrelevementSepa transactionPrelevementSepa = await _transactionsServices
                    .CreateTransactionPrelevementSepaAsync(
                        dtoTransactionPrelevementSepa,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return transactionPrelevementSepa;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

/*
{
  "statut": "Attente",
  "type": "Credit",
  "mode": "Prelevement",
  "montant": 650,
  "devise": "Euro",
  "libelle": "PREL 3",
  "hokenRibId": "0D535E19-DB9C-4AC6-7AD1-08DD948D3FF4",
  "mandatId": "698A0ED6-657A-4C8B-CB24-08DD9490A61C",
  "prelevementDate": "2025-05-30T09:37:33.565Z"
}
*/