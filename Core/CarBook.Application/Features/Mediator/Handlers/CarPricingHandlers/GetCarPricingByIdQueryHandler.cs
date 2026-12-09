using CarBook.Application.Features.Mediator.Queries.CarPricingQueries;
using CarBook.Application.Features.Mediator.Results.CarPricingResults;
using CarBook.Application.Interfaces.CarPricingInterfaces;
using MediatR;

namespace CarBook.Application.Features.Mediator.Handlers.CarPricingHandlers
{
    public class GetCarPricingByIdQueryHandler : IRequestHandler<GetCarPricingByIdQuery, List<GetCarPricingByIdQueryResult>>
    {
        private readonly ICarPricingRepository _repository;

        public GetCarPricingByIdQueryHandler(ICarPricingRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetCarPricingByIdQueryResult>> Handle(GetCarPricingByIdQuery request, CancellationToken cancellationToken)
        {
            // Belirli araba ID'sine ait tüm fiyatlandırmalar (günlük, haftalık, aylık vs.)
            var pricings = _repository.GetCarPricingsByCarId(request.Id); // yeni bir metot

            var result = pricings.Select(x => new GetCarPricingByIdQueryResult
            {
                CarId = x.Car.CarId,
                BrandId = x.Car.Brand.BrandId,
                BrandName = x.Car.Brand.Name,
                Model = x.Car.Model,
                CoverImageUrl = x.Car.CoverImageUrl,
                Km = x.Car.Km,
                Transmission = x.Car.Transmission,
                Seat = x.Car.Seat,
                Luggage = x.Car.Luggage,
                Fuel = x.Car.Fuel,
                BigImageUrl = x.Car.BigImageUrl,
                PricingName = x.Pricing.Name, // Günlük / Haftalık / Aylık
                PricingAmount = x.Price,
                Description = x.Car.Description,
            }).ToList();

            return result;
        }
    }

}
