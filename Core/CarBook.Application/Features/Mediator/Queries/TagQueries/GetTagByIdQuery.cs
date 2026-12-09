using CarBook.Application.Features.Mediator.Results.TagResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Queries.TagQueries
{
    public class GetTagByIdQuery : IRequest<GetTagByIdQueryResult>
    {
        public GetTagByIdQuery(int id)
        {
            Id = id;
        }
        public int Id { get; set; }
    }
}
