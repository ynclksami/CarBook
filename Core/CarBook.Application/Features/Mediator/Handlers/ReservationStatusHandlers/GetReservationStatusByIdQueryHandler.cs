using CarBook.Application.Features.Mediator.Queries.ReservationStatusQueries;
using CarBook.Application.Features.Mediator.Results.ReservationStatusResults;
using CarBook.Application.Interfaces.Repositories;
using CarBook.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.ReservationStatusHandlers
{
    public class GetReservationStatusByIdQueryHandler : IRequestHandler<GetReservationStatusByIdQuery, GetReservationStatusByIdQueryResult>
    {
        private readonly IRepository<ReservationStatus> _repository;
        public GetReservationStatusByIdQueryHandler(IRepository<ReservationStatus> repository)
        {
            _repository = repository;
        }
        public async Task<GetReservationStatusByIdQueryResult> Handle(GetReservationStatusByIdQuery request, CancellationToken cancellationToken)
        {
            var value = await _repository.GetByIdAsync(request.Id);
            return new GetReservationStatusByIdQueryResult
            {
                ReservationStatusId = value.ReservationStatusId,
                Name = value.Name,
                Icon = value.Icon,
            };
        }
    }
}
