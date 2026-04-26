
using API.Dal.Context;
using API.Helper;
using API.Helper.Config;
using API.Helper.CustomMiddleware;
using API.Helper.Mapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Serilog;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors();

builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(AuthorizeAttribute));

})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
});

// This is need for windows auth in development
//builder.Services.AddAuthentication(IISDefaults.AuthenticationScheme);

// Automapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// Config help classConnectionStrings
builder.Services.Configure<AppSettingsSecret>(builder.Configuration.GetSection("AppSettings"));
builder.Services.Configure<ConnectionStrings>(builder.Configuration.GetSection("ConnectionStrings"));
builder.Services.Configure<EncryptionSettings>(builder.Configuration.GetSection("Encryption"));

// DAL - Sql - Ef
builder.Services.AddDbContext<CpaContext>(o =>
{
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//builder.Services.AddControllersWithViews()
//        .AddNewtonsoftJson(options =>
//         options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

builder.Services.AddControllersWithViews()
                   .AddNewtonsoftJson(options =>
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

//builder.Services.AddControllersWithViews().AddJsonOptions(jsonOptions =>
//{
//    jsonOptions.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
//});


builder.Services.AddControllers()
                .AddJsonOptions(o =>
                    o.JsonSerializerOptions.DictionaryKeyPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                );

//builder.Services.AddControllersWithViews().AddJsonOptions(jsonOptions =>
//{
//    jsonOptions.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
//});


// Serlog
//builder.Services.AddLogging(x =>
//{
//    x.AddSeq(builder.Configuration.GetSection("Sec"));

//});
builder.Services.AddSingleton(Log.Logger);


// Register DAL
builder.Services.AddScoped<SpRequestService>();

builder.Services.AddServices();
//builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
//builder.Services.AddAWSService<IAmazonS3>();



builder.Services.AddHttpContextAccessor();

//string destPath = builder.Configuration["LogPath:DubugFile"];
//SelfLog.Enable(msg =>
//{
//    File.AppendAllText(destPath, msg);
//    Debug.Print(msg);
//});



//builder.Host.UseSerilog((hostContext, services, configuration) =>
//{
//    configuration.ReadFrom.Configuration(builder.Configuration)
//    .Enrich.FromLogContext();
//    //.WriteTo.Seq();
//    //.WriteTo.File(builder.Configuration["LogPath:LogFile"], rollingInterval: RollingInterval.Day);
//});

builder.Host.UseSerilog((ctx, loggerConfiguration) =>
    {
        loggerConfiguration
            .ReadFrom.Configuration(ctx.Configuration)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("ApplicationName", "CPA")
            .Enrich.WithProperty("Environment", ctx.HostingEnvironment);
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        string swaggerJsonBasePath = string.IsNullOrWhiteSpace(c.RoutePrefix) ? "." : "..";
        c.SwaggerEndpoint($"{swaggerJsonBasePath}/swagger/v1/swagger.json", "My API");
    });


    app.UseCors(x => x
              .AllowAnyMethod()
              .AllowAnyHeader()
              .SetIsOriginAllowed(origin => true)
              .AllowCredentials());
}
else
{
    app.UseCors(x => x
          .WithMethods("GET", "POST", "PUT")
          .WithOrigins("https://ygncpa.azurewebsites.net/")
          .AllowAnyHeader()
          .AllowCredentials());
}


app.RegisterMiddeleare();
app.UseMiddleware<JwtMiddleware>();

app.MapControllers();
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions()
{
    OnPrepareResponse = context =>
    {
        // never cache index.html
        if (context.File.Name == "index.html")
        {
            context.Context.Response.Headers.Add("Cache-Control", "no-cache, no-store");
            context.Context.Response.Headers.Add("Expires", "-1");
        }
        else
        {
            context.Context.Response.Headers.Add("Cache-Control", "max-age=31536000");
            context.Context.Response.Headers.Add("Expires", "31536000");
        }
    }
});

app.Run();
