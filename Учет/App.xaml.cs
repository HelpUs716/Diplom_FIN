using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Windows;
using Учет.Core;
using Учет.Data;
using Учет.Data.Interfaces;
using Учет.Data.Repositories;
using Учет.Enums;
using Учет.Models;
using Учет.Services;
using Учет.ViewModels;
using Учет.Views;

namespace Учет
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);


            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var services = new ServiceCollection();
            ConfigureServices(services, configuration);

            ServiceProvider = services.BuildServiceProvider();

            using (var scope = ServiceProvider.CreateScope())
            {
                var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<УчетDbContext>>();
                using var context = factory.CreateDbContext();
                context.Database.EnsureCreated();

                if (!context.Departments.Any())
                {
                    context.Departments.AddRange(
                        new Department { Name = "Администрация" },
                        new Department { Name = "IT Отдел" },
                        new Department { Name = "Бухгалтерия" }
                    );
                    context.SaveChanges();

                    if (!context.Assets.Any())
                    {
                        var adminDept = context.Departments.FirstOrDefault(d => d.Name == "Администрация");
                        if (adminDept != null)
                        {
                            context.Assets.Add(new Asset
                            {
                                ShortName = "Тест ПК",
                                FullName = "HP ProDesk 400 G6",
                                InventoryNumber = "INV-001",
                                CommissioningDate = DateTime.Today,
                                PlannedWriteOffDate = DateTime.Today.AddYears(5),
                                Status = (int)AssetStatus.InService,
                                RepairCount = 0,
                                DepartmentId = adminDept.Id,
                                AssetTypeName = "ПК"
                            });
                            context.SaveChanges();
                        }
                    }
                }
            }

            var authWindow = ServiceProvider.GetRequiredService<AuthWindow>();
            bool? authResult = authWindow.ShowDialog();

            if (authResult == true)
            {
                var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
                mainWindow.Show();
                Application.Current.MainWindow = mainWindow;
            }
        }

        private void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContextFactory<УчетDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddTransient<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IValidationService, ValidationService>();
            services.AddScoped<IDocumentService, DocumentService>();
            services.AddScoped<IUserService, UserService>();
            services.AddSingleton<IUserSessionService, UserSessionService>();

            services.AddTransient<MainWindowViewModel>();
            services.AddTransient<MainWindow>();
            services.AddTransient<AssetEditViewModel>();
            services.AddTransient<AssetEditWindow>();
            services.AddTransient<AuthViewModel>();
            services.AddTransient<AuthWindow>();
            services.AddTransient<RepairHistoryViewModel>();
            services.AddTransient<RepairHistoryWindow>();
            services.AddTransient<DepartmentManagementViewModel>();
            services.AddTransient<DepartmentEditViewModel>();
            services.AddTransient<DepartmentEditWindow>();
            services.AddTransient<DocumentTypeSelectorViewModel>();
            services.AddTransient<DocumentTypeSelectorWindow>();
        }
    }
}