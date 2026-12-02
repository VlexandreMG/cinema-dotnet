using Apj.Web;

var builder = WebApplication.CreateBuilder(args);

// Branche l'APJ : connexion Oracle (section "Apj" de appsettings.json), session, connexion, menu.
builder.Services.AddApj(builder.Configuration, o =>
{
    o.TitreApplication = "Cin&eacute;ma";
    o.LienAccueil = "/accueil";
});

var app = builder.Build();

app.UseApj();
app.MapGet("/", () => Results.Redirect("/accueil"));
app.MapDefaultControllerRoute();

app.Run();
