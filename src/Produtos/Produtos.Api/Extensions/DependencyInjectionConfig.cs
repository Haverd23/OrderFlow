using Order.Core.Mediator;
using Produtos.Application.Commands.CriarProduto;
using Produtos.Data.Mediator;
using Produtos.Data.Repository;
using Produtos.Domain.Repository;

namespace Produtos.Api.Extensions
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IMediator, MediatorDispatcher>();

            services.AddScoped<IRequestHandler<CriarProdutoCommand, Guid>,CriarProdutoCommandHandler>();
            services.AddScoped<IProdutoRepository, ProdutoRepository>();

            return services;


        }

    }
}
