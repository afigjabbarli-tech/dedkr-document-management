using DEDKR.DocumentManagement.WebAPI.Extensions;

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

            // File category options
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

            builder.Services.AddControllers();

            // Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Database
            builder.Services.AddDatabase();

            // Repositories
            builder.Services.AddRepositories();

            // AutoMapper
            builder.Services.AddMappings();

            // Application Services
            builder.Services.AddApplicationServices();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
