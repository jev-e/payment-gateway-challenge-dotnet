using PaymentGateway.Api.Services;
using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
        public static WebApplicationBuilder AddPaymentGatewayServices(this WebApplicationBuilder builder)
        {
            var settings = builder.Configuration
                .GetSection("PaymentProcessorSettings")
                .Get<PaymentProcessorSettings>();

            ArgumentNullException.ThrowIfNull(settings);

            var isoCodes = builder.Configuration
                .GetSection("IsoCodes").Get<string[]>();

            ArgumentNullException.ThrowIfNull(isoCodes);

            var services = builder.Services;

            services.AddSingleton(new IsoCodeProvider(isoCodes));
            services.AddSingleton<PaymentValidator>();

            services.AddSingleton<PaymentsRepository>();
            services.AddHttpClient<IPaymentProcessor, PaymentProcessor>(httpOpts =>
                httpOpts.BaseAddress = new Uri(settings.BaseUrl)
            );

            return builder;
        }
    }
}
