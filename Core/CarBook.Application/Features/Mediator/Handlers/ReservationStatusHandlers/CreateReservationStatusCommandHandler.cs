using CarBook.Application.Features.Mediator.Commands.ReservationStatusCommands;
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
    public class CreateReservationStatusCommandHandler : IRequestHandler<CreateReservationStatusCommand>
    {
        private readonly IRepository<ReservationStatus> _repository;
        public CreateReservationStatusCommandHandler(IRepository<ReservationStatus> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateReservationStatusCommand request, CancellationToken cancellationToken)
        {
            await _repository.CreateAsync(new ReservationStatus
            {
                Name = request.Name,
                Icon = request.Icon,

            });
        }
    }
}
