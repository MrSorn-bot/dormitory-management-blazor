using Microsoft.AspNetCore.Components;
using Stripe.Checkout;
using ProjectBlazor.Repository;
using ProjectBlazor.Data;

namespace ProjectBlazor.Services
{
    public class PaymentService
    {
        private readonly NavigationManager _navigationManager;
        private readonly MonthlyBillRepository _billRepository;

        public PaymentService(NavigationManager navigationManager, MonthlyBillRepository billRepository)
        {
            _navigationManager = navigationManager;
            _billRepository = billRepository;
        }

        public async Task<Session> CreateStripeCheckoutSession(MonthlyBill bill)
        {
            var lineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        UnitAmountDecimal = (decimal?)bill.Amount * 100,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = $"Room Bill for {bill.BillDate:MMMM yyyy}"
                        }
                    },
                    Quantity = 1
                }
            };

            var options = new SessionCreateOptions
            {
                SuccessUrl = $"{_navigationManager.BaseUri}Billing/PaySuccess/{{CHECKOUT_SESSION_ID}}",
                CancelUrl = $"{_navigationManager.BaseUri}Billing/PayCancel",
                LineItems = lineItems,
                Mode = "payment",
            };

            var service = new SessionService();
            var session = service.Create(options);

            bill.StripeSessionId = session.Id;
            await _billRepository.Update(bill); // Save session ID to DB

            return session;
        }

        public async Task<MonthlyBill?> CheckPaymentStatusAndUpdateAsync(string sessionId)
        {
            var bill = await _billRepository.GetByStripeSessionIdAsync(sessionId);
            if (bill == null) return null;

            var service = new SessionService();
            var session = service.Get(sessionId);

            if (session.PaymentStatus.ToLower() == "paid")
            {
                await _billRepository.UpdatePaymentStatusAsync(bill.Id, session.PaymentIntentId);
            }

            return bill;
        }
    }
}
