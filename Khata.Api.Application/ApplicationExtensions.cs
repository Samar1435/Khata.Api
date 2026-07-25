using System.Reflection;
using FluentValidation;
using Khata.Api.Application.Common.Behaviors;
using Khata.Api.Application.Services.Auth;
using Khata.Api.Application.Services.Entities;
using Khata.Api.Application.Services.Entries;
using Khata.Api.Application.Services.Parties;
using Khata.Api.Application.Services.Products;
using Khata.Api.Application.Services.Sellers;
using Khata.Api.Application.Services.StockMovements;
using Khata.Api.Application.Services.Sync;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Khata.Api.Application;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEntityService, EntityService>();
        services.AddScoped<IPartyService, PartyService>();
        services.AddScoped<ILedgerEntryService, LedgerEntryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISellerService, SellerService>();
        services.AddScoped<IStockMovementService, StockMovementService>();
        services.AddScoped<ISyncService, SyncService>();

        return services;
    }
}
