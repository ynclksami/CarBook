using CarBook.Application.Features.Mediator.Queries.AuthorQueries;
using CarBook.Application.Features.Mediator.Results.AuthorResults;
using CarBook.Application.Interfaces.CategoryInterfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.AuthorHandlers
{
    public class GetBlogListByCategoryIdQueryHandler : IRequestHandler<GetBlogListByCategoryIdQuery, List<GetBlogListByCategoryIdQueryResult>>
    {
        private readonly ICategoryRepository _repository;
        public GetBlogListByCategoryIdQueryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<GetBlogListByCategoryIdQueryResult>> Handle(GetBlogListByCategoryIdQuery request, CancellationToken cancellationToken)
        {
            var value = _repository.GetBlogListByCategoryId(request.Id);
            return value.Select(x => new GetBlogListByCategoryIdQueryResult
            {
                AuthorId = x.AuthorId,
                AuthorName = x.Author.Name + " " + x.Author.Surname,
                BlogId = x.BlogId,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.Name,
                CoverImageUrl = x.CoverImageUrl,
                CreatedDate = x.CreatedDate,
                Text = x.Text,
                Title = x.Title,
                CommentCount = x.Comments.Count,
            }).ToList();
        }
    }
}
