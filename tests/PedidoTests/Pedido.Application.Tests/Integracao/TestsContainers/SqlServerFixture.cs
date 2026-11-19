using System;
using System.Collections.Generic;
using System.Text;
using Testcontainers.MsSql;

namespace Pedido.Application.Tests.Integracao.TestsContainers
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