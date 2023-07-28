using AutoMapper;
using Hkn.Application.Mediators.Users;
using Hkn.Module.Notes.Models;
using Hkn.Presentation.DTOs;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Security.Claims;

namespace Hkn.Presentation.WebApi.Hubs
{
    public class ProjetHub : Hub
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator; 
        private readonly IMemoryCache _cache;

        public ProjetHub(
            IMapper mapper,
            IMediator mediator,
            IMemoryCache cache)
        {
            _mapper = mapper;
            _mediator = mediator;
            _cache = cache;
        }

        public override Task OnConnectedAsync()
        {
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            return base.OnDisconnectedAsync(exception);
        }

        [Authorize(ProjetEndpointPolicies.Get)]
        public async Task OpeningProjet(Guid projetId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, projetId.ToString());
            Claim? claim = Context.User!.FindFirst(ClaimTypes.NameIdentifier);
            var user = await _mediator.Send(new ObtenirUtilisateurQuery
            {
                Principal = Context.User,
            });

            var users = GetUserOnProject(projetId);
            users.Add(user, false);
            _cache.Set(projetId, users);

            await Clients.GroupExcept(projetId.ToString(), new string[] { Context.ConnectionId })
                .SendAsync("OpenedProjet", _mapper.Map<UserDTO>(user));
            await Clients.Client(Context.ConnectionId).SendAsync("UsersOnProjet", _mapper.Map<List<UserDTO>>(users.Keys));

            if(users.Where(x => x.Value).Any())
            {
                var lockUser = users.Where(x => x.Value).Single();
                await Clients.Group(projetId.ToString()).SendAsync("UserLockedProjet", _mapper.Map<UserDTO>(lockUser.Key));
            }
        }

        [Authorize(ProjetEndpointPolicies.Get)]
        public async Task LeavingProjet(Guid projetId)
        {
            Claim? claimId = Context.User!.FindFirst(ClaimTypes.NameIdentifier);
            Claim? claimEmail = Context.User!.FindFirst(ClaimTypes.Email);
            var users = GetUserOnProject(projetId);
            users = users.Where(x => x.Key.Email != claimEmail!.Value)
                .ToDictionary(x => x.Key, y => y.Value);
            _cache.Set(projetId, users);

            await Clients.GroupExcept(projetId.ToString(), new string[] { Context.ConnectionId })
                .SendAsync("ClosedProjet", claimId!.Value);
        }

        [Authorize(ProjetEndpointPolicies.Get)]
        public async Task AskToLockProjet(Guid projetId)
        {
            Claim? claimId = Context.User!.FindFirst(ClaimTypes.NameIdentifier);
            if (!GetUserOnProject(projetId).Any(x => x.Value == true))
            {
                var users = GetUserOnProject(projetId);
                var pair = users.Where(x => x.Key.Id == Guid.Parse(claimId!.Value)).Single();
                users.Remove(pair.Key);
                users.Add(pair.Key, true);

                await Clients.Group(projetId.ToString()).SendAsync("UserLockedProjet", _mapper.Map<UserDTO>(pair.Key));
            }
        }

        public async Task UnlockProjet(Guid projetId)
        {
            Claim? claimId = Context.User!.FindFirst(ClaimTypes.NameIdentifier);
            if (GetUserOnProject(projetId).Any(x => x.Key.Id == Guid.Parse(claimId!.Value) && x.Value == true))
            {
                var users = GetUserOnProject(projetId);
                var pair = users.Where(x => x.Key.Id == Guid.Parse(claimId!.Value)).Single();
                users.Remove(pair.Key);
                users.Add(pair.Key, false);

                await Clients.Group(projetId.ToString()).SendAsync("UserUnlockedProjet", _mapper.Map<UserDTO>(pair.Key));
            }
        }

        private Dictionary<User, bool> GetUserOnProject(Guid projetId)
        {
            var users = _cache.Get<Dictionary<User, bool>>(projetId);
            if (users is null) users = new Dictionary<User, bool>();

            return users;
        }
    }
}
