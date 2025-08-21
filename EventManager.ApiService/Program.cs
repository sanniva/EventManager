
using EventManager.ApiService.Setup;
using EventManager.ApiService.Setup.Auth;
using EventManager.ApiService.Setup.DbContext;
using EventManager.ApiService.Setup.Emailing;
using EventManager.ApiService.Setup.Identity;
using EventManager.ApiService.Setup.JsonsOptions;
using EventManager.ApiService.Setup.Jwt;
using EventManager.ApiService.Setup.OpenApi;
using EventManager.ApiService.Setup.Scalar;
using EventManager.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

builder.Services.AddXOpenApi();

builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddXJsonOptions();

builder.AddRedisDistributedCache("cache");

builder.AddXDbContextExtension();

builder.Services.AddXIdentityCore();

builder.Services.AddXJwt();

builder.Services.AddXAuthentication();

builder.Services.AddXAuthorization();

if (builder.Environment.IsDevelopment())
{
    builder.AddXTestEmailing();
}
else
{
    builder.AddXEmailing();
}

builder.Services.AddXMiscServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.UseXScalar();
}

//app.MapIdentityApi<>()

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapDefaultEndpoints();

app.Run();