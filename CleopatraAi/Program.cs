using CleopatraAi.Db;
using CleopatraAi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);
var apiKey = builder.Configuration["Gemini:ApiKey"]
    ?? throw new InvalidOperationException("Gemini API key is missing.");

IChatClient chatClient = new OpenAI.Chat.ChatClient(
    "gemini-helium",
    new System.ClientModel.ApiKeyCredential(apiKey),
    new OpenAI.OpenAIClientOptions
    {
        Endpoint = new Uri("https://generativelanguage.googleapis.com/v1beta/openai/")
    }
).AsIChatClient();
builder.Services.AddScoped<ConversationService>();
builder.Services.AddSingleton<IChatClient>(chatClient);
builder.Services.AddControllers();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<HotelBookingImportService>();
builder.Services.AddScoped<AiAgentService>();
builder.Services.AddScoped<HotelService>();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing. Configure ConnectionStrings:DefaultConnection.");

builder.Services.AddDbContext<HotelDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddHttpClient<HotelService>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "My API v1"
        );
    });
}


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
