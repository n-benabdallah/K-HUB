using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerAbonnementPremierPaiementCommand : IRequest<TransactionPrelevementCB>
{
    // Abonnement
    public float MontantInitial { get; set; }
    public float MontantRecurrent { get; set; }
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset FinDate { get; set; }
    public AbonnementFrequence Frequence { get; set; }
    public int PrelevementJour { get; set; }

    // Transaction
    public required TransactionStatut Statut { get; set; }
    public required TransactionDevise Devise { get; set; } = TransactionDevise.Euro;
    public string Libelle { get; set; }
    public Guid HokenRibId { get; set; }
    public DateTimeOffset? TransactionDate { get; set; }
    public DateTimeOffset? PrelevementDate { get; set; }
    public required string ClientEmail { get; set; }

    private class Handler : IRequestHandler<CreerAbonnementPremierPaiementCommand, TransactionPrelevementCB>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public Handler(IHokenDbContext context, IMediator mediator, IMapper mapper)
        {
            _context = context;
            _mediator = mediator;
            _mapper = mapper;
        }

        public async Task<TransactionPrelevementCB> Handle(CreerAbonnementPremierPaiementCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                CreerAbonnementCommand abonnementCommand = _mapper.Map<CreerAbonnementCommand>(request);
                Abonnement abonnement = await _mediator.Send(abonnementCommand, cancellationToken);

                CreerTransactionPrelevementCBCommand transactionPrelevementCBCommand = _mapper.Map<CreerTransactionPrelevementCBCommand>(request);
                transactionPrelevementCBCommand.Montant = request.MontantInitial;
                transactionPrelevementCBCommand.AbonnementId = abonnement.Id;
                transactionPrelevementCBCommand.Mode = TransactionMode.PrelevementCB;
                transactionPrelevementCBCommand.Type = TransactionType.Credit;
                TransactionPrelevementCB transactionPrelevementCB = await _mediator.Send(transactionPrelevementCBCommand, cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return transactionPrelevementCB;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}

/*
{
  "montantInitial": 1000,
  "montantRecurrent": 800,
  "debutDate": "2025-06-04T15:47:01.525Z",
  "finDate": "2025-07-04T15:47:01.525Z",
  "frequence": "Mensuel",
  "prelevementJour": 4,
  "statut": "Attente",
  "devise": "Euro",
  "libelle": "lubulul",
  "hokenRibId": "0D535E19-DB9C-4AC6-7AD1-08DD948D3FF4",
  "transactionDate": "2025-07-04T15:47:01.525Z",
  "prelevementDate": "2025-07-04T15:47:01.525Z",
  "clientEmail": "client@email.fr"
}
*/