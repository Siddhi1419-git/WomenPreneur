using System;
using System.Threading.Tasks;

namespace WomenPreneur.Services
{
    public interface IEmailNotificationService
    {
        Task SendOrderNotificationAsync(string entrepreneurEmail, string orderNumber, string customerName, decimal totalAmount);
    }

    public class EmailNotificationService : IEmailNotificationService
    {
        public async Task SendOrderNotificationAsync(string entrepreneurEmail, string orderNumber, string customerName, decimal totalAmount)
        {
            // In a real application, this would send actual emails
            // For now, we'll just log to console for demonstration
            
            var emailContent = $@"
                ============================================
                NEW ORDER NOTIFICATION
                ============================================
                
                Dear Entrepreneur,
                
                You have received a new order!
                
                Order Details:
                - Order Number: {orderNumber}
                - Customer: {customerName}
                - Total Amount: ${totalAmount:F2}
                - Order Date: {DateTime.Now:MMM dd, yyyy 'at' h:mm tt}
                
                Please log in to your dashboard to view full order details and update the order status.
                
                Best regards,
                WomenPreneur Team
                ============================================
            ";

            Console.WriteLine($"EMAIL NOTIFICATION SENT TO: {entrepreneurEmail}");
            Console.WriteLine(emailContent);
            
            // Simulate email sending delay
            await Task.Delay(100);
        }
    }
}


