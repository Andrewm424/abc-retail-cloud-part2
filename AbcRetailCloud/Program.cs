using AbcRetailCloud.Services;
using AbcRetailCloud.Services.FunctionClients;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<TableService>();
builder.Services.AddSingleton<BlobService>();
builder.Services.AddSingleton<QueueService>();
builder.Services.AddHostedService<OrderProcessorService>();
builder.Services.AddSingleton<FileService>();
builder.Services.AddSession();

builder.Services.AddHttpClient<TableFunctionClient>();
builder.Services.AddHttpClient<BlobFunctionClient>();
builder.Services.AddHttpClient<QueueFunctionClient>();
builder.Services.AddHttpClient<FileFunctionClient>();



var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
