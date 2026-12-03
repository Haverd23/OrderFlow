using Microsoft.EntityFrameworkCore;
using Order.Core.Mediator;
using Pedidos.Application.Commands.CriarPedido;
using Pedidos.Application.Services;
using Pedidos.Application.Services.Interfaces;
using Pedidos.Data;

namespace Pedidos.Api.Extensions
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IMediator, MediatorDispatcher>();
            services.AddScoped<IRequestHandler<CriarPedidoCommand, Guid>, CriarPedidoCommandHandler>();
            services.AddDbContext<PedidoDbContext>(options =>
                options.UseSqlServer(
                 configuration.GetConnectionString("DefaultConnection")
                )
                );

            services.AddHttpClient<IProdutoService, ProdutoService>(client =>
            {
                var url = configuration["Services:Produtos"];

                client.BaseAddress = new Uri(url);
            });

            return services;



        }

    }
}
