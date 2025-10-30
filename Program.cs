using EmployeeTracker.Components;
using EmployeeTracker.Data;
using EmployeeTracker.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers(); 

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("updates");
builder.Services.AddScoped<IEmployeeUpdateService, EmployeeUpdateService>();
// builder.Services.AddHostedService<MonthlyUpdateWorker>();
//builder.Services.AddHttpClient("updates", (sp, client) =>
//{
//    var cfg = sp.GetRequiredService<IConfiguration>();
//    var baseUrl = cfg["Updates:WebhookUrl"];
//    if (string.IsNullOrWhiteSpace(baseUrl))
//          throw new InvalidOperationException("Updates:WebhookUrl is not configured");
//    client.BaseAddress = new Uri(baseUrl);
//});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
//if you have auth, else skip
app.UseAuthorization();

app.UseAuthentication(); // i

app.UseAntiforgery();

app.MapControllers();
app.MapRazorComponents<App>();


app.Run();  






// Add services to the container.
//builder.Services.AddRazorComponents()
//    .AddInteractiveServerComponents();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Error", createScopeForErrors: true);
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();


//app.UseAntiforgery();

//app.MapStaticAssets();
//app.MapRazorComponents<App>()
//    .AddInteractiveServerRenderMode();

//app.Run();
