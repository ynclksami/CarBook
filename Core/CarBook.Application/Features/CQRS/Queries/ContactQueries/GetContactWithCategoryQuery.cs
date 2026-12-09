using CarBook.Application.Features.CQRS.Result.ContactResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.CQRS.Queries.ContactQueries
{
    public class GetContactWithCategoryQuery : IRequest<List<GetContactWithCategoryQueryResult>>
    {
    }
}
