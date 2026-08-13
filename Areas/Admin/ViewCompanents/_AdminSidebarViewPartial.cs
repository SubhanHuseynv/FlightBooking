using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Areas.Admin.ViewCompanents
{
    public class _AdminSidebarViewPartial : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    } 
}
