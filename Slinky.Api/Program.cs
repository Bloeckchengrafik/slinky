using Slinky.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOpenApi()
    .AddDbContextFactory<SlinkyDbContext>()
    .AddScoped<ISharedLinkService, SharedLinkService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapGet("/{hash}", (string hash, ISharedLinkService sharedLinks) =>
{
    var linkEntity = sharedLinks.GetByHash(hash);
    return linkEntity != null ? Results.Redirect(linkEntity.Url) : Results.BadRequest("Link not found!");
});

app.MapPut("/create", (Link link, ISharedLinkService sharedLinks) =>
{
    var linkEntity = sharedLinks.Create(link.Url);
    return linkEntity;
});

app.Run();


record Link(string Url);