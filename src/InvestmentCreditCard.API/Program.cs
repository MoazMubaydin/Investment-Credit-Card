using InvestmentCreditCard.API.Extensions;
using InvestmentCreditCard.API.Middleware;
using InvestmentCreditCard.Application;
using InvestmentCreditCard.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi(builder.Configuration);

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.DocumentTitle = "Investment Credit Card API");
}

app.UseCors(ApiServiceCollectionExtensions.FrontendCorsPolicy);
app.UseBackgroundJobs();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

await app.RunAsync();
