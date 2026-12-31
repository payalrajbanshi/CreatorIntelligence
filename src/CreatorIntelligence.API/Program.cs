
using CreatorIntelligence.Infrastructure.DependencyInjection;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Application.Services.Creators;
using CreatorIntelligence.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("https://creatorintelligence.onrender.com")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
var pythonBaseUrl =
    builder.Configuration["PythonAI:BaseUrl"]
    ?? "http://127.0.0.1:8000";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();

builder.Services.AddHttpClient(
    "PythonAI",
    client =>
    {
        client.BaseAddress = new Uri(pythonBaseUrl);
    });

builder.Services.AddHttpClient<
    ICampaignAnalysisService,
    CampaignAnalysisService>(client =>
    {
        client.BaseAddress = new Uri(pythonBaseUrl);
    });

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<
    ICreatorRegistrationService,
    CreatorRegistrationService>();

builder.Services.AddScoped<
    ICreatorContentStyleService,
    CreatorContentStyleService>();

builder.Services.AddScoped<
    ICreatorQueryService,
    CreatorQueryService>();

builder.Services.AddScoped<
    ICreatorProfileService,
    CreatorProfileService>();

builder.Services.AddScoped<
    ICreatorNicheService,
    CreatorNicheService>();

builder.Services.AddScoped<
    ICampaignAnalysisQueryService,
    CampaignAnalysisQueryService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
