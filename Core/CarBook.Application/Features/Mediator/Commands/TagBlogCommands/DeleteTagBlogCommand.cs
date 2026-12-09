using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Commands.TagBlogCommands
{
    public class DeleteTagBlogCommand : IRequest
    {
        public DeleteTagBlogCommand(int id)
        {
            Id = id;
        }
        public int Id { get; set; }
    }
}
