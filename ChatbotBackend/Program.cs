
using Azure;
using Azure.AI.OpenAI;
using ChatbotBackend.Data;
using ChatbotBackend.Hubs;
using ChatbotBackend.Middlewear;
using ChatbotBackend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

string endpoint = Environment.GetEnvironmentVariable("AZUREOPENAIENDPOINT")
    ?? throw new InvalidOperationException("AZUREOPENAIENDPOINT environment variable is not configured.");
string apiKey = Environment.GetEnvironmentVariable("AZUREOPENAIKEY")
    ?? throw new InvalidOperationException("AZUREOPENAIKEY environment variable is not configured.");
string deploymentName = Environment.GetEnvironmentVariable("AZUREOPENAIDEPLOYMENT")
    ?? throw new InvalidOperationException("AZUREOPENAIDEPLOYMENT environment variable is not configured.");
var connectionString = Environment.GetEnvironmentVariable("SMILE");

var builder = WebApplication.CreateBuilder(args);

IChatClient chatClient = new AzureOpenAIClient(
    new Uri(endpoint),
    new AzureKeyCredential(apiKey))
.GetChatClient(deploymentName)
.AsIChatClient();

builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
});

//builder.Services.AddDbContext<LandlordModelDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddSingleton<IChatClient>(chatClient);
//builder.Services.AddScoped<Cleaning>(serviceProvider =>
//    new Cleaning(
//        serviceProvider.GetRequiredService<LandlordModelDbContext>(),
//        serviceProvider.GetRequiredService<IChatClient>(),
//        serviceProvider.GetRequiredService<IChatRecieveService>().Recieve,
//        serviceProvider.GetRequiredService<IChatSignalService>().Signal,
//        serviceProvider.GetRequiredService<IChatSendService>().GetInput));
builder.Services.AddSingleton<ChatSessionStateStore>();
builder.Services.AddScoped<IChatSendService, ChatSendService>();
builder.Services.AddScoped<IChatRecieveService, ChatRecieveService>();
builder.Services.AddScoped<IChatSignalService, ChatSignalService>();

builder.Services.AddSingleton<AppDataService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("All", policy => {
        policy.SetIsOriginAllowed(origin =>
        {
            var db = new AppDataService(builder.Configuration);

            return db.GetAllOriginHosts().Any(x => x == origin);
        })
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

var app = builder.Build();

app.Services.GetRequiredService<AppDataService>().Initialise();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("All");

app.UseAuthorization();

app.MapHub<ChatHub>("/chatHub");

app.MapEndpoints();

app.Run();
