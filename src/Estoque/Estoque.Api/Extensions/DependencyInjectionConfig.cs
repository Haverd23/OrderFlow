using Estoque.Application.Commands.CriarEstoque;
using Estoque.Application.Commands.RemoverDeEstoque;
using Estoque.Application.Queries.ObterProdutoPorId;
using Estoque.Data;
using Estoque.Data.Repository;
using Estoque.Domain.Repository;
using EstoqueApplication.Commands.CriarEstoque;
using Microsoft.EntityFrameworkCore;
using Order.Core.Mediator;

namespace Estoque.Api.Extensions
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IMediator, MediatorDispatcher>();

            services.AddScoped<IRequestHandler<CriarEstoqueCommand, Guid>, CriarEstoqueCommandHandler>();
            services.AddScoped<IRequestHandler<RemoverDeEstoqueCommand, Guid>, RemoverDeEstoqueCommandHandler>();
            services.AddScoped<IRequestHandler<ObterQuantidadeDeProdutoPorIdQuery, int>, ObterQuantidadeDeProdutoPorIdQueryHandler>();
            services.AddScoped<IEstoqueRepository, EstoqueRepository>();

            services.AddDbContext<EstoqueDbContext>(options =>
                options.UseSqlServer(
                 configuration.GetConnectionString("DefaultConnection")
    )
);

            return services;
        }
    }
}