using CarBook.Application.Features.Mediator.Commands.BlogCommands;
using CarBook.Application.Interfaces.Repositories;
using CarBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.BlogHandlers
{
    public class CreateBlogCommandHandler
    {
        private readonly IRepository<Blog> _repository;
        public CreateBlogCommandHandler(IRepository<Blog> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateBlogCommand request)
        {
            await _repository.CreateAsync(new Blog
            {
                AuthorId = request.AuthorId,
                Title = request.Title,
                Text = request.Text,
                CategoryId = request.CategoryId,
                CoverImageUrl = request.CoverImageUrl,
                CreatedDate = request.CreatedDate,
            });
        }
    }
}
