var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/Index/Index", "");
});

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorPages();

app.Run();