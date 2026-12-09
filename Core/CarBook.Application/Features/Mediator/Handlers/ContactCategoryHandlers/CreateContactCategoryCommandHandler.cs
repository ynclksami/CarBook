using CarBook.Application.Features.Mediator.Commands.ContactCategoryCommands;
using CarBook.Application.Interfaces.Repositories;
using CarBook.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.ContactCategoryHandlers
{
    public class CreateContactCategoryCommandHandler : IRequestHandler<CreateContactCategoryCommand>
    {
        private readonly IRepository<ContactCategory> _repository;
        public CreateContactCategoryCommandHandler(IRepository<ContactCategory> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateContactCategoryCommand request, CancellationToken cancellationToken)
        {
            await _repository.CreateAsync(new ContactCategory
            {
                Name = request.Name,
            });
        }
    }
}
