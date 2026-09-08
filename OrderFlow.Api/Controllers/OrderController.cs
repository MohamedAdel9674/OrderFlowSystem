using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.Features.Orders.CreateOrder;
using OrderFlow.Application.Features.Orders.GetOrderById;
using OrderFlow.Application.Features.Orders.GetOrders;

namespace OrderFlow.Api.Controllers;
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : AppControllerBase
    {
        private readonly ISender _sender;

        public OrderController(ISender sender)
        {
            _sender = sender;
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
        {
            var result = await _sender.Send(command);
            return HandleResult(result);
        }
        [HttpGet("{OrderId}")]
        public async Task<IActionResult> GetOrderById([FromRoute] Guid OrderId)
        {
            var query = new GetOrderByIdQuery(OrderId);
            var result = await _sender.Send(query);
            return HandleResult(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] Guid? customerId)
        {
            var query = new GetOrdersQuery(customerId);
            var result = await _sender.Send(query);
            return HandleResult(result);
        }
    }
