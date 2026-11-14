using Testcontainers.MsSql;

namespace Estoque.Application.Tests.Integracao.TestContainers
{
    public class SqlServerFixture : IAsyncLifetime
    {
        public MsSqlContainer Container { get; }
        public string ConnectionString => Container.GetConnectionString();

        public SqlServerFixture()
        {
            Container = new MsSqlBuilder().Build();
        }

        public async Task InitializeAsync()
        {
            await Container.StartAsync();
        }

        public async Task DisposeAsync()
        {
            await Container.DisposeAsync();
        }
    }
}