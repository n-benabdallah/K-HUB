using System.Linq;
using AutoMapper;
using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Application.LiaisonsNotes.Entities;
using Hkn.Domain.Application.LiaisonsNotes.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Application.LiaisonsNotes.Services;
public class LiaisonNoteService : ILiaisonNoteService
{
    private readonly ILogger<LiaisonNoteService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public LiaisonNoteService(
        ILogger<LiaisonNoteService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<LiaisonNote> CreateLinkAsync(LiaisonNote liaison, CancellationToken cancellationToken = default)
    {
        LiaisonNoteEntity entity = _mapper.Map<LiaisonNoteEntity>(liaison);
        _ = await _context.LiaisonsNotes.AddAsync(entity, cancellationToken);

        //_ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<LiaisonNote>(entity);
    }

    public async Task<LiaisonNote> UpdateLinkAsync(LiaisonNote liaison, CancellationToken cancellationToken = default)
    {
        LiaisonNoteEntity? entity = await _context.LiaisonsNotes.FindAsync([liaison.Id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette note n'existe pas.");
        }

        _ = _mapper.Map(liaison, entity);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<LiaisonNote>(entity);
    }

    public async Task<LiaisonNote> GetLiaisonNotesIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LiaisonNoteEntity? entity = await _context.LiaisonsNotes.FindAsync([id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette note n'existe pas.");
        }

        return _mapper.Map<LiaisonNote>(entity);
    }

    public async Task<List<LiaisonNote>> FiltrerLiaisonsNotesAsync(LiaisonNoteFiltre filtre, CancellationToken cancellationToken = default)
    {
        List<LiaisonNoteEntity> liste = await _context.LiaisonsNotes
            //.Where(x => filtre.Id != null ? x.Id == filtre.Id : true)
            //.Where(x => filtre.ExterneId != null ? x.ExterneSystemeId == filtre.ExterneId : true)
            .Where(x => filtre.UtilisateurId != null ? x.UtilisateurId == filtre.UtilisateurId : true)
            .Where(x => filtre.CoucheMetierId != null ? x.CoucheMetierId == filtre.CoucheMetierId : true)
            .Where(x => filtre.CoucheMetier != null ? x.CoucheMetier == _mapper.Map<LiaisonNoteCoucheMetierEnum>(filtre.CoucheMetier) : true)            
            .ToListAsync();

        return _mapper.Map<List<LiaisonNote>>(liste);
    }
}

