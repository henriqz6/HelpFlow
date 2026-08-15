using System.Text;
using System.Text.Json.Serialization;
using HelpFlow.Application;
using HelpFlow.Domain;
using HelpFlow.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.Extensions.FileProviders;

var builder=WebApplication.CreateBuilder(args);
var mysql=builder.Configuration["Database:Provider"]?.Equals("MySql",StringComparison.OrdinalIgnoreCase)==true;
if(mysql){var cs=builder.Configuration.GetConnectionString("MySql")!;builder.Services.AddDbContext<HelpFlowDbContext>(o=>o.UseMySql(cs,ServerVersion.AutoDetect(cs)));}
else builder.Services.AddDbContext<HelpFlowDbContext>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("Sqlite")??"Data Source=helpflow.db"));
builder.Services.AddScoped<IPasswordHasher<User>,PasswordHasher<User>>();builder.Services.AddScoped<IJwtService,JwtService>();builder.Services.AddScoped<ISlaService,SlaService>();builder.Services.AddScoped<ITicketService,TicketService>();
var secret=builder.Configuration["Jwt:Secret"]??"HelpFlow-chave-local-segura-com-mais-de-32-caracteres";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new(){ValidateIssuer=false,ValidateAudience=false,ValidateLifetime=true,ValidateIssuerSigningKey=true,IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),ClockSkew=TimeSpan.FromMinutes(1)});
builder.Services.AddAuthorization();builder.Services.AddControllers().AddJsonOptions(o=>o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));builder.Services.AddCors(o=>o.AddDefaultPolicy(p=>p.WithOrigins(builder.Configuration["FrontendUrl"]??"http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();builder.Services.AddSwaggerGen(o=>{o.SwaggerDoc("v1",new OpenApiInfo{Title="HelpFlow API",Version="v1",Description="API de gestão de chamados e SLA."});o.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{Type=SecuritySchemeType.Http,Scheme="bearer",BearerFormat="JWT",Description="Informe o token JWT."});});
var app=builder.Build();
app.Use(async(ctx,next)=>{try{await next();}catch(KeyNotFoundException ex){ctx.Response.StatusCode=404;await ctx.Response.WriteAsJsonAsync(new{message=string.IsNullOrWhiteSpace(ex.Message)?"Registro não encontrado.":ex.Message});}catch(UnauthorizedAccessException){ctx.Response.StatusCode=403;await ctx.Response.WriteAsJsonAsync(new{message="Você não possui acesso a este recurso."});}catch(InvalidOperationException ex){ctx.Response.StatusCode=409;await ctx.Response.WriteAsJsonAsync(new{message=ex.Message});}catch(Exception ex){app.Logger.LogError(ex,"Erro não tratado");ctx.Response.StatusCode=500;await ctx.Response.WriteAsJsonAsync(new{message="Não foi possível concluir a operação."});}});
var uploadPath=Path.Combine(app.Environment.ContentRootPath,"uploads");Directory.CreateDirectory(uploadPath);
app.UseCors();app.UseStaticFiles(new StaticFileOptions{FileProvider=new PhysicalFileProvider(uploadPath),RequestPath="/uploads",ServeUnknownFileTypes=true,DefaultContentType="application/octet-stream"});app.UseSwagger();app.UseSwaggerUI();app.UseAuthentication();app.UseAuthorization();app.MapControllers();app.MapGet("/api/health",()=>Results.Ok(new{status="UP",service="HelpFlow API"}));
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<HelpFlowDbContext>();var hasher=scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();var sla=scope.ServiceProvider.GetRequiredService<ISlaService>();await SeedData.Initialize(db,hasher,sla);}
app.Run();
public partial class Program { }
