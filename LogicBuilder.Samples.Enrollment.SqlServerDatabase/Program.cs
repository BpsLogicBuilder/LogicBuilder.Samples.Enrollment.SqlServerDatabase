
using AutoMapper;
using AutoMapper.Extensions.ExpressionMapping;
using Enrollment.BSL.AutoMapperProfiles;
using Enrollment.Contexts;
using Enrollment.Repositories;
using Enrollment.Stores;
using LogicBuilder.Samples.Enrollment.SqlServerDatabase;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

IConfigurationRoot config = new ConfigurationBuilder()
                .AddEnvironmentVariables()
                .Build();

IServiceProvider serviceProvider = new ServiceCollection().AddDbContext<MigrationContext>
    (
        options =>
        options.UseSqlServer(config.GetConnectionString("DefaultConnection")), ServiceLifetime.Transient
    )
    .AddDbContext<EnrollmentContext>
    (
        options =>
        options.UseSqlServer(config.GetConnectionString("DefaultConnection")), ServiceLifetime.Transient
    )
    .AddTransient<IEnrollmentStore, EnrollmentStore>()
    .AddTransient<IEnrollmentRepository, EnrollmentRepository>()
    .AddSingleton<AutoMapper.IConfigurationProvider>(ConfigurationHelper.GetMapperConfiguration(cfg => cfg.AddMaps(typeof(EnrollmentProfile).Assembly)))
    .AddTransient<IMapper>(sp => new Mapper(sp.GetRequiredService<AutoMapper.IConfigurationProvider>(), sp.GetService))
    .BuildServiceProvider();

using MigrationContext context = serviceProvider.GetRequiredService<MigrationContext>();
await context.Database.MigrateAsync();
await context.Database.EnsureCreatedAsync();
await DatabaseSeeder.Seed_Database(serviceProvider.GetRequiredService<IEnrollmentRepository>());