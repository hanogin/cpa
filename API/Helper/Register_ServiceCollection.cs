using API.Dal.Context.Interface;
using API.Service;
using API.Service.Interface;
using DAL.Context;
using Service;

namespace API.Helper
{
    public static class Register_ServiceCollection
    {
        public static void AddServices(this IServiceCollection services)
        {
            // Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<GlobalService>();
            services.AddScoped<ClientService>();
            services.AddScoped<TestService>();
            //services.AddScoped<AmazonS3Service>();
            services.AddScoped<FileService>();

            // Dal
            services.AddScoped<IDapperBaseRepository, DapperBaseRepository>();
        }
    }
}
