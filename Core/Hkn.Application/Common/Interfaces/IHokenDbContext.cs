using Hkn.Domain.Application.CoucheCompta.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Application.LienTaches.Entities;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Hkn.Application.Common.Interfaces;
public interface IHokenDbContext
{
    #region Module.Notes
    DbSet<NoteEntity> Notes { get; }
    #endregion

    #region Module.Taches
    DbSet<TacheEntity> Taches { get; }
    #endregion

    #region Module.Relances
    DbSet<RelanceEntity> Relances { get; }
    #endregion

    #region Module.LiensNotes
    DbSet<LienNoteEntity> LiensNotes { get; }
    #endregion

    #region Module.LiensTaches
    DbSet<LienTacheEntity> LiensTaches { get; }
    #endregion

    #region Module.LiensRelances
    DbSet<LienRelanceEntity> LiensRelances { get; }
    #endregion

    #region Module.LiensHangfireRelances
    DbSet<LienHangfireRelanceEntity> LiensHangfireRelances { get; }
    #endregion

    #region Courtiers.Agences
    DbSet<AgenceEntity> Agences { get; }
    #endregion

    #region Courtiers.AgenceCompagnies
    DbSet<AgenceCompagnieEntity> AgenceCompagnies { get; }
    #endregion

    #region Courtiers.AgenceCoordonneesBancaires
    DbSet<AgenceCoordonneesBancairesEntity> AgenceCoordonneesBancaires { get; }
    #endregion

    #region Courtiers.AgenceMomentsCles
    DbSet<AgenceMomentCleEntity> AgenceMomentsCles { get; }
    #endregion

    #region Courtiers.AgenceCoordonneesPostales
    DbSet<AgenceCoordonneesPostalesEntity> AgenceCoordonneesPostales { get; }
    #endregion

    #region Courtiers.AgenceEmails 
    DbSet<AgenceEmailEntity> AgenceEmails { get; }
    #endregion

    #region Courtiers.AgenceTelephones 
    DbSet<AgenceTelephoneEntity> AgenceTelephones { get; }
    #endregion

    #region Courtiers.Interlocuteurs 
    DbSet<InterlocuteurEntity> Interlocuteurs { get; }
    #endregion

    #region Courtiers.InterlocuteurEmails
    DbSet<InterlocuteurEmailEntity> InterlocuteurEmails { get; }
    #endregion

    #region Courtiers.InterlocuteurTelephones 
    DbSet<InterlocuteurTelephoneEntity> InterlocuteurTelephones { get; }
    #endregion

    #region Courtiers.Groupements 
    DbSet<GroupementEntity> Groupements { get; }
    #endregion

    #region Courtiers.Groupements_Agences 
    DbSet<GroupementEntity_AgenceEntity> Groupements_Agences { get; }
    #endregion

    #region Module.Transactions
    DbSet<TransactionEntity> Transactions { get; }
    #endregion

    #region Module.TransactionsCB
    DbSet<TransactionCBEntity> TransactionsCB { get; }
    #endregion

    #region Module.LiensSystempayTransactionsCB
    DbSet<LienSystempayTransactionCBEntity> LiensSystempayTransactionsCB { get; }
    #endregion

    #region Module.LiensSystempayTransactionsPrelevementCB
    DbSet<LienSystempayTransactionPrelevementCBEntity> LiensSystempayTransactionsPrelevementCB { get; }
    #endregion

    #region Module.TransactionsVirement
    DbSet<TransactionVirementEntity> TransactionsVirement { get; }
    #endregion

    #region Module.TransactionsPrelevementCB
    DbSet<TransactionPrelevementCBEntity> TransactionsPrelevementCB { get; }
    #endregion

    #region Module.TransactionsPrelevementSepa
    DbSet<TransactionPrelevementSepaEntity> TransactionsPrelevementSepa { get; }
    #endregion

    #region Module.Mandats
    DbSet<MandatEntity> Mandats { get; }
    #endregion

    #region Module.LotsPrelevements
    DbSet<LotPrelevementsEntity> LotsPrelevements { get; }
    #endregion

    #region Module.TransactionsRib
    DbSet<TransactionRibEntity> TransactionsRib { get; }
    #endregion

    #region Module.LotsVirements
    DbSet<LotVirementsEntity> LotsVirements { get; }
    #endregion

    #region Module.CBInfos
    DbSet<CBInfosEntity> CBInfos { get; }
    #endregion

    #region Module.Abonnements
    DbSet<AbonnementEntity> Abonnements { get; }
    #endregion

    #region Module.LiensSystempayAbonnements
    DbSet<LienSystempayAbonnementEntity> LiensSystempayAbonnements { get; }
    #endregion

    #region Compta.Echeances
    DbSet<EcheanceEntity> Echeances { get; }
    #endregion

    #region Compta.Quittances
    DbSet<QuittanceEntity> Quittances { get; }
    #endregion

    #region Compta.QuittancesAssurance
    DbSet<QuittanceAssuranceEntity> QuittancesAssurance { get; }
    #endregion

    #region Compta.LiensQuittances_Transactions
    DbSet<LienQuittance_TransactionEntity> LiensQuittances_Transactions { get; }
    #endregion

    Task<int> SaveChangesAsync(CancellationToken ct = default);

    DatabaseFacade DatabaseFacade { get; }
}
