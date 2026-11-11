using SwiftSwapper.Web.Components;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Antiforgery;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "SwiftSwapper.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
        options.SlidingExpiration = false;
        options.LoginPath = "/login";
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();


builder.Services.AddScoped<SwiftSwapper.Web.Services.Auth.AuthSession>();

builder.Services.AddHttpClient("SwiftSwapperAPI", client =>
{
    var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
        ?? "https://localhost:7290/";

    client.BaseAddress = new Uri(apiBaseUrl);
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapPost("/account/login", async (
    HttpContext context,
    IHttpClientFactory httpClientFactory) =>
{
    var antiforgery = context.RequestServices
        .GetRequiredService<IAntiforgery>();

    await antiforgery.ValidateRequestAsync(context);

    var form = await context.Request.ReadFormAsync();

    var email = form["Email"].ToString();
    var password = form["Password"].ToString();
    var returnUrl = form["ReturnUrl"].ToString();

    var client = httpClientFactory.CreateClient("SwiftSwapperAPI");

    var response = await client.PostAsJsonAsync(
        "api/auth/login",
        new { Email = email, Password = password });

    if (response.StatusCode == System.Net.HttpStatusCode.Locked)
    {
        return Results.Redirect("/login?error=locked");
    }

    if (!response.IsSuccessStatusCode)
    {
        return Results.Redirect("/login?error=invalid");
    }

    var result = await response.Content.ReadFromJsonAsync<LoginApiResponse>();

    if (result == null)
    {
        return Results.Redirect("/login?error=server");
    }

    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, result.UserId),
        new Claim(ClaimTypes.Email, result.Email),
        new Claim("PublicUserId", result.PublicUserId),
        new Claim("AccessToken", result.Token)
    };

    var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme);

    await context.SignInAsync(
    CookieAuthenticationDefaults.AuthenticationScheme,
    new ClaimsPrincipal(identity),
    new AuthenticationProperties
    {
        IsPersistent = true,
        ExpiresUtc = DateTime.SpecifyKind(
            result.ExpiresAt,
            DateTimeKind.Utc)
    });

    return Results.LocalRedirect(
    !string.IsNullOrWhiteSpace(returnUrl) &&
    Uri.IsWellFormedUriString(returnUrl, UriKind.Relative) &&
    returnUrl.StartsWith("/") &&
    !returnUrl.StartsWith("//") &&
    !returnUrl.StartsWith("/\\")
        ? returnUrl
        : "/"
);
});

app.MapPost("/account/logout", async (HttpContext context) =>
{
    var antiforgery = context.RequestServices
        .GetRequiredService<IAntiforgery>();

    await antiforgery.ValidateRequestAsync(context);

    await context.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.Redirect("/login");
});

app.MapGet("/account/expired", async (HttpContext context) =>
{
    await context.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.Redirect("/login?error=expired");
});

app.Run();

public record LoginApiResponse(
    string Token,
    DateTime ExpiresAt,
    string UserId,
    string PublicUserId,
    string Email);
