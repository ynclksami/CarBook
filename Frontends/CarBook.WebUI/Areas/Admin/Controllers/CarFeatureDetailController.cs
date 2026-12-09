using CarBookProject.Dto.CarFeatureDtos;
using CarBookProject.Dto.FeatureDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace CarBook.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]")]
    public class CarFeatureDetailController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public CarFeatureDetailController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        [Route("Index/{id:int}")]
        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"https://localhost:7105/api/CarFeatures/GetCarFeatureListByCarId/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<CarFeatureListByCarIdDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [Route("Index/{id:int}")]
        [HttpPost]
        public async Task<IActionResult> Index(List<CarFeatureListByCarIdDto> dto)
        {
            var x = dto.Select(x => x.carId).FirstOrDefault();
            foreach (var item in dto)
            {
                if (item.available)
                {
                    CarFeatureListByCarIdDto model = new CarFeatureListByCarIdDto();
                    var client = _httpClientFactory.CreateClient();
                    await client.GetAsync($"https://localhost:7105/api/CarFeatures/CarFeatureChangeAvailableToTrue/{item.carFeatureId}");

                }
                else
                {
                    CarFeatureListByCarIdDto model = new CarFeatureListByCarIdDto();
                    var client = _httpClientFactory.CreateClient();
                    await client.GetAsync($"https://localhost:7105/api/CarFeatures/CarFeatureChangeAvailableToFalse/{item.carFeatureId}");

                }
            }
            return RedirectToAction("Index", "Car", new { area = "Admin" });
        }
        [Route("CreateFeatureByCarId/{id:int}")]
        [HttpGet]
        public async Task<IActionResult> CreateFeatureByCarId(int id)
        {
            ViewBag.CarId = id;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7105/api/Features");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<FeatureListDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        [Route("CreateFeatureByCarId/{id:int}")]
        public async Task<IActionResult> CreateFeatureByCarId(int id, List<FeatureListDto> model)
        {
            var client = _httpClientFactory.CreateClient();

            // 1. Araca ait mevcut carFeature kayıtlarını getir
            var response = await client.GetAsync($"https://localhost:7105/api/CarFeatures/GetCarFeatureListByCarId/{id}");
            var existingCarFeatures = new List<CarFeatureListByCarIdDto>();

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                existingCarFeatures = JsonConvert.DeserializeObject<List<CarFeatureListByCarIdDto>>(jsonData);
            }

            foreach (var featureDto in model)
            {
                var existing = existingCarFeatures.FirstOrDefault(x => x.featureId == featureDto.FeatureId);

                if (featureDto.IsSelected)
                {
                    if (existing == null)
                    {
                        // Özellik yok → yeni kayıt oluştur
                        var newCarFeature = new
                        {
                            CarId = id,
                            FeatureId = featureDto.FeatureId,
                            Available = true
                        };

                        var content = new StringContent(JsonConvert.SerializeObject(newCarFeature), Encoding.UTF8, "application/json");
                        await client.PostAsync("https://localhost:7105/api/CarFeatures", content);
                    }
                    else if (!existing.available)
                    {
                        // Vardı ama pasifti → aktif yap
                        await client.GetAsync($"https://localhost:7105/api/CarFeatures/CarFeatureChangeAvailableToTrue/{existing.carFeatureId}");
                    }
                }
                else
                {
                    if (existing != null && existing.available)
                    {
                        // Vardı ve aktifti → pasif yap
                        await client.GetAsync($"https://localhost:7105/api/CarFeatures/CarFeatureChangeAvailableToFalse/{existing.carFeatureId}");
                    }
                }
            }

            TempData["Message"] = "Özellikler başarıyla güncellendi.";
            return RedirectToAction("Index", "Car", new { area = "Admin" });
        }

    }
}
