using Hkn.Application.Modules.Documents.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Modules.Documents.Features;

public class CreerDocumentCommand : IRequest<Document>
{
    public required Stream Document { get; set; }

    public class Handler : IRequestHandler<CreerDocumentCommand, Document>
    {
        public async Task<Document> Handle(CreerDocumentCommand request, CancellationToken cancellationToken)
        {

        }
    }
}
