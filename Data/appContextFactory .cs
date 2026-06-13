using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDMaui.Data
{
    public class appContextFactory : IDesignTimeDbContextFactory<appContext>
    {
        public appContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<appContext>();
            optionsBuilder.UseSqlServer(
                "Server=FRANCO;Database=MauiDB;" +
                "User Id=efranco29;Password=Hon12azx;" +
                "TrustServerCertificate=True;"
            );

            return new appContext(optionsBuilder.Options);
        }
    }
}
