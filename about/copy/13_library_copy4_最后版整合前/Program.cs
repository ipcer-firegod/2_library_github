using _13_library.UI;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using _13_library.Data.Repositories;
using _13_library.Service.Implementations;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using _13_library.Core.DTOs;
using FluentValidation;

namespace _13_library.src
{
    //public static class Program
    //{
    //    /// <summary>
    //    ///  The main entry point for the application.
    //    /// </summary>
    //    [STAThread]
    //    static void Main()
    //    {
    //        // To customize application configuration such as set high DPI settings or default font,
    //        // see https://aka.ms/applicationconfiguration.
    //        ApplicationConfiguration.Initialize();
    //        Application.Run(new FormLogin());
    //    }
    //}
    public static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // 创建主机以配置依赖注入
            var host = CreateHostBuilder().Build();
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                // 运行登录窗口，并注入服务
                Application.Run(services.GetRequiredService<FormLogin>());
            }
        }

        static IHostBuilder CreateHostBuilder()
        {
            return Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, config) =>
                {
                    // 添加appsettings.json配置
                    config.AddJsonFile("appsettings.json", optional: false);
                })
                .ConfigureServices((context, services) =>
                {
                    // 注册数据库相关服务
                    services.AddSingleton<IDatabaseHelper, MysqlHelper>();

                    // 注册UserRegisterDto
                    services.AddSingleton<UserRegisterDto>();


                    // 注册Repository
                    // services.AddScoped<IRepository<T>, BaseRepository<T>>();
                    services.AddScoped<IBookRepository, BookRepository>();
                    services.AddScoped<IUserRepository, UserRepository>();
                    services.AddScoped<IBorrowRepository, BorrowRepository>();

                    // 注册Validator
                    // services.AddScoped<BookValidator>();
                    // services.AddScoped<BorrowValidator>();
                    // services.AddScoped<UserLoginValidator>();
                    // services.AddScoped<UserRegisterValidator>();
                    // services.AddScoped<UserUpdatePwdValidator>();
                    // 替换为接口注册方式
                    services.AddScoped<IValidator<BookDto>, BookValidator>();
                    services.AddScoped<IValidator<BorrowRecordDto>, BorrowValidator>();
                    services.AddScoped<IValidator<UserLoginDto>, UserLoginValidator>();
                    services.AddScoped<IValidator<UserRegisterDto>, UserRegisterValidator>();
                    services.AddScoped<IValidator<UserUpdatePwdDto>, UserUpdatePwdValidator>();
                    // ... existing code ...


                    // 注册Service
                    services.AddScoped<IBookService, BookService>();
                    services.AddScoped<IUserService, UserService>();
                    services.AddScoped<IBorrowService, BorrowService>();

                    // 注册UI表单
                    services.AddTransient<FormLogin>();
                    services.AddTransient<FormSign>();
                    services.AddTransient<FormMain>();
                    services.AddTransient<FormBookManage>();
                    services.AddTransient<FormBorrowManage>();
                    services.AddTransient<FormUserBorrow>();
                    services.AddTransient<FormUserManage>();
                    services.AddTransient<FormUserProfile>();
                    // 添加其他表单...
                });

        }
    }

}