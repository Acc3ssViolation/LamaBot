using LamaBot.Database;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace LamaBot.Tests
{
    internal class ApplicationDbContextFactory : IDisposable
    {
        private DbConnection? _connection;

        public ApplicationDbContext CreateContext()
        {
            if (_connection == null)
            {
                _connection = new SqliteConnection("DataSource=:memory:");
                _connection.Open();

                var options = CreateOptions(_connection);
                using (var context = new ApplicationDbContext(options))
                {
                    context.Database.EnsureCreated();
                }
            }

            return new ApplicationDbContext(CreateOptions(_connection));
        }

        public void Dispose()
        {
            if (_connection != null)
            {
                _connection.Dispose();
                _connection = null;
            }
        }

        private DbContextOptions<ApplicationDbContext> CreateOptions(DbConnection connection)
        {
            return new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection).Options;
        }
    }
}
