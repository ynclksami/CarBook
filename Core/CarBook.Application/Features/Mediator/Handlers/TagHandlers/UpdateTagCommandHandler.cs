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
    public class UpdateTagCommandHandler : IRequestHandler<UpdateTagCommand>
    {
        private readonly IRepository<Tag> _repository;
        public UpdateTagCommandHandler(IRepository<Tag> repository)
        {
            _repository = repository;
        }
        public async Task Handle(UpdateTagCommand request, CancellationToken cancellationToken)
        {
            var value = await _repository.GetByIdAsync(request.TagId);
            value.TagName = request.TagName;
            await _repository.UpdateAsync(value);
        }
    }
}
