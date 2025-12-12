using AssignmentModule6;

namespace AssignmentModule6
{
    public class Program
    {
        public static void Main()
        {
            var builder = WebApplication.CreateBuilder();

            // Add services to the container.

            // Configure logging - Console sink, enable Debug for endpoints and detailed diagnostics
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.SetMinimumLevel(LogLevel.Debug);

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            var logger = app.Services.GetRequiredService<ILogger<Program>>();

            // Log the API token being used (for debugging purposes only - remove in production)
            var apiToken = builder.Configuration.GetValue<string>("ApiToken:StaticToken");
            logger.LogInformation("API Token loaded from configuration: {TokenPreview}", 
                string.IsNullOrEmpty(apiToken) ? "NOT FOUND" : $"{apiToken[..4]}***");

            // Global exception logging middleware (logs unhandled exceptions)
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Unhandled exception processing request {Method} {Path}", context.Request?.Method, context.Request?.Path);
                    throw;
                }
            });

            // Initialize in-memory database on application startup.
            // Adjust the numbers below as needed (or replace with configuration values).
            bool customersCreated = AppDB.CreateCustomers(true, 50);
            if (customersCreated)
            {
                var customers = AppDB.GetCustomerList();
                AppDB.CreateInvoices(customers);
                AppDB.CreatePhoneNumbers(customers);

                logger.LogInformation($"AppDB initialized: {AppDB.GetCustomerCount()} customers, {AppDB.GetInvoiceCount()} Invoices, {AppDB.GetPhoneNumberCount()} Telephone Numbers");
            }
            else
            {
                logger.LogWarning("AppDB.CreateCustomers returned false. No customers were created on startup.");
            }
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
