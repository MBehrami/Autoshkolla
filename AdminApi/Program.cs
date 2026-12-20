using System.Reflection;
using System.Text;
using AdminApi.Models;
using AdminApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);


var AllowSpecificOrigins = "_allowSpecificOrigins";

//Sql Server Connection String
builder.Services.AddDbContextPool<AppDbContext>(opt=>opt.UseSqlServer(builder.Configuration["ConnectionStrings:ApiConnStringMssql"]));

//Mysql Server Connection String
/* builder.Services.AddDbContextPool<AppDbContext>(opt=>opt.UseMySql
(builder.Configuration["ConnectionStrings:ApiConnStringMysql"],
ServerVersion.AutoDetect(builder.Configuration["ConnectionStrings:ApiConnStringMysql"]))); */

//Sqlite Connection String
//builder.Services.AddDbContextPool<AppDbContext>(opt=>opt.UseSqlite(builder.Configuration["ConnectionStrings:ApiConnStringSqlite"]));

//PostgreSql Connection String
//builder.Services.AddDbContextPool<AppDbContext>(opt=>opt.UseNpgsql(builder.Configuration["ConnectionStrings:ApiConnStringPostgreSql"]));

//Oracle Connection String
//builder.Services.AddDbContextPool<AppDbContext>(opt=>opt.UseOracle(builder.Configuration["ConnectionStrings:ApiConnStringOracle"]));

builder.Services.AddScoped(typeof(ISqlRepository<>), typeof(SqlRepository<>));

builder.Services.AddScoped<IFileService, FileService>();

string[] allowedOrigins = [
    "http://localhost:3000",
    "http://localhost:5173",
    "http://127.0.0.1:5173",
    "http://46.225.108.159",
    "https://46.225.108.159",
    "http://www.dmsautoshkollalinda.com",
    "https://www.dmsautoshkollalinda.com",
    "http://dmsautoshkollalinda.com",
    "https://dmsautoshkollalinda.com",
    "http://etestimi.autoshkollalinda.online",
    "https://etestimi.autoshkollalinda.online"
];

builder.Services.AddCors(options=>
{
    options.AddPolicy(name:AllowSpecificOrigins,builder=>
        {
            builder.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
});

builder.Services.AddControllers();

builder.Services.AddTransient<IMailService,MailService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options=>{
    options.RequireHttpsMetadata=false;
    options.SaveToken=true;
    // Disable default claim-type mapping so "sub" and "role" stay as-is in ClaimsPrincipal
    options.MapInboundClaims=false;
#pragma warning disable CS8604 // Possible null reference argument.
    options.TokenValidationParameters=new TokenValidationParameters
        {
            ValidateIssuer=true,
            ValidateAudience=true,
            ValidateLifetime=true,
            ValidateIssuerSigningKey=true,
            ValidIssuer=builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"])),
            ClockSkew = TimeSpan.Zero,
            // Tell ASP.NET to look for "role" claim for [Authorize(Roles=...)]
            RoleClaimType = "role",
            NameClaimType = "sub"
        };
#pragma warning restore CS8604 // Possible null reference argument.
});

IdentityModelEventSource.ShowPII = false;

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v2", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Admin API v2",
        Version = "v2",
        Description = "API to communicate with Client Project"
    });               
    options.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme()
    {
            Name = "Authorization",  
            Type = SecuritySchemeType.ApiKey,  
            Scheme = "Bearer",  
            BearerFormat = "JWT",  
            In = ParameterLocation.Header,  
            Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement  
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
                new string[] {}  

        }  
    });
    // Set the comments path for the Swagger JSON and UI.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

builder.Services.Configure<FormOptions>(o => {
    o.ValueLengthLimit = 10 * 1024 * 1024;
    o.MultipartBodyLengthLimit = 10 * 1024 * 1024;
    o.MemoryBufferThreshold = 2 * 1024 * 1024;
});

// Local dev: listen on port 5002. On IIS, the server manages the binding.
if (builder.Environment.IsDevelopment())
{
    builder.WebHost.UseUrls("http://localhost:5002");
}


var app = builder.Build();

// Ensure Candidates-related tables exist (creates them if missing when no migration was run)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.SetCommandTimeout(180);
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.ExamQuestions', N'U') IS NOT NULL
               AND NOT EXISTS (
                   SELECT 1
                   FROM INFORMATION_SCHEMA.COLUMNS
                   WHERE TABLE_NAME = 'ExamQuestions'
                     AND COLUMN_NAME = 'ImageGuid'
               )
            BEGIN
                ALTER TABLE [dbo].[ExamQuestions] ADD [ImageGuid] NVARCHAR(36) NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Column may already exist or table may not be present yet */ }
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[Categories] (
                    [CategoryId] INT IDENTITY(1,1) NOT NULL,
                    [CategoryName] NVARCHAR(10) NOT NULL,
                    [Description] NVARCHAR(500) NULL,
                    [IsActive] BIT NOT NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
                );
                INSERT INTO [dbo].[Categories] ([CategoryName],[Description],[IsActive],[AddedBy],[DateAdded],[IsMigrationData])
                VALUES (N'A1',NULL,1,1,GETUTCDATE(),1),(N'A2',NULL,1,1,GETUTCDATE(),1),(N'A',NULL,1,1,GETUTCDATE(),1),(N'B',NULL,1,1,GETUTCDATE(),1),(N'B+E',NULL,1,1,GETUTCDATE(),1),(N'C1',NULL,1,1,GETUTCDATE(),1),(N'C',NULL,1,1,GETUTCDATE(),1);
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Tables may already exist */ }
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.Candidates', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[Candidates] (
                    [CandidateId] INT IDENTITY(1,1) NOT NULL,
                    [SerialNumber] NVARCHAR(4) NULL,
                    [FirstName] NVARCHAR(100) NOT NULL,
                    [ParentName] NVARCHAR(100) NULL,
                    [LastName] NVARCHAR(100) NOT NULL,
                    [DateOfBirth] NVARCHAR(20) NULL,
                    [PersonalNumber] NVARCHAR(10) NULL,
                    [PhoneNumber] NVARCHAR(50) NULL,
                    [PlaceOfBirth] NVARCHAR(200) NULL,
                    [Address] NVARCHAR(500) NULL,
                    [CategoryId] INT NOT NULL,
                    [InstructorId] INT NULL,
                    [VehicleType] NVARCHAR(20) NULL,
                    [PaymentMethod] NVARCHAR(20) NULL,
                    [PracticalHours] INT NULL,
                    [TotalServiceAmount] INT NOT NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_Candidates] PRIMARY KEY ([CandidateId]),
                    CONSTRAINT [FK_Candidates_Categories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories]([CategoryId]),
                    CONSTRAINT [FK_Candidates_Users] FOREIGN KEY ([InstructorId]) REFERENCES [dbo].[Users]([UserId])
                );
            END
            -- Make SerialNumber nullable for existing DBs
            IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'SerialNumber' AND IS_NULLABLE = 'NO')
            BEGIN
                ALTER TABLE [dbo].[Candidates] ALTER COLUMN [SerialNumber] NVARCHAR(4) NULL;
            END
            -- Add new payment columns
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'DocWithdrawalAmount')
            BEGIN
                ALTER TABLE [dbo].[Candidates] ADD [DocWithdrawalAmount] INT NULL;
            END
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'DocWithdrawalDate')
            BEGIN
                ALTER TABLE [dbo].[Candidates] ADD [DocWithdrawalDate] NVARCHAR(20) NULL;
            END
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'DrivingPaymentAmount')
            BEGIN
                ALTER TABLE [dbo].[Candidates] ADD [DrivingPaymentAmount] INT NULL;
            END
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'DrivingPaymentDate')
            BEGIN
                ALTER TABLE [dbo].[Candidates] ADD [DrivingPaymentDate] NVARCHAR(20) NULL;
            END
            -- Manually chosen registration date (dd.MM.yyyy)
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'RegistrationDate')
            BEGIN
                ALTER TABLE [dbo].[Candidates] ADD [RegistrationDate] NVARCHAR(20) NULL;
            END
            -- Additional free-text notes
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'AvailableSchedule')
            BEGIN
                ALTER TABLE [dbo].[Candidates] ADD [AvailableSchedule] NVARCHAR(MAX) NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Table may already exist */ }

    // ── Candidate uniqueness: PersonalNumber must be unique per Category (composite),
    //    NOT globally. Drop any legacy single-column unique index/constraint on
    //    PersonalNumber, then create a filtered composite unique index. Filtered so
    //    NULL/blank personal numbers are not forced unique.
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.Candidates', N'U') IS NOT NULL
            BEGIN
                -- Find a legacy UNIQUE index/constraint that covers ONLY PersonalNumber.
                DECLARE @objName sysname, @isConstraint bit;
                SELECT TOP 1 @objName = i.name, @isConstraint = i.is_unique_constraint
                FROM sys.indexes i
                INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
                INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
                WHERE i.object_id = OBJECT_ID(N'dbo.Candidates')
                  AND i.is_unique = 1
                  AND i.is_primary_key = 0
                  AND c.name = 'PersonalNumber'
                  AND (SELECT COUNT(*) FROM sys.index_columns ic2
                       WHERE ic2.object_id = i.object_id AND ic2.index_id = i.index_id) = 1;

                IF @objName IS NOT NULL
                BEGIN
                    IF @isConstraint = 1
                        EXEC('ALTER TABLE [dbo].[Candidates] DROP CONSTRAINT [' + @objName + '];');
                    ELSE
                        EXEC('DROP INDEX [' + @objName + '] ON [dbo].[Candidates];');
                END

                IF NOT EXISTS (
                    SELECT 1 FROM sys.indexes
                    WHERE name = N'UX_Candidates_PersonalNumber_CategoryId'
                      AND object_id = OBJECT_ID(N'dbo.Candidates')
                )
                BEGIN
                    CREATE UNIQUE INDEX [UX_Candidates_PersonalNumber_CategoryId]
                    ON [dbo].[Candidates]([PersonalNumber], [CategoryId])
                    WHERE [PersonalNumber] IS NOT NULL;
                END
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Composite unique index may already exist, or existing duplicate data prevents creation */ }
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.CandidateInstallments', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[CandidateInstallments] (
                    [InstallmentId] INT IDENTITY(1,1) NOT NULL,
                    [CandidateId] INT NOT NULL,
                    [InstallmentNumber] INT NOT NULL,
                    [Amount] INT NOT NULL,
                    [InstallmentDate] NVARCHAR(20) NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_CandidateInstallments] PRIMARY KEY ([InstallmentId]),
                    CONSTRAINT [FK_CandidateInstallments_Candidates] FOREIGN KEY ([CandidateId]) REFERENCES [dbo].[Candidates]([CandidateId])
                );
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Table may already exist */ }
    // Ensure Instructor menu group exists (so Instructor role gets only Candidates in sidebar)
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuGroup] WHERE [MenuGroupID] = 3)
            BEGIN
                SET IDENTITY_INSERT [dbo].[MenuGroup] ON;
                INSERT INTO [dbo].[MenuGroup] ([MenuGroupID],[MenuGroupName],[IsActive],[DateAdded],[AddedBy],[IsMigrationData])
                VALUES (3, N'Instructor Group', 1, GETUTCDATE(), 1, 0);
                SET IDENTITY_INSERT [dbo].[MenuGroup] OFF;
            END
            IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuGroupWiseMenuMapping] WHERE [MenuGroupId] = 3 AND [MenuId] = 14)
            BEGIN
                INSERT INTO [dbo].[MenuGroupWiseMenuMapping] ([MenuGroupId],[MenuId],[IsActive],[IsMigrationData],[DateAdded],[AddedBy])
                VALUES (3, 14, 1, 1, GETUTCDATE(), 1);
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* MenuGroup may already exist */ }
    // Ensure Instructor role exists and uses Instructor Group (MenuGroupId=3) so sidebar shows only Candidates
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [RoleName] = N'Instructor')
            BEGIN
                INSERT INTO [dbo].[UserRole] ([RoleName],[RoleDesc],[MenuGroupId],[IsActive],[AddedBy],[DateAdded],[IsMigrationData])
                VALUES (N'Instructor', N'Driving instructor', 3, 1, 1, GETUTCDATE(), 0);
            END
            ELSE
            BEGIN
                UPDATE [dbo].[UserRole] SET [MenuGroupId] = 3 WHERE [RoleName] = N'Instructor';
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Role may already exist */ }
    // Ensure Instructors menu item exists for Admin (MenuGroupId=1)
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM [dbo].[Menu] WHERE [MenuID] = 15)
            BEGIN
                SET IDENTITY_INSERT [dbo].[Menu] ON;
                INSERT INTO [dbo].[Menu] ([MenuID],[ParentID],[MenuTitle],[URL],[IsSubMenu],[SortOrder],[IconClass],[IsActive],[DateAdded],[AddedBy],[IsMigrationData])
                VALUES (15, 0, N'Instructors', N'/instructors', 0, 9, N'mdi-account-tie', 1, GETUTCDATE(), 1, 1);
                SET IDENTITY_INSERT [dbo].[Menu] OFF;
            END
            IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuGroupWiseMenuMapping] WHERE [MenuGroupId] = 1 AND [MenuId] = 15)
            BEGIN
                INSERT INTO [dbo].[MenuGroupWiseMenuMapping] ([MenuGroupId],[MenuId],[IsActive],[IsMigrationData],[DateAdded],[AddedBy])
                VALUES (1, 15, 1, 1, GETUTCDATE(), 1);
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Menu may already exist */ }
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.InstructorProfiles', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[InstructorProfiles] (
                    [InstructorProfileId] INT IDENTITY(1,1) NOT NULL,
                    [UserId] INT NOT NULL,
                    [FirstName] NVARCHAR(100) NULL,
                    [ParentName] NVARCHAR(100) NULL,
                    [LastName] NVARCHAR(100) NULL,
                    [PersonalNumber] NVARCHAR(10) NULL,
                    [ScheduleType] NVARCHAR(20) NULL,
                    [LicenseNumber] NVARCHAR(50) NULL,
                    [LicenseValidityDate] NVARCHAR(20) NULL,
                    [LicensePhotoPath] NVARCHAR(500) NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_InstructorProfiles] PRIMARY KEY ([InstructorProfileId]),
                    CONSTRAINT [FK_InstructorProfiles_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([UserId])
                );
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Table may already exist */ }
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.PracticalLessons', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[PracticalLessons] (
                    [PracticalLessonId] INT IDENTITY(1,1) NOT NULL,
                    [CandidateId] INT NOT NULL,
                    [InstructorUserId] INT NOT NULL,
                    [LessonDate] NVARCHAR(20) NOT NULL,
                    [Time] NVARCHAR(10) NOT NULL,
                    [EndTime] NVARCHAR(10) NULL,
                    [Vehicle] NVARCHAR(100) NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    CONSTRAINT [PK_PracticalLessons] PRIMARY KEY ([PracticalLessonId]),
                    CONSTRAINT [FK_PracticalLessons_Candidates] FOREIGN KEY ([CandidateId]) REFERENCES [dbo].[Candidates]([CandidateId]),
                    CONSTRAINT [FK_PracticalLessons_Users] FOREIGN KEY ([InstructorUserId]) REFERENCES [dbo].[Users]([UserId])
                );
            END
            -- Add EndTime column if it doesn't exist (for DBs created before this change)
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'PracticalLessons' AND COLUMN_NAME = 'EndTime')
            BEGIN
                ALTER TABLE [dbo].[PracticalLessons] ADD [EndTime] NVARCHAR(10) NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Table may already exist */ }

    // ── ETestimi tables (candidate accounts + exams) ──
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.CandidateAccounts', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[CandidateAccounts] (
                    [CandidateAccountId] INT IDENTITY(1,1) NOT NULL,
                    [CandidateId] INT NULL,
                    [FirstName] NVARCHAR(100) NULL,
                    [LastName] NVARCHAR(100) NULL,
                    [PhoneNumber] NVARCHAR(50) NOT NULL,
                    [Email] NVARCHAR(100) NULL,
                    [Password] NVARCHAR(200) NOT NULL,
                    [PasswordSalt] NVARCHAR(MAX) NULL,
                    [ValidTo] DATETIME2 NOT NULL,
                    [IsActive] BIT NOT NULL DEFAULT 1,
                    [LastLoginDate] DATETIME2 NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_CandidateAccounts] PRIMARY KEY ([CandidateAccountId]),
                    CONSTRAINT [FK_CandidateAccounts_Candidates] FOREIGN KEY ([CandidateId]) REFERENCES [dbo].[Candidates]([CandidateId])
                );
                CREATE UNIQUE INDEX [IX_CandidateAccounts_CandidateId] ON [dbo].[CandidateAccounts]([CandidateId]) WHERE [CandidateId] IS NOT NULL;
                CREATE UNIQUE INDEX [IX_CandidateAccounts_PhoneNumber] ON [dbo].[CandidateAccounts]([PhoneNumber]);
                CREATE UNIQUE INDEX [IX_CandidateAccounts_Email] ON [dbo].[CandidateAccounts]([Email]) WHERE [Email] IS NOT NULL;
            END

            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CandidateAccounts' AND COLUMN_NAME = 'FirstName')
            BEGIN
                ALTER TABLE [dbo].[CandidateAccounts] ADD [FirstName] NVARCHAR(100) NULL;
            END

            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CandidateAccounts' AND COLUMN_NAME = 'LastName')
            BEGIN
                ALTER TABLE [dbo].[CandidateAccounts] ADD [LastName] NVARCHAR(100) NULL;
            END

            IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CandidateAccounts' AND COLUMN_NAME = 'CandidateId' AND IS_NULLABLE = 'NO')
            BEGIN
                ALTER TABLE [dbo].[CandidateAccounts] ALTER COLUMN [CandidateId] INT NULL;
            END

            IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CandidateAccounts_CandidateId' AND object_id = OBJECT_ID(N'dbo.CandidateAccounts'))
            BEGIN
                DROP INDEX [IX_CandidateAccounts_CandidateId] ON [dbo].[CandidateAccounts];
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CandidateAccounts_CandidateId' AND object_id = OBJECT_ID(N'dbo.CandidateAccounts'))
            BEGIN
                CREATE UNIQUE INDEX [IX_CandidateAccounts_CandidateId] ON [dbo].[CandidateAccounts]([CandidateId]) WHERE [CandidateId] IS NOT NULL;
            END

            IF OBJECT_ID(N'dbo.ExamCategories', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[ExamCategories] (
                    [ExamCategoryId] INT IDENTITY(1,1) NOT NULL,
                    [Code] NVARCHAR(20) NOT NULL,
                    [Title] NVARCHAR(100) NOT NULL,
                    [Description] NVARCHAR(500) NULL,
                    [SortOrder] INT NOT NULL DEFAULT 0,
                    [IsActive] BIT NOT NULL DEFAULT 1,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_ExamCategories] PRIMARY KEY ([ExamCategoryId])
                );
                CREATE UNIQUE INDEX [IX_ExamCategories_Code] ON [dbo].[ExamCategories]([Code]);
            END

            IF OBJECT_ID(N'dbo.Exams', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[Exams] (
                    [ExamId] INT IDENTITY(1,1) NOT NULL,
                    [ExamCategoryId] INT NOT NULL,
                    [Title] NVARCHAR(200) NOT NULL,
                    [Description] NVARCHAR(1000) NULL,
                    [DurationMinutes] INT NOT NULL DEFAULT 45,
                    [PassPercent] INT NOT NULL DEFAULT 85,
                    [SortOrder] INT NOT NULL DEFAULT 0,
                    [IsActive] BIT NOT NULL DEFAULT 1,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_Exams] PRIMARY KEY ([ExamId]),
                    CONSTRAINT [FK_Exams_ExamCategories] FOREIGN KEY ([ExamCategoryId]) REFERENCES [dbo].[ExamCategories]([ExamCategoryId])
                );
            END

            IF OBJECT_ID(N'dbo.CandidateAccountExamCategoryAccesses', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[CandidateAccountExamCategoryAccesses] (
                    [CandidateAccountId] INT NOT NULL,
                    [ExamCategoryId] INT NOT NULL,
                    [IsActive] BIT NOT NULL DEFAULT 1,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_CandidateAccountExamCategoryAccesses] PRIMARY KEY ([CandidateAccountId], [ExamCategoryId]),
                    CONSTRAINT [FK_CandidateAccountExamCategoryAccesses_CandidateAccounts] FOREIGN KEY ([CandidateAccountId]) REFERENCES [dbo].[CandidateAccounts]([CandidateAccountId]),
                    CONSTRAINT [FK_CandidateAccountExamCategoryAccesses_ExamCategories] FOREIGN KEY ([ExamCategoryId]) REFERENCES [dbo].[ExamCategories]([ExamCategoryId])
                );
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CandidateAccountExamCategoryAccesses_ExamCategoryId' AND object_id = OBJECT_ID(N'dbo.CandidateAccountExamCategoryAccesses'))
            BEGIN
                CREATE INDEX [IX_CandidateAccountExamCategoryAccesses_ExamCategoryId]
                ON [dbo].[CandidateAccountExamCategoryAccesses]([ExamCategoryId]);
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CandidateAccountExamCategoryAccesses_CandidateAccountId_IsActive' AND object_id = OBJECT_ID(N'dbo.CandidateAccountExamCategoryAccesses'))
            BEGIN
                CREATE INDEX [IX_CandidateAccountExamCategoryAccesses_CandidateAccountId_IsActive]
                ON [dbo].[CandidateAccountExamCategoryAccesses]([CandidateAccountId], [IsActive]);
            END

            IF OBJECT_ID(N'dbo.ExamQuestions', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[ExamQuestions] (
                    [ExamQuestionId] INT IDENTITY(1,1) NOT NULL,
                    [ExamId] INT NOT NULL,
                    [Text] NVARCHAR(2000) NOT NULL,
                    [ImagePath] NVARCHAR(500) NULL,
                    [SortOrder] INT NOT NULL DEFAULT 0,
                    [IsActive] BIT NOT NULL DEFAULT 1,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_ExamQuestions] PRIMARY KEY ([ExamQuestionId]),
                    CONSTRAINT [FK_ExamQuestions_Exams] FOREIGN KEY ([ExamId]) REFERENCES [dbo].[Exams]([ExamId])
                );
            END

            IF OBJECT_ID(N'dbo.ExamQuestionOptions', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[ExamQuestionOptions] (
                    [ExamQuestionOptionId] INT IDENTITY(1,1) NOT NULL,
                    [ExamQuestionId] INT NOT NULL,
                    [OptionText] NVARCHAR(1000) NOT NULL,
                    [IsCorrect] BIT NOT NULL,
                    [SortOrder] INT NOT NULL DEFAULT 0,
                    [IsActive] BIT NOT NULL DEFAULT 1,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_ExamQuestionOptions] PRIMARY KEY ([ExamQuestionOptionId]),
                    CONSTRAINT [FK_ExamQuestionOptions_ExamQuestions] FOREIGN KEY ([ExamQuestionId]) REFERENCES [dbo].[ExamQuestions]([ExamQuestionId])
                );
            END

            IF OBJECT_ID(N'dbo.ExamSubmissions', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[ExamSubmissions] (
                    [ExamSubmissionId] INT IDENTITY(1,1) NOT NULL,
                    [CandidateAccountId] INT NOT NULL,
                    [ExamId] INT NOT NULL,
                    [ExamCategoryId] INT NOT NULL,
                    [ScorePercent] DECIMAL(5,2) NOT NULL,
                    [IsPassed] BIT NOT NULL,
                    [TotalQuestions] INT NOT NULL,
                    [CorrectAnswers] INT NOT NULL,
                    [DurationSeconds] INT NOT NULL,
                    [SubmittedAt] DATETIME2 NOT NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    CONSTRAINT [PK_ExamSubmissions] PRIMARY KEY ([ExamSubmissionId]),
                    CONSTRAINT [FK_ExamSubmissions_CandidateAccounts] FOREIGN KEY ([CandidateAccountId]) REFERENCES [dbo].[CandidateAccounts]([CandidateAccountId]),
                    CONSTRAINT [FK_ExamSubmissions_Exams] FOREIGN KEY ([ExamId]) REFERENCES [dbo].[Exams]([ExamId]),
                    CONSTRAINT [FK_ExamSubmissions_ExamCategories] FOREIGN KEY ([ExamCategoryId]) REFERENCES [dbo].[ExamCategories]([ExamCategoryId])
                );
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExamSubmissions_CandidateAccountId_SubmittedAt' AND object_id = OBJECT_ID(N'dbo.ExamSubmissions'))
            BEGIN
                CREATE INDEX [IX_ExamSubmissions_CandidateAccountId_SubmittedAt]
                ON [dbo].[ExamSubmissions]([CandidateAccountId], [SubmittedAt]);
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExamSubmissions_CandidateAccountId_ExamCategoryId' AND object_id = OBJECT_ID(N'dbo.ExamSubmissions'))
            BEGIN
                CREATE INDEX [IX_ExamSubmissions_CandidateAccountId_ExamCategoryId]
                ON [dbo].[ExamSubmissions]([CandidateAccountId], [ExamCategoryId]);
            END

            IF NOT EXISTS (SELECT 1 FROM [dbo].[ExamCategories])
            BEGIN
                INSERT INTO [dbo].[ExamCategories] ([Code],[Title],[Description],[SortOrder],[IsActive],[AddedBy],[DateAdded],[IsMigrationData])
                VALUES
                (N'A', N'Kategoria A', N'Motoçikleta dhe mjete të lehta me dy rrota', 1, 1, 1, GETUTCDATE(), 1),
                (N'B', N'Kategoria B', N'Automjete për pasagjerë dhe transport personal', 2, 1, 1, GETUTCDATE(), 1),
                (N'C', N'Kategoria C', N'Kamionë dhe automjete të rënda për mallra', 3, 1, 1, GETUTCDATE(), 1),
                (N'D', N'Kategoria D', N'Autobusë dhe automjete për transport pasagjerësh', 4, 1, 1, GETUTCDATE(), 1);
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Tables may already exist */ }

    // Ensure account-category access mapping table exists even if the larger ETestimi batch failed.
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.CandidateAccountExamCategoryAccesses', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[CandidateAccountExamCategoryAccesses] (
                    [CandidateAccountId] INT NOT NULL,
                    [ExamCategoryId] INT NOT NULL,
                    [IsActive] BIT NOT NULL DEFAULT 1,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_CandidateAccountExamCategoryAccesses] PRIMARY KEY ([CandidateAccountId], [ExamCategoryId]),
                    CONSTRAINT [FK_CandidateAccountExamCategoryAccesses_CandidateAccounts] FOREIGN KEY ([CandidateAccountId]) REFERENCES [dbo].[CandidateAccounts]([CandidateAccountId]),
                    CONSTRAINT [FK_CandidateAccountExamCategoryAccesses_ExamCategories] FOREIGN KEY ([ExamCategoryId]) REFERENCES [dbo].[ExamCategories]([ExamCategoryId])
                );
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CandidateAccountExamCategoryAccesses_ExamCategoryId' AND object_id = OBJECT_ID(N'dbo.CandidateAccountExamCategoryAccesses'))
            BEGIN
                CREATE INDEX [IX_CandidateAccountExamCategoryAccesses_ExamCategoryId]
                ON [dbo].[CandidateAccountExamCategoryAccesses]([ExamCategoryId]);
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CandidateAccountExamCategoryAccesses_CandidateAccountId_IsActive' AND object_id = OBJECT_ID(N'dbo.CandidateAccountExamCategoryAccesses'))
            BEGIN
                CREATE INDEX [IX_CandidateAccountExamCategoryAccesses_CandidateAccountId_IsActive]
                ON [dbo].[CandidateAccountExamCategoryAccesses]([CandidateAccountId], [IsActive]);
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Table/indexes may already exist, or DB user may not have DDL rights */ }

    // ── Vehicle tables ──
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.Vehicles', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[Vehicles] (
                    [VehicleId] INT IDENTITY(1,1) NOT NULL,
                    [PlateNumber] NVARCHAR(20) NOT NULL,
                    [ChassisNumber] NVARCHAR(50) NULL,
                    [Color] NVARCHAR(30) NULL,
                    [Type] NVARCHAR(50) NULL,
                    [Brand] NVARCHAR(50) NULL,
                    [Transmission] NVARCHAR(20) NULL,
                    [RegistrationDate] NVARCHAR(20) NULL,
                    [SixMonthDate] NVARCHAR(20) NULL,
                    [ExpiryDate] NVARCHAR(20) NULL,
                    [CertificateNumber] NVARCHAR(50) NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [IsActive] BIT NOT NULL DEFAULT 1,
                    [IsMigrationData] BIT NOT NULL DEFAULT 0,
                    [LastUpdatedDate] DATETIME2 NULL,
                    [LastUpdatedBy] INT NULL,
                    CONSTRAINT [PK_Vehicles] PRIMARY KEY ([VehicleId])
                );
            END
            -- Add IsActive column if missing (for existing DBs)
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Vehicles' AND COLUMN_NAME = 'IsActive')
            BEGIN
                ALTER TABLE [dbo].[Vehicles] ADD [IsActive] BIT NOT NULL DEFAULT 1;
            END
            -- Add SixMonthDate column if missing (Koha e 6 mujorit = RegistrationDate + 6 months)
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Vehicles' AND COLUMN_NAME = 'SixMonthDate')
            BEGIN
                ALTER TABLE [dbo].[Vehicles] ADD [SixMonthDate] NVARCHAR(20) NULL;
            END
            -- Add Transmission column if missing (Manual / Automatic)
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Vehicles' AND COLUMN_NAME = 'Transmission')
            BEGIN
                ALTER TABLE [dbo].[Vehicles] ADD [Transmission] NVARCHAR(20) NULL;
            END

            IF OBJECT_ID(N'dbo.VehicleFuels', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[VehicleFuels] (
                    [VehicleFuelId] INT IDENTITY(1,1) NOT NULL,
                    [FillDate] NVARCHAR(20) NOT NULL,
                    [VehicleId] INT NOT NULL,
                    [FuelAmount] DECIMAL(18,2) NOT NULL,
                    [FuelType] NVARCHAR(20) NOT NULL,
                    [StaffUserId] INT NOT NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    CONSTRAINT [PK_VehicleFuels] PRIMARY KEY ([VehicleFuelId]),
                    CONSTRAINT [FK_VehicleFuels_Vehicles] FOREIGN KEY ([VehicleId]) REFERENCES [dbo].[Vehicles]([VehicleId]),
                    CONSTRAINT [FK_VehicleFuels_Users] FOREIGN KEY ([StaffUserId]) REFERENCES [dbo].[Users]([UserId])
                );
            END

            IF OBJECT_ID(N'dbo.VehicleServices', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[VehicleServices] (
                    [VehicleServiceId] INT IDENTITY(1,1) NOT NULL,
                    [VehicleId] INT NOT NULL,
                    [ServiceCompany] NVARCHAR(200) NULL,
                    [ServiceDate] NVARCHAR(20) NULL,
                    [Cost] DECIMAL(18,2) NULL,
                    [Description] NVARCHAR(1000) NULL,
                    [StaffUserId] INT NULL,
                    [DailyReportEntryId] INT NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    CONSTRAINT [PK_VehicleServices] PRIMARY KEY ([VehicleServiceId]),
                    CONSTRAINT [FK_VehicleServices_Vehicles] FOREIGN KEY ([VehicleId]) REFERENCES [dbo].[Vehicles]([VehicleId])
                );
            END
            ELSE
            BEGIN
                IF COL_LENGTH('dbo.VehicleServices', 'ServiceCompany') IS NULL
                    ALTER TABLE [dbo].[VehicleServices] ADD [ServiceCompany] NVARCHAR(200) NULL;
                IF COL_LENGTH('dbo.VehicleServices', 'StaffUserId') IS NULL
                    ALTER TABLE [dbo].[VehicleServices] ADD [StaffUserId] INT NULL;
                IF COL_LENGTH('dbo.VehicleServices', 'DailyReportEntryId') IS NULL
                    ALTER TABLE [dbo].[VehicleServices] ADD [DailyReportEntryId] INT NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Tables may already exist */ }

    // ── Backfill Vehicles.SixMonthDate for existing rows (RegistrationDate + 6 months). ──
    // Runs as its own batch so the column (added above) is already committed. Only rows
    // that have a parseable dd.MM.yyyy RegistrationDate and no SixMonthDate yet are touched,
    // so no other existing data is modified. DATEADD(MONTH,...) uses calendar-month math,
    // matching the server-side ComputeSixMonthDate helper.
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF COL_LENGTH('dbo.Vehicles', 'SixMonthDate') IS NOT NULL
            BEGIN
                UPDATE [dbo].[Vehicles]
                SET [SixMonthDate] = FORMAT(DATEADD(MONTH, 6, TRY_CONVERT(date, [RegistrationDate], 104)), 'dd.MM.yyyy')
                WHERE ([SixMonthDate] IS NULL OR [SixMonthDate] = N'')
                  AND [RegistrationDate] IS NOT NULL
                  AND TRY_CONVERT(date, [RegistrationDate], 104) IS NOT NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Backfill is best-effort; server-side helper keeps values correct going forward */ }

    // ── Driving Sessions table ──
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.DrivingSessions', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[DrivingSessions] (
                    [DrivingSessionId] INT IDENTITY(1,1) NOT NULL,
                    [CandidateId] INT NULL,
                    [ManualCandidateName] NVARCHAR(200) NULL,
                    [VehicleId] INT NOT NULL,
                    [InstructorUserId] INT NULL,
                    [DrivingDate] NVARCHAR(20) NULL,
                    [DrivingTime] NVARCHAR(10) NULL,
                    [PaymentAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
                    [PaymentDate] NVARCHAR(20) NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    [Status] NVARCHAR(20) NULL,
                    [Examiner] NVARCHAR(100) NULL,
                    CONSTRAINT [PK_DrivingSessions] PRIMARY KEY ([DrivingSessionId]),
                    CONSTRAINT [FK_DrivingSessions_Candidates] FOREIGN KEY ([CandidateId]) REFERENCES [dbo].[Candidates]([CandidateId]),
                    CONSTRAINT [FK_DrivingSessions_Vehicles] FOREIGN KEY ([VehicleId]) REFERENCES [dbo].[Vehicles]([VehicleId])
                );
            END
            -- Add Status and Examiner columns if missing (for existing DBs)
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DrivingSessions' AND COLUMN_NAME = 'Status')
            BEGIN
                ALTER TABLE [dbo].[DrivingSessions] ADD [Status] NVARCHAR(20) NULL;
            END
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DrivingSessions' AND COLUMN_NAME = 'Examiner')
            BEGIN
                ALTER TABLE [dbo].[DrivingSessions] ADD [Examiner] NVARCHAR(100) NULL;
            END
            -- Make CandidateId nullable for manual-entry candidates
            IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DrivingSessions' AND COLUMN_NAME = 'CandidateId' AND IS_NULLABLE = 'NO')
            BEGIN
                ALTER TABLE [dbo].[DrivingSessions] DROP CONSTRAINT IF EXISTS [FK_DrivingSessions_Candidates];
                ALTER TABLE [dbo].[DrivingSessions] ALTER COLUMN [CandidateId] INT NULL;
                ALTER TABLE [dbo].[DrivingSessions] ADD CONSTRAINT [FK_DrivingSessions_Candidates] FOREIGN KEY ([CandidateId]) REFERENCES [dbo].[Candidates]([CandidateId]);
            END
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DrivingSessions' AND COLUMN_NAME = 'ManualCandidateName')
            BEGIN
                ALTER TABLE [dbo].[DrivingSessions] ADD [ManualCandidateName] NVARCHAR(200) NULL;
            END
            -- Make DrivingDate and DrivingTime nullable for waiting-list entries
            IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DrivingSessions' AND COLUMN_NAME = 'DrivingDate' AND IS_NULLABLE = 'NO')
            BEGIN
                ALTER TABLE [dbo].[DrivingSessions] ALTER COLUMN [DrivingDate] NVARCHAR(20) NULL;
            END
            IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DrivingSessions' AND COLUMN_NAME = 'DrivingTime' AND IS_NULLABLE = 'NO')
            BEGIN
                ALTER TABLE [dbo].[DrivingSessions] ALTER COLUMN [DrivingTime] NVARCHAR(10) NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Table may already exist */ }

    // ── Schedule Events table ──
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.ScheduleEvents', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[ScheduleEvents] (
                    [ScheduleEventId] INT IDENTITY(1,1) NOT NULL,
                    [EventDate] NVARCHAR(20) NOT NULL,
                    [StartTime] NVARCHAR(10) NOT NULL,
                    [EndTime] NVARCHAR(10) NOT NULL,
                    [InstructorUserId] INT NOT NULL,
                    [CandidateId] INT NOT NULL,
                    [VehicleId] INT NOT NULL,
                    [Notes] NVARCHAR(500) NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    CONSTRAINT [PK_ScheduleEvents] PRIMARY KEY ([ScheduleEventId]),
                    CONSTRAINT [FK_ScheduleEvents_Candidates] FOREIGN KEY ([CandidateId]) REFERENCES [dbo].[Candidates]([CandidateId]),
                    CONSTRAINT [FK_ScheduleEvents_Vehicles] FOREIGN KEY ([VehicleId]) REFERENCES [dbo].[Vehicles]([VehicleId])
                );
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Table may already exist */ }

    // ── Daily Report tables ──
    try
    {
        _ = db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.DailyReportEntries', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[DailyReportEntries] (
                    [DailyReportEntryId] INT IDENTITY(1,1) NOT NULL,
                    [EntryDate] NVARCHAR(20) NOT NULL,
                    [EntryType] NVARCHAR(20) NOT NULL,
                    [SerialNumber] INT NOT NULL,
                    [FullName] NVARCHAR(200) NOT NULL,
                    [Amount] DECIMAL(18,2) NOT NULL,
                    [Description] NVARCHAR(500) NOT NULL,
                    [SourceType] NVARCHAR(50) NULL,
                    [SourceId] INT NULL,
                    [ReversalOfEntryId] INT NULL,
                    [AddedBy] INT NOT NULL,
                    [DateAdded] DATETIME2 NOT NULL,
                    CONSTRAINT [PK_DailyReportEntries] PRIMARY KEY ([DailyReportEntryId])
                );
            END

            IF OBJECT_ID(N'dbo.DailyReportStatuses', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[DailyReportStatuses] (
                    [DailyReportStatusId] INT IDENTITY(1,1) NOT NULL,
                    [ReportDate] NVARCHAR(20) NOT NULL,
                    [Status] NVARCHAR(10) NOT NULL DEFAULT 'Open',
                    [ClosedBy] INT NULL,
                    [ClosedAt] DATETIME2 NULL,
                    CONSTRAINT [PK_DailyReportStatuses] PRIMARY KEY ([DailyReportStatusId])
                );
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* Tables may already exist */ }

    // ── SiteSettings table ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.SiteSettings', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[SiteSettings] (
                    [SiteSettingsId]              INT            IDENTITY(1,1) NOT NULL,
                    [SiteTitle]                   NVARCHAR(100)  NULL,
                    [WelComeMessage]              NVARCHAR(250)  NULL,
                    [CopyRightText]               NVARCHAR(350)  NULL,
                    [LogoPath]                    NVARCHAR(500)  NULL,
                    [FaviconPath]                 NVARCHAR(500)  NULL,
                    [AppBarColor]                 NVARCHAR(200)  NULL,
                    [HeaderColor]                 NVARCHAR(50)   NULL,
                    [FooterColor]                 NVARCHAR(200)  NULL,
                    [BodyColor]                   NVARCHAR(200)  NULL,
                    [AllowWelcomeEmail]           BIT            NOT NULL DEFAULT 1,
                    [AllowFaq]                    BIT            NOT NULL DEFAULT 1,
                    [AllowRightClick]             BIT            NOT NULL DEFAULT 1,
                    [ClientUrl]                   NVARCHAR(200)  NULL,
                    [DefaultEmail]                NVARCHAR(200)  NULL,
                    [DisplayName]                 NVARCHAR(200)  NULL,
                    [Password]                    NVARCHAR(200)  NULL,
                    [Host]                        NVARCHAR(100)  NULL,
                    [Port]                        INT            NOT NULL DEFAULT 0,
                    [Version]                     INT            NOT NULL DEFAULT 1,
                    [HomeHeader1]                 NVARCHAR(MAX)  NULL,
                    [HomeDetail1]                 NVARCHAR(MAX)  NULL,
                    [HomePicture]                 NVARCHAR(500)  NULL,
                    [HomeHeader2]                 NVARCHAR(MAX)  NULL,
                    [HomeDetail2]                 NVARCHAR(MAX)  NULL,
                    [HomeBox1Header]              NVARCHAR(MAX)  NULL,
                    [HomeBox1Detail]              NVARCHAR(MAX)  NULL,
                    [HomeBox2Header]              NVARCHAR(MAX)  NULL,
                    [HomeBox2Detail]              NVARCHAR(MAX)  NULL,
                    [HomeBox3Header]              NVARCHAR(MAX)  NULL,
                    [HomeBox3Detail]              NVARCHAR(MAX)  NULL,
                    [HomeBox4Header]              NVARCHAR(MAX)  NULL,
                    [HomeBox4Detail]              NVARCHAR(MAX)  NULL,
                    [Feature1Header]              NVARCHAR(MAX)  NULL,
                    [Feature1Detail]              NVARCHAR(MAX)  NULL,
                    [Feature1Picture]             NVARCHAR(500)  NULL,
                    [Feature2Header]              NVARCHAR(MAX)  NULL,
                    [Feature2Detail]              NVARCHAR(MAX)  NULL,
                    [Feature2Picture]             NVARCHAR(500)  NULL,
                    [Feature3Header]              NVARCHAR(MAX)  NULL,
                    [Feature3Detail]              NVARCHAR(MAX)  NULL,
                    [Feature3Picture]             NVARCHAR(500)  NULL,
                    [Feature4Header]              NVARCHAR(MAX)  NULL,
                    [Feature4Detail]              NVARCHAR(MAX)  NULL,
                    [Feature4Picture]             NVARCHAR(500)  NULL,
                    [RegistrationText]            NVARCHAR(MAX)  NULL,
                    [ContactUsText]               NVARCHAR(MAX)  NULL,
                    [ContactUsTelephone]          NVARCHAR(MAX)  NULL,
                    [ContactUsEmail]              NVARCHAR(MAX)  NULL,
                    [FooterText]                  NVARCHAR(MAX)  NULL,
                    [FooterFacebook]              NVARCHAR(MAX)  NULL,
                    [FooterTwitter]               NVARCHAR(MAX)  NULL,
                    [FooterLinkedin]              NVARCHAR(MAX)  NULL,
                    [FooterInstagram]             NVARCHAR(MAX)  NULL,
                    [ForgetPasswordEmailSubject]  NVARCHAR(MAX)  NULL,
                    [ForgetPasswordEmailHeader]   NVARCHAR(MAX)  NULL,
                    [ForgetPasswordEmailBody]     NVARCHAR(MAX)  NULL,
                    [WelcomeEmailSubject]         NVARCHAR(MAX)  NULL,
                    [WelcomeEmailHeader]          NVARCHAR(MAX)  NULL,
                    [WelcomeEmailBody]            NVARCHAR(MAX)  NULL,
                    [IsActive]                    BIT            NOT NULL DEFAULT 1,
                    [IsMigrationData]             BIT            NOT NULL DEFAULT 0,
                    [AddedBy]                     INT            NOT NULL DEFAULT 1,
                    [DateAdded]                   DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
                    [LastUpdatedDate]             DATETIME2      NULL,
                    [LastUpdatedBy]               INT            NULL,
                    CONSTRAINT [PK_SiteSettings] PRIMARY KEY ([SiteSettingsId])
                );
            END
            -- Seed one default row if the table is empty
            IF NOT EXISTS (SELECT 1 FROM [dbo].[SiteSettings])
            BEGIN
                INSERT INTO [dbo].[SiteSettings]
                    ([SiteTitle],[WelComeMessage],[CopyRightText],[LogoPath],[FaviconPath],
                     [AppBarColor],[HeaderColor],[FooterColor],[BodyColor],
                     [AllowWelcomeEmail],[AllowFaq],[AllowRightClick],
                     [ClientUrl],[DefaultEmail],[DisplayName],[Password],[Host],[Port],[Version],
                     [IsActive],[IsMigrationData],[AddedBy],[DateAdded])
                VALUES
                    (N'Autoshkolla',N'Welcome to Autoshkolla',N'© 2026 Autoshkolla Linda',N'',N'',
                     N'#455a64',N'#455a64',N'#455a64',N'#f5f5f5',
                     1,1,1,
                     N'https://dmsautoshkollalinda.com',N'',N'Autoshkolla',N'',N'',587,1,
                     1,0,1,GETUTCDATE());
            END
        ").GetAwaiter().GetResult();
    }
    catch (Exception) { /* SiteSettings setup - logged by EF */ }

    // ── AdditionalLessons table ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.AdditionalLessons', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[AdditionalLessons] (
                    [AdditionalLessonId] INT IDENTITY(1,1) NOT NULL,
                    [FirstName]          NVARCHAR(100) NOT NULL,
                    [LastName]           NVARCHAR(100) NOT NULL,
                    [PersonalNumber]     NVARCHAR(20)  NULL,
                    [ContactNumber]      NVARCHAR(50)  NOT NULL,
                    [CategoryId]         INT           NOT NULL,
                    [InstructorId]       INT           NULL,
                    [VehicleType]        NVARCHAR(20)  NULL,
                    [PaymentMethod]      NVARCHAR(20)  NULL,
                    [PracticalHours]     INT           NULL,
                    [ServicePayment]     DECIMAL(18,2) NOT NULL DEFAULT 0,
                    [AdditionalNotes]    NVARCHAR(MAX) NULL,
                    [AddedBy]            INT           NOT NULL,
                    [DateAdded]          DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
                    [LastUpdatedBy]      INT           NULL,
                    [LastUpdatedDate]    DATETIME2     NULL,
                    CONSTRAINT [PK_AdditionalLessons] PRIMARY KEY ([AdditionalLessonId])
                );
            END
        ").GetAwaiter().GetResult();
    }
    catch (Exception) { /* AdditionalLessons setup */ }

    // ── AdditionalLessonInstallments table ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.AdditionalLessonInstallments', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[AdditionalLessonInstallments] (
                    [InstallmentId]        INT IDENTITY(1,1) NOT NULL,
                    [AdditionalLessonId]   INT           NOT NULL,
                    [InstallmentNumber]    INT           NOT NULL,
                    [Amount]               INT           NOT NULL,
                    [InstallmentDate]      NVARCHAR(20)  NULL,
                    [AddedBy]              INT           NOT NULL,
                    [DateAdded]            DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
                    CONSTRAINT [PK_AdditionalLessonInstallments] PRIMARY KEY ([InstallmentId])
                );
            END
        ").GetAwaiter().GetResult();
    }
    catch (Exception) { /* AdditionalLessonInstallments setup */ }

    // ── Add AdditionalLessonId column to PracticalLessons & make CandidateId nullable ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            IF COL_LENGTH('dbo.PracticalLessons', 'AdditionalLessonId') IS NULL
            BEGIN
                ALTER TABLE [dbo].[PracticalLessons] ADD [AdditionalLessonId] INT NULL;
            END
            IF EXISTS (
                SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = 'PracticalLessons' AND COLUMN_NAME = 'CandidateId'
                AND IS_NULLABLE = 'NO'
            )
            BEGIN
                ALTER TABLE [dbo].[PracticalLessons] ALTER COLUMN [CandidateId] INT NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch (Exception) { /* PracticalLessons migration */ }

    // ── Add Status, CancellationReason, CancelledDate columns to PracticalLessons ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            IF COL_LENGTH('dbo.PracticalLessons', 'Status') IS NULL
            BEGIN
                ALTER TABLE [dbo].[PracticalLessons] ADD [Status] NVARCHAR(20) NULL;
            END
            IF COL_LENGTH('dbo.PracticalLessons', 'CancellationReason') IS NULL
            BEGIN
                ALTER TABLE [dbo].[PracticalLessons] ADD [CancellationReason] NVARCHAR(500) NULL;
            END
            IF COL_LENGTH('dbo.PracticalLessons', 'CancelledDate') IS NULL
            BEGIN
                ALTER TABLE [dbo].[PracticalLessons] ADD [CancelledDate] DATETIME2 NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch (Exception) { /* PracticalLessons cancellation columns */ }

    // ── Add Status column to ScheduleEvents ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            IF COL_LENGTH('dbo.ScheduleEvents', 'Status') IS NULL
            BEGIN
                ALTER TABLE [dbo].[ScheduleEvents] ADD [Status] NVARCHAR(20) NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch (Exception) { /* ScheduleEvents Status column */ }

    // ── Add AdditionalLessonId column to ScheduleEvents & make CandidateId nullable ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            IF COL_LENGTH('dbo.ScheduleEvents', 'AdditionalLessonId') IS NULL
            BEGIN
                ALTER TABLE [dbo].[ScheduleEvents] ADD [AdditionalLessonId] INT NULL;
            END
            IF EXISTS (
                SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = 'ScheduleEvents' AND COLUMN_NAME = 'CandidateId'
                AND IS_NULLABLE = 'NO'
            )
            BEGIN
                ALTER TABLE [dbo].[ScheduleEvents] ALTER COLUMN [CandidateId] INT NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch (Exception) { /* ScheduleEvents migration */ }

    // ── Add LinkedCandidateId column to AdditionalLessons ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            IF COL_LENGTH('dbo.AdditionalLessons', 'LinkedCandidateId') IS NULL
            BEGIN
                ALTER TABLE [dbo].[AdditionalLessons] ADD [LinkedCandidateId] INT NULL;
            END
        ").GetAwaiter().GetResult();
    }
    catch (Exception) { /* LinkedCandidateId migration */ }

    // ── Fix SiteSettings copyright + title for existing rows ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'dbo.SiteSettings', N'U') IS NOT NULL
            BEGIN
                UPDATE [dbo].[SiteSettings]
                SET [CopyRightText] = N'© 2026 Autoshkolla Linda',
                    [SiteTitle] = N'Autoshkolla'
                WHERE [CopyRightText] IS NULL
                   OR [CopyRightText] LIKE N'%Vue Admin%'
                   OR [CopyRightText] LIKE N'%2024%';
            END
        ").GetAwaiter().GetResult();
    }
    catch { /* ignore if table doesn't exist yet */ }

    // ── SuperAdmin role + assign admin@vueadmin.com ──
    try
    {
        db.Database.ExecuteSqlRawAsync(@"
            -- Create SuperAdmin role if it doesn't exist
            IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [RoleName] = N'SuperAdmin')
            BEGIN
                INSERT INTO [dbo].[UserRole] ([RoleName], [RoleDesc], [MenuGroupId], [IsActive], [AddedBy], [DateAdded], [IsMigrationData])
                VALUES (N'SuperAdmin', N'Full system access', 1, 1, 1, GETDATE(), 0);
            END
        ").GetAwaiter().GetResult();

        db.Database.ExecuteSqlRawAsync(@"
            -- Assign admin@vueadmin.com to SuperAdmin role
            DECLARE @saRoleId INT;
            SELECT @saRoleId = [UserRoleId] FROM [dbo].[UserRole] WHERE [RoleName] = N'SuperAdmin';
            IF @saRoleId IS NOT NULL
            BEGIN
                UPDATE [dbo].[Users]
                SET [UserRoleId] = @saRoleId,
                    [FullName] = N'John Doe'
                WHERE [Email] = N'admin@vueadmin.com';
            END
        ").GetAwaiter().GetResult();
    }
    catch (Exception) { /* SuperAdmin setup - logged by EF */ }
}

// ── Middleware pipeline (order matters!) ──

// 0) Handle CORS preflight (OPTIONS) as early as possible so IIS modules,
//    auth middleware, or routing can never block it.
var corsOriginSet = new HashSet<string>(allowedOrigins, StringComparer.OrdinalIgnoreCase);
app.Use(async (context, next) =>
{
    if (context.Request.Method == HttpMethods.Options)
    {
        var origin = context.Request.Headers.Origin.ToString();
        if (corsOriginSet.Contains(origin))
        {
            context.Response.StatusCode = StatusCodes.Status204NoContent;
            context.Response.Headers.Append("Access-Control-Allow-Origin", origin);
            context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, PATCH, DELETE, OPTIONS");
            context.Response.Headers.Append("Access-Control-Allow-Headers", "Content-Type, Authorization");
            context.Response.Headers.Append("Access-Control-Max-Age", "86400");
            return;
        }
    }
    await next();
});

// 1) Routing
app.UseRouting();

// 2) CORS — adds Access-Control-Allow-Origin to non-preflight responses
app.UseCors(AllowSpecificOrigins);

// 3) Static files
app.UseStaticFiles();

var resourcesPath = Path.Combine(app.Environment.ContentRootPath, "Resources");
if (!Directory.Exists(resourcesPath))
    Directory.CreateDirectory(resourcesPath);
app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(resourcesPath),
    RequestPath = new PathString("/Resources")
});

var filesPath = Path.Combine(app.Environment.ContentRootPath, "files");
if (!Directory.Exists(filesPath))
    Directory.CreateDirectory(filesPath);
app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(filesPath),
    RequestPath = new PathString("/files")
});

// 4) Auth
app.UseAuthentication();
app.UseAuthorization();

// 5) Controllers
app.MapControllers();

// 6) Protect Swagger with Basic Auth in Production
if (!app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            var authHeader = context.Request.Headers.Authorization.ToString();

            if (string.IsNullOrWhiteSpace(authHeader) ||
                !authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger\"";
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            try
            {
                var encoded = authHeader["Basic ".Length..].Trim();
                var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
                var parts = decoded.Split(':', 2);

                var user = parts.Length > 0 ? parts[0] : "";
                var pass = parts.Length > 1 ? parts[1] : "";

                var swaggerUser = builder.Configuration["Swagger:Username"] ?? "admin";
                var swaggerPass = builder.Configuration["Swagger:Password"] ?? "ChangeThisPassword!";
                if (user != swaggerUser || pass != swaggerPass)
                {
                    context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger\"";
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }
            }
            catch
            {
                context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger\"";
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }
        }

        await next();
    });
}

// 7) Swagger (always registered so it works on the server too)
app.UseSwagger();
app.UseSwaggerUI(options => {
    options.SwaggerEndpoint("/swagger/v2/swagger.json", "API v2");
    options.RoutePrefix=string.Empty;
});

app.Run();
