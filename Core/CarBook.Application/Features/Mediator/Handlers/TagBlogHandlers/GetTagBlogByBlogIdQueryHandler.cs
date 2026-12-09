using CarBook.Application.Features.Mediator.Queries.TagBlogQueries;
using CarBook.Application.Features.Mediator.Results.TagBlogResults;
using CarBook.Application.Interfaces.TagBlogInterfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.TagBlogHandlers
{
    public class GetTagBlogByBlogIdQueryHandler : IRequestHandler<GetTagBlogByBlogIdQuery, List<GetTagBlogByBlogIdQueryResult>>
    {
        private readonly ITagBlogRepository _repository;
        public GetTagBlogByBlogIdQueryHandler(ITagBlogRepository repository)
        {
            _repository = repository;
        }
        public Task<List<GetTagBlogByBlogIdQueryResult>> Handle(GetTagBlogByBlogIdQuery request, CancellationToken cancellationToken)
        {
            var values = _repository.GetTagBlogByBlogId(request.Id);
            var task = values.Select(x => new GetTagBlogByBlogIdQueryResult
            {
                BlogId = x.BlogId,
                TagId = x.TagId,
                TagName = x.Tag.TagName,
                TagBlogId = x.TagBlogId,
            }).ToList();
            return Task.FromResult(task);
        }
    }
}
