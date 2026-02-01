using Microsoft.AspNetCore.Mvc;
using WebAppPractiece.Services;

namespace WebAppPractiece.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly LayoutService _layoutService;
        public HeaderViewComponent(LayoutService layoutService)
        {
            _layoutService = layoutService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            Dictionary<string, string> settings = await _layoutService.GetAllSettings();
            return await Task.FromResult(View(settings));
        }
    }
}
