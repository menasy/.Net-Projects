var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register HttpClient
builder.Services.AddHttpClient();

// Register Client services
builder.Services.AddScoped<train_app.Clients.IPostClient, train_app.Clients.PostClient>();
builder.Services.AddScoped<train_app.Clients.IUserClient, train_app.Clients.UserClient>();

// Register Service layer
builder.Services.AddScoped<train_app.Services.PostServices>(); 
builder.Services.AddScoped<train_app.Services.UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();