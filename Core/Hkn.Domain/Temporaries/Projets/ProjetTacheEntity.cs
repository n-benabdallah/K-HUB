using Hkn.Domain.Abstractions;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Taches.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Domain.Temporaries.Projets
{
    public class ProjetTacheEntity : RelationEntity<ProjetEntity, TacheEntity> { }
}
