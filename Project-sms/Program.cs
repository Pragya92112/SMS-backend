using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text;
using System.Security.Claims;
using Project_sms;
using Project_sms.DataBase_Helper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<AuthHelper>();
builder.Services.AddScoped<JwtTokenHelper>();

var key = "ThisIsASecretKeyThatIsLongEnoughToBeSecure";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        RoleClaimType = ClaimTypes.Role
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("StudentPolicy", policy => policy.RequireRole("Student"));
    options.AddPolicy("TeacherPolicy", policy => policy.RequireRole("Teacher"));
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
});

builder.Services.AddSingleton<RegisterStudentDBH>();
builder.Services.AddSingleton<DatabaseHelper>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new DatabaseHelper(connectionString);
});

builder.Services.AddSingleton<heplSupportDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new heplSupportDBH(connectionString);
});

builder.Services.AddScoped<StateRepository>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection");
    return new StateRepository(connectionString);
});

builder.Services.AddScoped<DistrictRepository>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection");
    return new DistrictRepository(connectionString);
});

builder.Services.AddSingleton<DoubtStudentDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new DoubtStudentDBH(connectionString);
});

builder.Services.AddSingleton<RoleDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new RoleDBH(connectionString);
});

builder.Services.AddSingleton<MonthlyFeeDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new MonthlyFeeDBH(connectionString);
});

builder.Services.AddSingleton<LeaveApplicationDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new LeaveApplicationDBH(connectionString);
});

builder.Services.AddSingleton<QuizDBHelper>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new QuizDBHelper(connectionString);
});

// LeaveApplicationsTeacher

builder.Services.AddSingleton<LeaveApplicationsTeacherDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new LeaveApplicationsTeacherDBH(connectionString);
});

builder.Services.AddSingleton<TeacherTimeTableDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new TeacherTimeTableDBH(connectionString);
});


builder.Services.AddSingleton<TeacherDoubtDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new TeacherDoubtDBH(connectionString);
});

builder.Services.AddSingleton<StudentAttendanceDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new StudentAttendanceDBH(connectionString);
});

builder.Services.AddSingleton<TeacherimportantContactDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new TeacherimportantContactDBH(connectionString);
});

builder.Services.AddSingleton<ClassesDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new ClassesDBH(connectionString);
});

// Section Builder
builder.Services.AddSingleton<SectionDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new SectionDBH(connectionString);
});

// Section Builder
builder.Services.AddSingleton<FeeStructureDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new FeeStructureDBH(connectionString);
});

builder.Services.AddSingleton<FeeDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new FeeDBH(connectionString);
});


builder.Services.AddSingleton<QuestionOptionDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new QuestionOptionDBH(connectionString);
});
//acedmic year
builder.Services.AddSingleton<AcademicYearDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new AcademicYearDBH(connectionString);
});
// Subject Builder
builder.Services.AddSingleton<SubjectDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new SubjectDBH(connectionString);
});

//Quiz Subject Builder
builder.Services.AddSingleton<QuizDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new QuizDBH(connectionString);
});



//Quiz Builder
builder.Services.AddSingleton<QuizSDBh>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new QuizSDBh(connectionString);
});

builder.Services.AddSingleton<StudentAttendenceDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new StudentAttendenceDBH(connectionString);
});

// Student TimeTable
builder.Services.AddSingleton<TimeTableDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new TimeTableDBH(connectionString);
});

builder.Services.AddSingleton<StudentTimeTableDetailsDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new StudentTimeTableDetailsDBH(connectionString);
});



// Academic_Calendr

builder.Services.AddSingleton<Academic_CalenderDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new Academic_CalenderDBH(connectionString);
});


// Question Builder




// QuestionOption Builder




// CourseTopics Builder

builder.Services.AddSingleton<CourseTopicDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new CourseTopicDBH(connectionString);
});

//Admin_Dashboard

builder.Services.AddSingleton<Admin_DashboardDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new Admin_DashboardDBH(connectionString);
});


// TeachersNotification Builder
builder.Services.AddSingleton<TeachersNotificationDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new TeachersNotificationDBH(connectionString);
});

// studentsNotification Builder

builder.Services.AddSingleton<StudentsNotificationDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new StudentsNotificationDBH(connectionString);
});

// CreateAdmin Builder
builder.Services.AddSingleton<CreateAdminDBH>();

builder.Services.AddSingleton<ClassTeacherAssignmentDBH>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new ClassTeacherAssignmentDBH(connectionString);
});

builder.Services.AddSingleton<TeacherDBH>();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(options =>
    options.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader());

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
