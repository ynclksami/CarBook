using CarBook.Application.Features.CQRS.Commands.CarCommands;
using CarBook.Application.Features.CQRS.Handlers.CarHandlers;
using CarBook.Application.Features.CQRS.Queries.CarQueries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarBook.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        private readonly GetCarByIdQueryHandler _getCarByIdQueryHandler;
        private readonly CreateCarCommandHandler _createCarCommandHandler;
        private readonly UpdateCarCommandHandler _updateCarCommandHandler;
        private readonly DeleteCarCommandHandler _deleteCarCommandHandler;
        private readonly GetCarQueryHandler _getCarQueryHandler;
        private readonly GetCarWithBrandQueryHandler _getCarWithBrandQueryHandler;
        private readonly GetCarLast5WithBrandQueryHandler _getCarLast5WithBrandQueryHandler;
        private readonly GetCarWithPricingQueryHandler _getCarWithPricingQueryHandler;

        public CarsController(GetCarByIdQueryHandler getCarByIdQueryHandler, CreateCarCommandHandler createCarCommandHandler, UpdateCarCommandHandler updateCarCommandHandler, DeleteCarCommandHandler deleteCarCommandHandler, GetCarQueryHandler getCarQueryHandler, GetCarWithBrandQueryHandler getCarWithBrandQueryHandler, GetCarLast5WithBrandQueryHandler getCarLast5WithBrandQueryHandler, GetCarWithPricingQueryHandler getCarWithPricingQueryHandler)
        {
            _getCarByIdQueryHandler = getCarByIdQueryHandler;
            _createCarCommandHandler = createCarCommandHandler;
            _updateCarCommandHandler = updateCarCommandHandler;
            _deleteCarCommandHandler = deleteCarCommandHandler;
            _getCarQueryHandler = getCarQueryHandler;
            _getCarWithBrandQueryHandler = getCarWithBrandQueryHandler;
            _getCarLast5WithBrandQueryHandler = getCarLast5WithBrandQueryHandler;
            _getCarWithPricingQueryHandler = getCarWithPricingQueryHandler;
        }
        [HttpGet]
        public async Task<IActionResult> ListCar()   //IRepository
        {
            var values = await _getCarQueryHandler.Handle();   
            return Ok(values);
        }
        [HttpGet("GetCarListWithPricing")]    //GetCarPricingWithAllInfo  ICarPricingRepository
        public IActionResult GetCarListWithPricing()
        {
            var values = _getCarWithPricingQueryHandler.Handle();
            return Ok(values);
        }
        [HttpGet("GetCarLast5")]             //GetCarLast5WithAllInfo    ICarPricingRepository
        public IActionResult GetCarLast5()
        {
            var values = _getCarLast5WithBrandQueryHandler.Handle();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCar(int id)   //GetCarById      ICarRepository
        {
            var value = await _getCarByIdQueryHandler.Handle(new GetCarByIdQuery(id));
            return Ok(value);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCar(CreateCarCommand command)  //IRepository
        {
            await _createCarCommandHandler.Handle(command);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateCar(UpdateCarCommand command)  //IRepository
        {
            await _updateCarCommandHandler.Handle(command);
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteCar(int id)              //IRepository
        {
            await _deleteCarCommandHandler.Handle(new DeleteCarCommand(id));
            return Ok();
        }
        [HttpGet("GetCarWithBrand")]
        public IActionResult GetCarWithBrand()      //GetCarListWithBrands      ICarRepository
        {
            var values = _getCarWithBrandQueryHandler.Handle();
            return Ok(values);
        }
    }
}
