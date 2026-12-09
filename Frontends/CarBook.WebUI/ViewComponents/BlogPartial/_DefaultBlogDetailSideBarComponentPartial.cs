using Microsoft.AspNetCore.Mvc;

namespace CarBook.WebUI.ViewComponents.BlogPartial
{
    public class _DefaultBlogDetailSideBarComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public _DefaultBlogDetailSideBarComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
