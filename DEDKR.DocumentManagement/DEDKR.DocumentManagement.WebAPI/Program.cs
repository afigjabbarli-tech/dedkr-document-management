using DEDKR.DocumentManagement.WebAPI.Extensions;
using DEDKR.DocumentManagement.WebAPI.Options.File;
using DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Implementations;
using DEDKR.DocumentManagement.WebAPI.SpecialFields;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

namespace DEDKR.DocumentManagement.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configuration files
            builder.Configuration.AddJsonFile(
                "Configurations/File/file_categories.json",
                optional: false,
                reloadOnChange: true);

            builder.Services
                .AddOptions<FileCategoryOptions>()
                .Bind(builder.Configuration)
                .Validate(
                    options => options.FileCategories.Count > 0,
                    "File categories configuration is empty.")
                .ValidateOnStart();

            // File storage options
            builder.Services.Configure<FileStorageOptions>(
                builder.Configuration.GetSection(
                    FileStorageOptions.SectionName));

            builder.Services
                .AddOptions<FileCategoryOptions>()
                .Bind(builder.Configuration)
                .Validate(
                    options => options.FileCategories.Count > 0,
                    "File categories configuration is empty.")
                .ValidateOnStart();

            // File storage options
            builder.Services.Configure<FileStorageOptions>(
                builder.Configuration.GetSection(
                    FileStorageOptions.SectionName));

            // File storage service
            builder.Services.AddScoped<
                IFileStorageService,
                LocalFileStorageService>();

            // File type resolver registration
            builder.Services.AddScoped<
                IFileTypeResolver,
                FileTypeResolver>();

            // Controllers
            builder.Services.AddControllers();

            // Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Database
            builder.Services.AddDatabase();

            builder.Services.AddCorsServices(builder.Configuration);

            builder.Services.AddScoped<SpecialFieldStore>();
            builder.Services.AddScoped<SpecialFieldService>();

            builder.Services.AddCorsServices(builder.Configuration);

            // Repositories
            builder.Services.AddRepositories();

            builder.Services.AddMappings();

            // Application Services
            builder.Services.AddApplicationServices();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            if(app.Environment.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseDeveloperExceptionPage();
            }

            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();
            app.UseDeveloperExceptionPage();

            // Public file storage configuration
            var fileStorageOptions = app.Services
                .GetRequiredService<IOptions<FileStorageOptions>>()
                .Value;

            string rootDirectoryName =
                fileStorageOptions.RootDirectoryName;

            if (string.IsNullOrWhiteSpace(rootDirectoryName) ||
                rootDirectoryName.Any(c =>
                    !(char.IsAsciiLetterOrDigit(c) ||
                      c is '-' or '_')))
            {
                throw new InvalidOperationException(
                    "Invalid file storage root directory name!");
            }

            string webRootPath = app.Environment.WebRootPath
                ?? Path.Combine(
                    app.Environment.ContentRootPath,
                    "wwwroot");

            string storageRootPath = Path.Combine(
                webRootPath,
                rootDirectoryName);

            Directory.CreateDirectory(storageRootPath);

            if ((File.GetAttributes(storageRootPath) &
                 FileAttributes.ReparsePoint) != 0)
            {
                throw new InvalidOperationException(
                    "Storage directory cannot be a symbolic link!");
            }

            var fileProvider = new PhysicalFileProvider(
                storageRootPath);

            app.Lifetime.ApplicationStopped.Register(
                fileProvider.Dispose);

            // Public static files
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = fileProvider,
                RequestPath = $"/{rootDirectoryName}",
                ServeUnknownFileTypes = false,

                OnPrepareResponse = context =>
                {
                    context.Context.Response.Headers[
                        "X-Content-Type-Options"] = "nosniff";
                }
            });

            app.UseCors(CorsExtensions.CorsPolicyName);

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}