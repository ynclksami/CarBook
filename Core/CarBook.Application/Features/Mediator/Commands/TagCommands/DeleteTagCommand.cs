using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Commands.TagCommands
{
    public class DeleteTagCommand : IRequest
    {
        public DeleteTagCommand(int id)
        {
            Id = id;
        }
        public int Id { get; set; }
    }
}
