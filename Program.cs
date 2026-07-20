using Fapanese.Data;
using Fapanese.Services.Implementations;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// ──────────────────────────────────────────────────────────────
// 1. Database - SQL Server + EF Core
// ──────────────────────────────────────────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.CommandTimeout(60))
    // Suppress pending migration warning: enum->string changes don't alter DB schema
    .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));

// ──────────────────────────────────────────────────────────────
// 2. JWT Authentication (thay thế Spring Security + OAuth2 Resource Server)
// ──────────────────────────────────────────────────────────────
var signerKey = builder.Configuration["Jwt:SignerKey"]
    ?? throw new InvalidOperationException("Jwt:SignerKey is not configured");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = "ktnl.com",
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signerKey)),
        ClockSkew = TimeSpan.Zero,
        NameClaimType = "sub",
        // Do NOT set RoleClaimType = "scope" here — we handle it in OnTokenValidated
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (string.IsNullOrWhiteSpace(context.Token)
                && context.Request.Cookies.TryGetValue("fapanese_access_token", out var cookieToken))
            {
                context.Token = cookieToken;
            }
            return Task.CompletedTask;
        },
        // Split the space-separated "scope" claim into individual role claims
        // so [Authorize(Roles = "ROLE_ADMIN")] works correctly.
        // JWT scope example: "ROLE_ADMIN READ_USER WRITE_USER MANAGE_COURSE"
        OnTokenValidated = context =>
        {
            var identity = context.Principal?.Identity as System.Security.Claims.ClaimsIdentity;
            if (identity != null)
            {
                var tokenUse = identity.FindFirst("token_use")?.Value;
                if (string.Equals(tokenUse, "refresh", StringComparison.OrdinalIgnoreCase))
                {
                    context.Fail("Refresh token cannot be used as access token");
                    return Task.CompletedTask;
                }

                var scopeClaim = identity.FindFirst("scope")?.Value;
                if (!string.IsNullOrEmpty(scopeClaim))
                {
                    foreach (var role in scopeClaim.Split(' ', System.StringSplitOptions.RemoveEmptyEntries))
                    {
                        // Add each scope part as a ClaimTypes.Role so [Authorize(Roles=...)] works
                        if (!identity.HasClaim(System.Security.Claims.ClaimTypes.Role, role))
                            identity.AddClaim(new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, role));
                    }
                }
            }
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            context.HandleResponse();
            // API requests → return JSON 401
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsync(
                    "{\"code\":401,\"message\":\"Unauthorized - Token không hợp lệ hoặc đã hết hạn\"}");
            }
            // MVC/browser requests → let the page load; JS will handle auth
            context.Response.Redirect("/Auth/Login");
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// ──────────────────────────────────────────────────────────────
// 3. CORS (thay CorsConfigurationSource Java)
// ──────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ──────────────────────────────────────────────────────────────
// 4. AutoMapper
// ──────────────────────────────────────────────────────────────
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<Fapanese.Mappings.MappingProfile>();
});

// ──────────────────────────────────────────────────────────────
// 5. MVC + API Controllers + Razor Views
// ──────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // PascalCase
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// ──────────────────────────────────────────────────────────────
// 6. Swagger / OpenAPI (thay SpringDoc Java)
// ──────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Fapanese API",
        Version = "v1",
        Description = "API cho hệ thống học tiếng Nhật Fapanese"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập JWT token: Bearer {token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ──────────────────────────────────────────────────────────────
// 7. Dependency Injection - Services (thay @Service Spring)
// ──────────────────────────────────────────────────────────────
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IOtpTokenService, OtpTokenService>();
builder.Services.AddScoped<ITokenValidationService, TokenValidationService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ILessonService, LessonService>();
builder.Services.AddScoped<IVocabularyService, VocabularyService>();
builder.Services.AddScoped<IGrammarService, GrammarService>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IOverviewService, OverviewService>();
builder.Services.AddScoped<IOverviewPartService, OverviewPartService>();
builder.Services.AddScoped<ISpeakingService, SpeakingService>();
builder.Services.AddScoped<ISpeakingExamService, SpeakingExamService>();
builder.Services.AddScoped<IFinalExamService, FinalExamService>();
builder.Services.AddScoped<IMiddleExamService, MiddleExamService>();
builder.Services.AddScoped<IMaterialService, MaterialService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IClassCourseService, ClassCourseService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IOpenAIService, OpenAIService>();
builder.Services.AddScoped<ITextToSpeechService, TextToSpeechService>();
builder.Services.AddScoped<ISpeechToTextService, SpeechToTextService>();

// HttpClient for Azure OpenAI
builder.Services.AddHttpClient<IOpenAIService, OpenAIService>();
builder.Services.AddHttpClient<ITextToSpeechService, TextToSpeechService>();
builder.Services.AddHttpClient<ISpeechToTextService, SpeechToTextService>();

// Session cho MVC Views
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

// ──────────────────────────────────────────────────────────────
// 8. Cloudinary Config
// ──────────────────────────────────────────────────────────────
// builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("Cloudinary"));

// ──────────────────────────────────────────────────────────────
// BUILD APPLICATION
// ──────────────────────────────────────────────────────────────
var app = builder.Build();

// ──────────────────────────────────────────────────────────────
// 9. Database Migration + Seed Data
// ──────────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        db.Database.Migrate();
        await SeedDataAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        try
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Error while migrating or seeding database");
        }
        catch
        {
            Console.Error.WriteLine("Error while migrating or seeding database: " + ex.Message);
        }
    }
}

// ──────────────────────────────────────────────────────────────
// 10. Middleware Pipeline
// ──────────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Chỉ dùng HTTPS redirect khi không phải Development (tránh warning khi chưa cấu hình HTTPS)
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowAll");
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Swagger backs the admin API Docs page. Keep it enabled in every environment,
// but protect both the UI and swagger.json behind ROLE_ADMIN.
app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/swagger"),
    branch =>
    {
        branch.Use(async (context, next) =>
        {
            if (context.User?.Identity?.IsAuthenticated != true)
            {
                if (context.Request.Path.Value?.EndsWith(".json", StringComparison.OrdinalIgnoreCase) == true)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "text/plain; charset=utf-8";
                    await context.Response.WriteAsync("Unauthorized");
                }
                else
                {
                    context.Response.Redirect("/Auth/Login");
                }
                return;
            }

            if (!context.User.IsInRole("ROLE_ADMIN"))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "text/plain; charset=utf-8";
                await context.Response.WriteAsync("Forbidden - API Docs chi danh cho Admin.");
                return;
            }

            await next();
        });
    });

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fapanese API v1");
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "Fapanese API Docs";
    c.DisplayRequestDuration();
    c.EnableDeepLinking();
});

// MVC Routes
app.MapControllerRoute(
    name: "admin",
    pattern: "admin/{action=Dashboard}/{id?}",
    defaults: new { controller = "Admin" });

// Alias /courses → Course/Index
app.MapControllerRoute(
    name: "courses-alias",
    pattern: "courses",
    defaults: new { controller = "Course", action = "Index" });

app.MapControllerRoute(
    name: "course-lesson",
    pattern: "course/lesson/{id:long}",
    defaults: new { controller = "Lesson", action = "Index" });

app.MapControllerRoute(
    name: "course-detail",
    pattern: "course/detail/{code}",
    defaults: new { controller = "Course", action = "Detail" });

app.MapControllerRoute(
    name: "user-profile",
    pattern: "profile",
    defaults: new { controller = "User", action = "Profile" });

app.MapControllerRoute(
    name: "user-favorites",
    pattern: "favorites",
    defaults: new { controller = "User", action = "Favorites" });

// ── Class routes
app.MapControllerRoute(name: "class-index", pattern: "class", defaults: new { controller = "Class", action = "Index" });
app.MapControllerRoute(name: "class-detail", pattern: "class/detail/{id:long}", defaults: new { controller = "Class", action = "Detail" });

// ── Personal schedule route
app.MapControllerRoute(name: "schedule-index", pattern: "schedule", defaults: new { controller = "Schedule", action = "Index" });

// ── Student routes (MVC)
app.MapControllerRoute(name: "student-index", pattern: "admin/students", defaults: new { controller = "StudentMvc", action = "Index" });
app.MapControllerRoute(name: "student-myclasses", pattern: "student/my-classes", defaults: new { controller = "StudentMvc", action = "MyClasses" });
app.MapControllerRoute(name: "student-progress", pattern: "student/progress", defaults: new { controller = "StudentMvc", action = "Progress" });

// ── Material routes
app.MapControllerRoute(name: "material-index", pattern: "materials", defaults: new { controller = "Material", action = "Index" });
app.MapControllerRoute(name: "material-submit", pattern: "material/submit", defaults: new { controller = "Material", action = "Submit" });

// ── Exam routes
app.MapControllerRoute(name: "exam-middle", pattern: "exam/middle", defaults: new { controller = "Exam", action = "Middle" });
app.MapControllerRoute(name: "exam-final", pattern: "exam/final", defaults: new { controller = "Exam", action = "Final" });

// ── Vocabulary routes
app.MapControllerRoute(name: "vocab-index", pattern: "vocabulary", defaults: new { controller = "Vocabulary", action = "Index" });
app.MapControllerRoute(name: "vocab-practice", pattern: "vocabulary/practice", defaults: new { controller = "Vocabulary", action = "Practice" });
app.MapControllerRoute(name: "vocab-favorites", pattern: "vocabulary/favorites", defaults: new { controller = "Vocabulary", action = "Favorites" });

// ── Grammar routes
app.MapControllerRoute(name: "grammar-index", pattern: "grammar", defaults: new { controller = "Grammar", action = "Index" });

// ── Question (Ngân hàng câu hỏi) route
app.MapControllerRoute(name: "question-index", pattern: "question", defaults: new { controller = "Question", action = "Index" });

// ── Speaking route
app.MapControllerRoute(name: "speaking-test", pattern: "speaking/test", defaults: new { controller = "Speaking", action = "Test" });

// ── Overview routes
app.MapControllerRoute(name: "overview-index", pattern: "overview", defaults: new { controller = "Overview", action = "Index" });

// ── Alphabet route
app.MapControllerRoute(name: "alphabet-index", pattern: "alphabet", defaults: new { controller = "Alphabet", action = "Index" });
app.MapControllerRoute(name: "overview-part", pattern: "overview/part/{id:long}", defaults: new { controller = "Overview", action = "Part" });

// ── AI Chat page
app.MapControllerRoute(name: "ai-chat", pattern: "ai-chat", defaults: new { controller = "AiChat", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// API Routes
app.MapControllers();
app.Run();

// ──────────────────────────────────────────────────────────────
// Seed Data (tương đương ApplicationInitConfig.java)
// ──────────────────────────────────────────────────────────────
static async Task SeedDataAsync(IServiceProvider services)
{
    var context = services.GetRequiredService<ApplicationDbContext>();
    var config = services.GetRequiredService<IConfiguration>();

    // Seed Permissions
    if (!context.Permissions.Any())
    {
        context.Permissions.AddRange(
            new Fapanese.Models.Entities.Permission { PermName = "READ_USER", Description = "Đọc thông tin user" },
            new Fapanese.Models.Entities.Permission { PermName = "WRITE_USER", Description = "Tạo/sửa user" },
            new Fapanese.Models.Entities.Permission { PermName = "MANAGE_COURSE", Description = "Quản lý khóa học" }
        );
        await context.SaveChangesAsync();
    }

    // Seed Roles
    if (!context.Roles.Any())
    {
        var readPerm = context.Permissions.First(p => p.PermName == "READ_USER");
        var writePerm = context.Permissions.First(p => p.PermName == "WRITE_USER");
        var coursePerm = context.Permissions.First(p => p.PermName == "MANAGE_COURSE");

        context.Roles.AddRange(
            new Fapanese.Models.Entities.Role
            {
                RoleName = "ADMIN",
                Description = "Quản trị viên",
                Permissions = new HashSet<Fapanese.Models.Entities.Permission> { readPerm, writePerm, coursePerm }
            },
            new Fapanese.Models.Entities.Role
            {
                RoleName = "LECTURER",
                Description = "Giảng viên",
                Permissions = new HashSet<Fapanese.Models.Entities.Permission> { readPerm, coursePerm }
            },
            new Fapanese.Models.Entities.Role
            {
                RoleName = "STUDENT",
                Description = "Sinh viên",
                Permissions = new HashSet<Fapanese.Models.Entities.Permission> { readPerm }
            }
        );
        await context.SaveChangesAsync();
    }

    // Seed Admin account
    var adminEmail = config["AdminAccount:Email"] ?? "admin@fapanese.com";
    if (!context.Users.Any(u => u.Email == adminEmail))
    {
        var adminPassword = config["AdminAccount:Password"] ?? "Admin@123";
        var adminUser = new Fapanese.Models.Entities.User
        {
            Email = adminEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword, 10),
            Status = 3
        };
        context.Users.Add(adminUser);
        await context.SaveChangesAsync();

        context.UserRoles.Add(new Fapanese.Models.Entities.UserRole
        {
            UserId = adminUser.Id,
            RoleName = "ADMIN"
        });
        await context.SaveChangesAsync();
    }

    await SeedSpeakingQuestionPracticeAsync(context);
}

static async Task SeedSpeakingQuestionPracticeAsync(ApplicationDbContext context)
{
    var questionExams = await context.SpeakingExams
        .Where(e => e.Type != null && e.Type.ToLower() == "question")
        .ToListAsync();

    foreach (var exam in questionExams)
    {
        var hasQuestionPractice = await context.Speakings
            .AnyAsync(s => s.SpeakingExamId == exam.Id && s.Type != null && s.Type.ToLower() == "question");

        if (hasQuestionPractice) continue;

        var practices = new[]
        {
            new
            {
                Topic = "Cau hoi tu do: Gioi thieu ban than",
                Question = "じこしょうかいをしてください。",
                Romaji = "Jiko shoukai o shite kudasai.",
                Meaning = "Hãy tự giới thiệu bản thân.",
                Answer = "はじめまして。わたしはアンです。ベトナム人です。どうぞよろしくおねがいします。",
                AnswerRomaji = "Hajimemashite. Watashi wa An desu. Betonamujin desu. Douzo yoroshiku onegaishimasu.",
                AnswerMeaning = "Rất hân hạnh. Tôi là An. Tôi là người Việt Nam. Rất mong được giúp đỡ."
            },
            new
            {
                Topic = "Cau hoi tu do: So thich",
                Question = "あなたのしゅみはなんですか。",
                Romaji = "Anata no shumi wa nan desu ka.",
                Meaning = "Sở thích của bạn là gì?",
                Answer = "わたしのしゅみはおんがくをきくことです。",
                AnswerRomaji = "Watashi no shumi wa ongaku o kiku koto desu.",
                AnswerMeaning = "Sở thích của tôi là nghe nhạc."
            },
            new
            {
                Topic = "Cau hoi tu do: Mot ngay cua ban",
                Question = "まいにちなにをしますか。",
                Romaji = "Mainichi nani o shimasu ka.",
                Meaning = "Hằng ngày bạn làm gì?",
                Answer = "まいにちがっこうへいきます。そして、日本語をべんきょうします。",
                AnswerRomaji = "Mainichi gakkou e ikimasu. Soshite, nihongo o benkyou shimasu.",
                AnswerMeaning = "Hằng ngày tôi đi học. Sau đó, tôi học tiếng Nhật."
            },
            new
            {
                Topic = "Cau hoi tu do: Mon an yeu thich",
                Question = "すきなたべものはなんですか。",
                Romaji = "Suki na tabemono wa nan desu ka.",
                Meaning = "Món ăn bạn thích là gì?",
                Answer = "わたしはすしがすきです。とてもおいしいです。",
                AnswerRomaji = "Watashi wa sushi ga suki desu. Totemo oishii desu.",
                AnswerMeaning = "Tôi thích sushi. Nó rất ngon."
            }
        };

        foreach (var item in practices)
        {
            context.Speakings.Add(new Fapanese.Models.Entities.Speaking
            {
                SpeakingExamId = exam.Id,
                Type = "question",
                Topic = item.Topic,
                Description = item.Meaning,
                SpeakingQuestions = new List<Fapanese.Models.Entities.SpeakingQuestion>
                {
                    new()
                    {
                        Question = item.Question,
                        QuestionRomaji = item.Romaji,
                        QuestionMeaning = item.Meaning,
                        Answer = item.Answer,
                        AnswerRomaji = item.AnswerRomaji,
                        AnswerMeaning = item.AnswerMeaning
                    }
                }
            });
        }
    }

    await context.SaveChangesAsync();
}
