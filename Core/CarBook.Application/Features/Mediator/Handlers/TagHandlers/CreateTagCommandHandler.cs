using CarBook.Application.Features.Mediator.Commands.TagCommands;
using CarBook.Application.Interfaces.Repositories;
using CarBook.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.TagHandlers
{
    public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand>
    {
        private readonly IRepository<Tag> _repository;
        public CreateTagCommandHandler(IRepository<Tag> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateTagCommand request, CancellationToken cancellationToken)
        {
            await _repository.CreateAsync(new Tag
            {
                TagName = request.TagName,
            });
        }
    }
}
