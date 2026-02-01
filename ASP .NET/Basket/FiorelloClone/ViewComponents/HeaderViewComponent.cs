using FiorelloClone.Services;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloClone.ViewComponents;

public class HeaderViewComponent:ViewComponent
{
    private readonly LayoutService _layoutService;
    public HeaderViewComponent(LayoutService layoutService)
    {
        _layoutService = layoutService;
    }
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var headerData = await _layoutService.GetAllSetting();
        return await Task.FromResult(View(headerData));
    }
}
