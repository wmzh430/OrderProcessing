using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderProcessingService.Application.Commands;
using OrderProcessingService.Application.Queries;
using System;
using System.Threading.Tasks;

namespace OrderProcessingService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // POST /orders: Creates a new order
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
        {
            try
            {
                var orderNumber = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetOrder), new { orderNumber }, new { OrderNumber = orderNumber });
            }
            catch (ApplicationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET /orders/{orderNumber}: Retrieves an order by order number
        [HttpGet("{orderNumber}")]
        public async Task<IActionResult> GetOrder(Guid orderNumber)
        {
            var order = await _mediator.Send(new GetOrderQuery { OrderNumber = orderNumber });
            if (order == null)
                return NotFound();
            return Ok(order);
        }
    }
} 