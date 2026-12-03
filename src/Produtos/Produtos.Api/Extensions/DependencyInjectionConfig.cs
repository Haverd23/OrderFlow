using Microsoft.EntityFrameworkCore;
using Order.Core.Mediator;
using Produtos.Application.Commands.CriarProduto;
using Produtos.Application.DTOs;
using Produtos.Application.Queries.ObterProdutoPorId;
using Produtos.Application.Services;
using Produtos.Application.Services.Interfaces;
using Produtos.Data;
using Produtos.Data.Repository;
using Produtos.Domain.Repository;

namespace Produtos.Api.Extensions
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IMediator, MediatorDispatcher>();

            services.AddDbContext<ProdutoDbContext>(options =>
                            options.UseSqlServer(
                             configuration.GetConnectionString("DefaultConnection")));
            
            services.AddScoped<IRequestHandler<CriarProdutoCommand, Guid>,CriarProdutoCommandHandler>();
            services.AddScoped<IRequestHandler<ObterProdutoPorIdQuery, ProdutoResponse>, ObterProdutoPorIdQueryHandler>();
            services.AddScoped<IProdutoRepository, ProdutoRepository>();

            services.AddHttpClient<IEstoqueService, EstoqueService>(client =>
            {
                var url = configuration["Services:Estoque"];

                client.BaseAddress = new Uri(url);
            });

            return services;


        }

    }
}
