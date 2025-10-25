using System;
using System.IO;
using System.Threading.Tasks;
using GiftShopApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Stripe;


namespace GiftShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly string _webhookSecret;

        public PaymentsController(IOrderService orderService, IConfiguration config)
        {
            _orderService = orderService;
            _webhookSecret = config["Stripe:WebhookSecret"];
        }

        // Stripe webhook endpoint (public, bez [Authorize])
        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            try
            {
                var sigHeader = Request.Headers["Stripe-Signature"];
                var stripeEvent = EventUtility.ConstructEvent(json, sigHeader, _webhookSecret);

                if (stripeEvent.Type == "payment_intent.succeeded")
                {
                    var pi = stripeEvent.Data.Object as PaymentIntent;
                    await _orderService.HandlePaymentSucceededAsync(pi.Id);
                }
                else if (stripeEvent.Type == "payment_intent.payment_failed")
                {
                    var pi = stripeEvent.Data.Object as PaymentIntent;
                    await _orderService.HandlePaymentFailedAsync(pi.Id);
                }
                else if (stripeEvent.Type == "checkout.session.completed")
                {
                    var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
                    // Ako ikad pređeš na Checkout Session flow
                }



                return Ok();
            }
            catch (StripeException e)
            {
                return BadRequest(new { message = e.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
