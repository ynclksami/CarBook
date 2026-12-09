using CarBook.Application.Features.Mediator.Results.TagBlogResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Queries.TagBlogQueries
{
    public class GetTagBlogQuery : IRequest<List<GetTagBlogQueryResult>>
    {
    }
}
