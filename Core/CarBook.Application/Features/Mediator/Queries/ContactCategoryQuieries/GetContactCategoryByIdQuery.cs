using CarBook.Application.Features.Mediator.Results.ContactCategoryResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Queries.ContactCategoryQuieries
{
    public class GetContactCategoryByIdQuery : IRequest<GetContactCategoryByIdQueryResult>
    {
        public GetContactCategoryByIdQuery(int id)
        {
            Id = id;
        }
        public int Id { get; set; }
    }
}
