using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using System.Threading.RateLimiting;
using Web.Components;
using Web.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddHttpContextAccessor();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name="TaiFashion.Session";
    options.Cookie.HttpOnly=true;
    options.Cookie.SameSite=SameSiteMode.Lax;
    options.LoginPath="/dang-nhap";
    options.AccessDeniedPath="/khong-co-quyen";
    options.ExpireTimeSpan=TimeSpan.FromHours(8);
    options.SlidingExpiration=true;
});
builder.Services.AddAuthorization();
builder.Services.AddAntiforgery();
builder.Services.AddDataProtection().SetApplicationName("TaiFashion.Web");
builder.Services.AddScoped<ShopSession>();
builder.Services.AddRateLimiter(options => { options.RejectionStatusCode=StatusCodes.Status429TooManyRequests; options.AddPolicy("login", context =>
    RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "local",_ => new FixedWindowRateLimiterOptions
    { PermitLimit=15,Window=TimeSpan.FromMinutes(1),QueueLimit=0 })); });
var configured=builder.Configuration.GetConnectionString("TaiFashion");
if(!string.IsNullOrWhiteSpace(configured)) Environment.SetEnvironmentVariable("TAIFASHION_CONNECTION_STRING",configured);

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error",createScopeForErrors:true);
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStatusCodePagesWithReExecute("/not-found",createScopeForStatusCodePages:true);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseAntiforgery();
app.Use(async(context,next)=>
{
    context.Response.Headers["X-Content-Type-Options"]="nosniff";
    context.Response.Headers["Referrer-Policy"]="same-origin";
    if(!Path.HasExtension(context.Request.Path)) context.Response.Headers.CacheControl="no-cache, no-store";
    await next();
});
app.MapStaticAssets();
app.MapShopEndpoints();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
    app.Run();
