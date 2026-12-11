using Microsoft.EntityFrameworkCore;
using Order.Core.Mediator;
using Pedidos.Application.Commands.CriarPedido;
using Pedidos.Application.Services;
using Pedidos.Application.Services.Interfaces;
using Pedidos.Data;
using Pedidos.Data.Repository;
using Pedidos.Domain.Repository;

namespace Pedidos.Api.Extensions
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IMediator, MediatorDispatcher>();
            services.AddScoped<IPedidoRepository, PedidoRepository>();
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
            services.AddHttpClient<IEstoqueService, EstoqueService>(client =>
            {
                var url = configuration["Services:Estoque"];

                client.BaseAddress = new Uri(url);
            });

            return services;



        }

    }
}
