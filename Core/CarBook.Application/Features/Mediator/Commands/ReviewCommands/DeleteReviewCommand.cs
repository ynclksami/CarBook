using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Commands.ReviewCommands
{
    public class DeleteReviewCommand : IRequest
    {
        public DeleteReviewCommand(int id)
        {
            Id = id;
        }
        public int Id { get; set; }
    }
}
