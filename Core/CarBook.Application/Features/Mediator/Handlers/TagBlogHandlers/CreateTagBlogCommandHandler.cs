using CarBook.Application.Features.Mediator.Commands.TagBlogCommands;
using CarBook.Application.Interfaces.Repositories;
using CarBook.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.TagBlogHandlers
{
    public class CreateTagBlogCommandHandler : IRequestHandler<CreateTagBlogCommand>
    {
        private readonly IRepository<TagBlog> _repository;
        public CreateTagBlogCommandHandler(IRepository<TagBlog> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateTagBlogCommand request, CancellationToken cancellationToken)
        {
            await _repository.CreateAsync(new TagBlog
            {
                BlogId = request.BlogId,
                TagId = request.TagId,
            });
        }
    }
}
