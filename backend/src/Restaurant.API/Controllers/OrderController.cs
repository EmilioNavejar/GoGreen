using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Restaurant.API.Hubs;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;

namespace Restaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IHubContext<OrderHub> _hubContext;

        public OrderController(IOrderRepository orderRepository, IMapper mapper, IHubContext<OrderHub> hubContext)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _hubContext = hubContext;
        }


        [HttpPost]
        public async Task<ActionResult<OrderDTO>> Post([FromBody] CreateOrderDTO createOrderDTO)
        {
            try
            {
                var order = _mapper.Map<Order>(createOrderDTO);
                var newOrder = await _orderRepository.CreateAsync(order);
                var orderDTO = _mapper.Map<OrderDTO>(newOrder);

                await _hubContext.Clients.All.SendAsync("ReceiveNewOrder", orderDTO);

                return CreatedAtAction(nameof(GetPending), new { id = orderDTO.Id }, orderDTO);

            }
            catch (Exception ex)
            {

                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("pending")]
        public async Task<ActionResult<List<OrderDTO>>> GetPending()
        {
            var orders = await _orderRepository.GetAllPendingAsync();
            return Ok(_mapper.Map<List<OrderDTO>>(orders));
        }

        [HttpPut("{id:int}/status")]
        public async Task<ActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDTO updateStatusDTO)
        {
            try
            {
                await _orderRepository.UpdateOrderAsync(id, updateStatusDTO.status);

                await _hubContext.Clients.All.SendAsync("ReceiveOrderStatusUpdated", id, updateStatusDTO.status);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("history")]
        public async Task<ActionResult<List<OrderDTO>>> GetHistory()
        {
            var orders = await _orderRepository.GetHistoryAsync();
            return Ok(_mapper.Map<List<OrderDTO>>(orders));
        }

        [HttpGet("dining-room")]
        public async Task<ActionResult<List<OrderDTO>>> GetDiningRoom()
        {
            var orders = await _orderRepository.GetDiningRoomOrdersAsync();
            return Ok(_mapper.Map<List<OrderDTO>>(orders));
        }

        [HttpPut("table/{tableId}/request-check")]
        public async Task<ActionResult> RequestCheck(int tableId)
        {
            var orders = await _orderRepository.RequestCheck(tableId);
            if (orders == null)
            {
                return BadRequest("La mesa no tiene ordenes activa");
            }

            return Ok();
        }




        [HttpPost("table/{tableId}/checkout")]
        public async Task<ActionResult> CheckoutTable(int tableId, [FromBody] CheckoutRequest request)
        {
            try
            {
                var result = await _orderRepository.ActiveOrderInTable(tableId, request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("table/{tableId:int}/checkout/guest/{guestNumber:int}")]
        public async Task<ActionResult> CheckoutGuest(int tableId, int guestNumber, [FromBody] CheckoutRequest request)
        {
            try
            {
                var success = await _orderRepository.CheckoutGuestAsync(tableId, guestNumber, request);
                return Ok(new { success });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("waiters-report")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<ActionResult<List<WaiterReportDTO>>> GetWaitersReport()
        {
            try
            {
                var report = await _orderRepository.GetWaitersReportAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("item/{itemId:int}/status")]
        public async Task<ActionResult> UpdateItemStatus(int itemId, [FromBody] UpdateStatusDTO updateStatusDTO)
        {
            try
            {
                await _orderRepository.UpdateOrderItemStatusAsync(itemId, updateStatusDTO.status);

                await _hubContext.Clients.All.SendAsync("ReceiveOrderItemStatusUpdated", itemId, updateStatusDTO.status);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        

    }
}