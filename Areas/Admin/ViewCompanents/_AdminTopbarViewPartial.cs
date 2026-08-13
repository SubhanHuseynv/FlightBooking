using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Areas.Admin.ViewCompanents
{
    public class _AdminTopbarViewPartial : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
