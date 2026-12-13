namespace KarmakarShopBackend.API.Extensions
{
    public static class EFCoreExtensions
    {
        public static IServiceCollection InjectDbContext(this IServiceCollection services, IConfiguration configuration)
        {
            // Add PostgreSQL database connection string
            services.AddDbContext<DatabaseContext>(option => option.UseNpgsql(
                configuration.GetConnectionString("Default")));

            return services;
        }
    }
}