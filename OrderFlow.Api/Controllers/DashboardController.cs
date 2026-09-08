using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.Features.Dashboard.GetOrdersDashboard;

namespace OrderFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : AppControllerBase
    {
        private readonly ISender _sender;

        public DashboardController(ISender sender)
        {
            _sender = sender;
        }
        [HttpGet("orders")]
        public async Task<IActionResult> GetDashboardOrders()
        {
            var query = new GetOrdersDashboardQuery();
            var result = await _sender.Send(query);
            return HandleResult(result);
        }
    }
}
