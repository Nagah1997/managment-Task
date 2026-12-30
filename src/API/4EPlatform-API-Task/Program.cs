using _4EPlatform.PermissionsGroupingChecker;
using _4EPlatform_API_Task;
using _4EPlatform_API_Task.MiddleWares;
using _4EPlatform_Transactions_API.Extention;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.FileProviders;


try
{
    var builder = WebApplication.CreateBuilder(args);


    builder.Services.AddUnitOfWorkRepository(builder);
    builder.Services.AddDiServices();
    builder.Services.AddGrpc(options =>
    {
        options.EnableDetailedErrors = true;
        options.MaxReceiveMessageSize = 500 * 1024 * 1024; // 500 MB
        options.MaxSendMessageSize = 500 * 1024 * 1024; // 500 MB
    });
    //builder.Services.AddGrpcReflection();
    const long maxSize = 500 * 1024 * 1024;

    builder.WebHost.ConfigureKestrel(options =>
    {
        options.Listen(IPAddress.Any, 7038, o => o.Protocols = HttpProtocols.Http2);

        // ADDED THIS LINE to fix the problem
        options.Listen(IPAddress.Any, 5006, o => o.Protocols = HttpProtocols.Http1);
        options.Limits.MaxRequestBodySize = maxSize;

    });
    builder.Services.Configure<FormOptions>(o =>
    {
        o.MultipartBodyLengthLimit = maxSize;
        o.ValueLengthLimit = int.MaxValue;
        o.MultipartHeadersLengthLimit = int.MaxValue;
    });

    //DBContext
    builder.Services.DatatBaseContext(builder, builder.Configuration?.GetValue<bool>("IsDevelopment") ?? false);
    builder.Services.AddUserManagementGrpcClients(builder.Configuration["GrpcServiceSettings:UserManagementUrl"] ?? "UserManagementUrl Not Found");
    builder.Services.AddCommonGrpcClients(builder.Configuration["GrpcServiceSettings:CommonUrl"] ?? " CommonUrl Not Found");
    builder.Services.AddNotificationsGrpcClients(builder.Configuration["GrpcServiceSettings:NotificationUrl"] ?? "NotificationsUrl Not Found");
    builder.Services.AddTransactionGrpcClients(builder.Configuration["GrpcServiceSettings:TransactionUrl"] ?? "TransactionUrl Not Found");
    builder.Services.AddTaskRealtedStudyGrpcClients(builder.Configuration["GrpcServiceSettings:StudiesUrl"] ?? "StudiesUrl Not Found");
    builder.Services.AddTaskRealtedCasesGrpcClients(builder.Configuration["GrpcServiceSettings:LegalUrl"] ?? "LegalUrl Not Found");
    builder.Services.AddBlogGrpcClients(builder.Configuration["GrpcServiceSettings:JudgementUrl"]);


    builder.Services.AddLocalizationOptions();
    builder.Logger(builder);
    //Log.Logger = new LoggerConfiguration()
    //      .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri("http://elasticsearch:9200"))
    //      {
    //          AutoRegisterTemplate = true,
    //          AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv6
    //      }).CreateLogger();
    //builder.Host.UseSerilog();
    //builder.Services.AddControllers();

    //var logger = new LoggerConfiguration()
    //          .ReadFrom.Configuration(builder.Configuration)
    //          .Enrich.FromLogContext()
    //          .CreateLogger();
    //builder.Host.UseSerilog(logger);
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.OperationFilter<CustomOperationFilter>();
    });
    #region Swagger
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Version = "v1",
            Title = "Task APIs Reference",
        });

        c.AddSecurityDefinition(
        "token",
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "Bearer",
            In = ParameterLocation.Header,
            Name = HeaderNames.Authorization
        }
            );
        c.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "token"
                            },
                        },
                        Array.Empty<string>()
                    }
        }
            );
    });
    #endregion
  
    builder.Services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
    builder.Services.AddRateLimitings(builder.Configuration);


    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowCors", policy =>
            policy.WithOrigins(
                    builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                        ?? new[] { "http://localhost:3000" })
                .AllowAnyHeader()
                .AllowAnyMethod());
    });


    builder.Services.AddVersioning();
    builder.Services.AddGrpc();

    builder.Services.AddAuthentication("Bearer")
          .AddJwtBearer("Bearer", options =>
          {
              // the name of your api resources   
              options.Audience = "UserManagementServer";
              /// identity server url                    
              options.Authority = builder.Configuration.GetValue<string>("IdentityUrl");
              options.RequireHttpsMetadata = false;
          });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("ResourceOwnerPolicy", policy =>
        {
            policy.AddAuthenticationSchemes("Bearer");
            policy.RequireClaim("scope", "4EMicroServices"); // Require scope associated with Resource Owner Password token
        });

        options.AddPolicy("ClientCredentialsPolicy", policy =>
        {
            policy.AddAuthenticationSchemes("Bearer");
            policy.RequireClaim("scope", "CPAggregatorAPI"); // Require scope associated with Client Credentials token
        });
    });
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();
    var app = builder.Build();
    //using (var scope = app.Services.CreateScope())
    //{
    //    var seeder = scope.ServiceProvider
    //        .GetRequiredService<GuidelineSeeder>();

    //    await seeder.SeedAsync();
    //}

    if (builder.Configuration?.GetValue<bool>("IsDevelopment") ?? false)
    {

        app.UseSwagger();
        app.UseSwaggerUI();

    }
    app.UseHsts();


    #region Localization Middleware

    // في Program.cs

    //app.UseMiddleware<GlobalExceptionHandler>();
    var options = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
    app.UseRequestLocalization(options.Value);
    #endregion
    using (var serviceScope = app.Services.CreateScope())
    {
        var dbContext = serviceScope.ServiceProvider.GetRequiredService<AppDBContext>();
        var serviceProvider = serviceScope.ServiceProvider;
        if (!serviceScope.ServiceProvider.GetService<AppDBContext>().AllMigrationsApplied())
        {
            serviceScope.ServiceProvider.GetService<AppDBContext>().Migrate();
        }
        ContextSeed.Seed(dbContext, serviceProvider, builder.Configuration);
    }

    //app.UseStaticFiles(new StaticFileOptions
    //{
    //    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),
    //    RequestPath = "/wwwroot"
    //});
    //app.MapGrpcReflectionService();
    app.UseCors("AllowCors");
    app.UseHsts();
    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseExceptionHandler();

    app.UseMiddleware<PermissionsGroupingCheckerMiddleware>();
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),
        RequestPath = "/wwwroot",
        OnPrepareResponse = ctx =>
        {
            // ��� CORS Headers
            ctx.Context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
            ctx.Context.Response.Headers.Add("Access-Control-Allow-Methods", "GET, OPTIONS");
            ctx.Context.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Accept");

            // Optional: Cache Control �������
            ctx.Context.Response.Headers.Add("Cache-Control", "public, max-age=3600");
        }
    });

    app.UseSerilogRequestLogging();
    app.AddMapGrpcServicesApp();
    app.UseRateLimiter();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
    throw ex;
}
