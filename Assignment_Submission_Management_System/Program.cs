using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Interfaces.Services;
using Assignment_Submission_Management_System.Repositories;
using Assignment_Submission_Management_System.Services;

namespace Assignment_Submission_Management_System
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ---- Add services to the container ----
            builder.Services.AddControllers();
            builder.Services.AddAuthorization();

            // ---- Database ----
            if (builder.Environment.IsEnvironment("Testing"))
            {
                // Use In‑Memory for testing (no PostgreSQL required)
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseInMemoryDatabase("TestDb"));
            }
            else
            {
                // Use PostgreSQL for development/production
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
            }

            // ---- JWT Authentication ----
            var jwtSecret = builder.Configuration["JWT:Secret"]
                            ?? throw new InvalidOperationException("JWT Secret is not configured.");
            var key = Encoding.ASCII.GetBytes(jwtSecret);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            // ---- AutoMapper ----
            builder.Services.AddAutoMapper(typeof(Program));

            // ---- Repositories & Services ----
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IClassService, ClassService>();
            builder.Services.AddScoped<ISubjectService, SubjectService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IAssignmentService, AssignmentService>();
            builder.Services.AddScoped<ITeacherAssignmentService, TeacherAssignmentService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ISubmissionService, SubmissionService>();
            builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

            // ---- Swagger ----
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Assignment Submission API",
                    Version = "v1",
                    Description = "Role-based assignment management system for schools/colleges"
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' followed by a space and your JWT token.\nExample: \"Bearer abc123...\""
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(
                            "https://assignment-submission-management-sy-xi.vercel.app",  // your Vercel URL
                            "http://localhost:3000",                                     // local dev frontend
                            "https://localhost:3000"                                    // optional: if you use HTTPS locally
                        )
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();  // if you use cookies/session (you don't, but it's fine)
                });
            });


            // ---- Build the app ----
            var app = builder.Build();
            app.UseCors("AllowFrontend");

            // ---- Configure the HTTP request pipeline ----
            var enableSwagger = builder.Configuration.GetValue<bool>("EnableSwagger", false);

            if (app.Environment.IsDevelopment() || enableSwagger)
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Assignment Submission API v1");
                });
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            // ---- Apply migrations and seed data (skip for Testing) ----
            if (!app.Environment.IsEnvironment("Testing"))
            {
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    await dbContext.Database.MigrateAsync();

                    // Optional seed
                    // await DbInitializer.InitializeAsync(dbContext);
                }
            }

            app.Run();
        }
    }
}