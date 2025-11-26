using DiHasher;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var config = builder.Configuration;

services
    .AddOptions<HasherConfig>()
    .Bind(config.GetSection(nameof(HasherConfig)))
    .ValidateDataAnnotations()
    .ValidateOnStart();

services.AddSingleton<IHasherService, HasherService>();

var app = builder.Build();

app.MapGet("/", () => "Hello from DiHasher!");
app.MapGet(
    "/{input}", 
    (IHasherService service, string input) => 
        service.Hash(input)
            .Match(
                hash => Results.Ok(hash),
                ex => Results.Problem(ex.Message)
            )
);

app.Run();
