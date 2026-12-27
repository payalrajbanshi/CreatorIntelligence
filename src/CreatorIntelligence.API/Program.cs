using CreatorIntelligence.Infrastructure.DependencyInjection;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Application.Services.Creators;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<
    ICreatorRegistrationService,
    CreatorRegistrationService>();
builder.Services.AddScoped<ICreatorContentStyleService, CreatorContentStyleService>();

builder.Services.AddScoped<ICreatorQueryService, CreatorQueryService>();
builder.Services.AddScoped<ICreatorProfileService, CreatorProfileService>();
builder.Services.AddScoped<ICreatorNicheService, CreatorNicheService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();