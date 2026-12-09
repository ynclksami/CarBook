using CarBook.Application.Features.Mediator.Queries.AuthorQueries;
using CarBook.Application.Features.Mediator.Results.AuthorResults;
using CarBook.Application.Interfaces.AuthorInterfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.AuthorHandlers
{
    public class GetBlogListByAuthorIdQueryHandler : IRequestHandler<GetBlogListByAuthorIdQuery, List<GetBlogListByAuthorIdQueryResult>>
    {
        private readonly IAuthorRepository _repository;
        public GetBlogListByAuthorIdQueryHandler(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetBlogListByAuthorIdQueryResult>> Handle(GetBlogListByAuthorIdQuery request, CancellationToken cancellationToken)
        {
            var value = _repository.GetBlogListByAuthorId(request.Id);
            return value.Select(x => new GetBlogListByAuthorIdQueryResult
            {
                AuthorId = x.AuthorId,
                AuthorName = x.Author.Name+" "+ x.Author.Surname,
                BlogId = x.BlogId,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.Name,
                CoverImageUrl = x.CoverImageUrl,
                CreatedDate = x.CreatedDate,
                Text = x.Text,
                Title = x.Title,
            }).ToList();
        }
    }
}
