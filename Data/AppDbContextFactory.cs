
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BancoDigital.Data
{
    public class AppDbContextFactory
        : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>();

            options.UseMySql(
                "server=localhost;port=3306;database=banco_digital;user=root;password=",
                new MySqlServerVersion(new Version(8, 0, 0))
            );

            return new AppDbContext(options.Options);
        }
    }
}
