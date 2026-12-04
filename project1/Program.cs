using System.Text; using Microsoft.AspNetCore.Authentication.JwtBearer; using Microsoft.AspNetCore.Identity; using Microsoft.IdentityModel.Tokens; using Microsoft.OpenApi.Models; using project1.Data; using project1.Models; using project1.Interfaces; using project1.Repositories; using project1.Services; using project1.Helpers;
var builder=WebApplication.CreateBuilder(args);
var key=builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Set Jwt:Key using dotnet user-secrets");
if(Encoding.UTF8.GetByteCount(key)<32) throw new InvalidOperationException("JWT key must be at least 32 bytes");
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o=>{o.SwaggerDoc("v1",new OpenApiInfo{Title="Student Management API",Version="v1"});o.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{Type=SecuritySchemeType.Http,Scheme="bearer",BearerFormat="JWT"});o.AddSecurityRequirement(new OpenApiSecurityRequirement{{new OpenApiSecurityScheme{Reference=new OpenApiReference{Type=ReferenceType.SecurityScheme,Id="Bearer"}},Array.Empty<string>()}});});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new TokenValidationParameters{ValidateIssuer=true,ValidIssuer=builder.Configuration["Jwt:Issuer"],ValidateAudience=true,ValidAudience=builder.Configuration["Jwt:Audience"],ValidateLifetime=true,ValidateIssuerSigningKey=true,IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),ClockSkew=TimeSpan.Zero});
builder.Services.AddAuthorization();
builder.Services.AddSingleton<DbConnectionFactory>(); builder.Services.AddScoped<IPasswordHasher<User>,PasswordHasher<User>>(); builder.Services.AddScoped<JwtTokenGenerator>();
builder.Services.AddScoped<IUserRepository,UserRepository>(); builder.Services.AddScoped<IDepartmentRepository,DepartmentRepository>(); builder.Services.AddScoped<ISubjectRepository,SubjectRepository>(); builder.Services.AddScoped<IAcademicRecordRepository,AcademicRecordRepository>();
builder.Services.AddScoped<IAuthService,AuthService>(); builder.Services.AddScoped<IDepartmentService,DepartmentService>(); builder.Services.AddScoped<ISubjectService,SubjectService>(); builder.Services.AddScoped<IStudentService,StudentService>(); builder.Services.AddScoped<IAcademicRecordService,AcademicRecordService>();
var app=builder.Build();
app.UseExceptionHandler(error=>error.Run(async context=>{var ex=context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error; var status=ex is ApiException api?api.Status:500; context.Response.StatusCode=status; await context.Response.WriteAsJsonAsync(new {message=ex is ApiException?ex.Message:"Unexpected server error"});}));
if(app.Environment.IsDevelopment()){app.MapOpenApi();app.UseSwagger();app.UseSwaggerUI();}
app.UseHttpsRedirection(); app.UseDefaultFiles(); app.UseStaticFiles(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); app.Run();
