using Microsoft.EntityFrameworkCore;

public class ProductAPIContext(DbContextOptions<ProductAPIContext> options) : DbContext(options)
{
    public DbSet<ProductAPI.Product> Product { get; set; } = default!;
}
