
using _4EPlatform.Application.ClientGrpc.Lookup;
using _4EPlatform.Application.ClientGrpc.NotificationClient;
using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.IClientGrpc.Lookup;
using _4EPlatform.Application.IClientGrpc.NotificationClient;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Application.Service.LKSecretLevelServices;
using _4EPlatform.Application.Service.TransactionStudiesServices;
using _4EPlatform.PermissionsGroupingChecker;
using _4EPlatForm.Infrastrucure.AI.Agents.implement;
using _4EPlatForm.Infrastrucure.AI.Agents.Interfaces;
using _4EPlatForm.Infrastrucure.AI.AiTaskAssistant;
using _4EPlatForm.Infrastrucure.Casching;
using _4EPlatForm.Infrastrucure.RAG;
using _4EPlatform_API_Task.MiddleWares;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace _4EPlatform_API_Template.Extention
{
    public static class ServiceExtension
    {

        public static void AddMapGrpcServicesApp(this WebApplication app)
        {


            app.MapGrpcService<TaskAssignmentService>();
            app.MapGrpcService<LKSecretLevelService>();
            app.MapGrpcService<TransactionStudyService>();
            app.MapGrpcService<TaskService>();

        }

        public static void AddUnitOfWorkRepository(this IServiceCollection services, WebApplicationBuilder config)
        {
            services.AddScoped<ICacheService,RedisCacheService>();
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration =
                      config.Configuration.GetConnectionString("Redis");

                options.InstanceName = "4EPlatform:";
            });

            services.AddScoped<GuidelineSeeder>();

            // تسجيل الـ Client في DI
            var endpoint = config.Configuration["AI:Endpoint"]
                ?? "https://generativelanguage.googleapis.com/v1beta/openai/";
            var model = config.Configuration["AI:Model"]
                ?? "gemini-1.5-flash";
            var apiKey = config.Configuration["AI:ApiKey"]
                ?? throw new InvalidOperationException("AI:ApiKey is missing. Set it with user-secrets or an environment variable.");

            services.AddChatClient(sp =>
                new OpenAIClient(
                        new ApiKeyCredential(apiKey),
                        new OpenAIClientOptions
                        {
                            Endpoint = new Uri(endpoint),
                            NetworkTimeout = TimeSpan.FromSeconds(120)
                        })
                    .GetChatClient(model)
                    .AsIChatClient())
            .UseLogging();

            services.AddHttpClient<IBCoreSmartClient, BCoreSmartClient>(
                (sp, client) =>
                {
                    var configuration =
                        sp.GetRequiredService<IConfiguration>();

                    var endpoint = configuration["AI:Endpoint"]
                        ?? throw new InvalidOperationException(
                            "AI:Endpoint is missing.");

                    client.BaseAddress = new Uri(endpoint);
                    client.Timeout = TimeSpan.FromSeconds(360);
                });
            services.AddHttpClient<IEmbeddingService, GeminiEmbeddingService>();

    

            services.AddHttpClient<IAIService, GeminiAIService>(client =>
            {
                client.BaseAddress = new Uri(endpoint);

                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer",
                        apiKey);
            });

            services.AddHttpClient<IVectorStore, QdrantVectorStore>(
                (sp, client) =>
                {
                    var configuration =
                        sp.GetRequiredService<IConfiguration>();

                    var endpoint = configuration["Qdrant:BaseUrl"]
                        ?? throw new InvalidOperationException(
                            "Qdrant:BaseUrl is missing.");
                    client.BaseAddress = new Uri(endpoint);
                });


            services.AddSingleton<ChatClient>(sp =>
            {

                var openAIClient = new OpenAIClient(
                    new ApiKeyCredential(apiKey),
                    new OpenAIClientOptions
                    {
                        Endpoint = new Uri(endpoint)
                    });
                return openAIClient.GetChatClient(model);
            });

            services.AddScoped<ITaskAssistant, AiTaskAssistant>();
            services.AddScoped<IAgentService, TaskAgent>();
            services.AddScoped<IManagmentAgentService, TaskManagerAgent>();
            services.AddScoped<IUserTasksAgent, UserTasksAgent>();
            services.AddScoped<IStatisticsAgent, StatisticsAgent>();
            services.AddScoped<IOverdueAgent,OverdueAgent>();
            services.AddScoped<IStatusAgent, StatusAgent>();
            services.AddScoped< ITaskAssistant, AiTaskAssistant>();
            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddScoped(typeof(IGRepository<>), typeof(GRepository<>));
            services.AddScoped<UserProtoHelper>();
            services.AddScoped<NotificationsHelper>();
            services.AddScoped<PermissionsGroupingCheckerMiddleware, PermissionsGroupingCheckerMiddleware>();
            services.AddScoped<INotificationClient, NotificationClient>();
            services.AddScoped<ILookupClient, LookupClient>();
            services.AddScoped<NotificationSender>();
            services.AddSingleton<_4EPlatform.Application.ClientGrpc.NotificationClient.NotificationQueue>();
            services.AddHostedService<_4EPlatform.Application.ClientGrpc.NotificationClient.NotificationBackgroundService>();
            services.AddScoped<IUserClient, UserClient>();
            services.AddHttpContextAccessor();
        }
        public static void AddDiServices(this IServiceCollection services)
        {
            //    services.AddAutoMapper(AppDomain.CurrentDomain.Load("4EPlatform.Application"));

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(ApplicationLayer).Assembly);
            });

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(typeof(ApplicationLayer).Assembly);

            services.AddScoped<GlobalExceptionHandler, GlobalExceptionHandler>();
            services.AddSingleton<ITokenService, TokenService>();

            services.AddValidatorsFromAssembly(typeof(GetTaskResultDTOValidator).Assembly);

        }

        public static void AddRateLimitings(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddRateLimiter(options =>
            {
                var rateLimitSection = configuration.GetSection("RateLimit");
                var permitLimit = rateLimitSection.GetValue<int>("PermitLimit");
                var queueLimit = rateLimitSection.GetValue<int>("QueueLimit");
                var windowSeconds = rateLimitSection.GetValue<int>("WindowSeconds");
                options.AddFixedWindowLimiter("FixedWindowPolicy", opt =>
                {
                    opt.Window = TimeSpan.FromSeconds(windowSeconds);
                    opt.PermitLimit = permitLimit;
                    opt.QueueLimit = queueLimit;
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                }).RejectionStatusCode = 429;
            });
        }

        public static void AddVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning().AddApiExplorer(options =>
            {
                // Add the versioned API explorer, which also adds IApiVersionDescriptionProvider service
                // note: the specified format code will format the version as "'v'major[.minor][-status]"
                options.GroupNameFormat = "'v'VVV";

                // note: this option is only necessary when versioning by url segment. the SubstitutionFormat
                // can also be used to control the format of the API version in route templates
            });
        }
        public static void AddLocalizationOptions(this IServiceCollection services)
        {
            #region Localization
            services.AddLocalization(opt =>
            {
                opt.ResourcesPath = "";
            });

            services.Configure<RequestLocalizationOptions>(options =>
            {
                List<CultureInfo> supportedCultures = new List<CultureInfo>{
            new CultureInfo("en-US"),
            new CultureInfo("de-DE"),
            new CultureInfo("fr-FR"),
            new CultureInfo("ar")};

                options.DefaultRequestCulture = new RequestCulture("ar");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });

            #endregion
        }
    }
}
