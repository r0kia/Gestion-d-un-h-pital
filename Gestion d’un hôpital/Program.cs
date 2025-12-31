var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// ✅ SESSION
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ✅ SESSION OBLIGATOIRE ICI
app.UseSession();

app.UseAuthorization();

app.MapRazorPages();
app.Run();


