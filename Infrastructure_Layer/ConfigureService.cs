using Application_Layer.Interfaces;
using Infrastructure_Layer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure_Layer
{
  public static class ConfigureService  //Why we create Configure services as static
        {
            public static void AddInfrastructure(this IServiceCollection services , IConfiguration configuration)
            {
            //We will register all the services of Infrastructure layer here

            services.AddDbContext<ProductDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });


            //services.AddScoped<InterfaceName,ClassNamw>();

            services.AddScoped<IProductDbContext , ProductDbContext>();
            //services.AddTransient<>();
            //services.AddSingleton<>();

            }

        
        
    }
}
