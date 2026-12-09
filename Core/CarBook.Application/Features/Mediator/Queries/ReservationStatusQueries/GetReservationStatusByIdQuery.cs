using CarBook.Application.Features.Mediator.Results.ReservationStatusResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Queries.ReservationStatusQueries
{
    public class GetReservationStatusByIdQuery : IRequest<GetReservationStatusByIdQueryResult>
    {
        public GetReservationStatusByIdQuery(int id)
        {
            Id = id;
        }
        public int Id { get; set; }
    }
}
