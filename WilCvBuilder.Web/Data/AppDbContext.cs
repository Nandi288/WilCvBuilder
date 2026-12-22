using Microsoft.EntityFrameworkCore;

namespace WilCvBuilder.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {

    }

}