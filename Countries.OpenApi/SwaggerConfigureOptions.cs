using Countries.OpenApi.Filters;
using Countries.OpenApi.Models;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Countries.OpenApi
{
    public class SwaggerConfigureOptions : IConfigureOptions<SwaggerGenOptions>
    {
        private readonly IApiVersionDescriptionProvider _provider;
        private static ApiInfo _openApiInfo;


        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigureSwaggerOptions"/> class.
        /// </summary>
        /// <param name="provider">The <see cref="IApiVersionDescriptionProvider">provider</see> used to generate Swagger documents.</param>
        /// <param name="configOptions"></param>
        public SwaggerConfigureOptions(IApiVersionDescriptionProvider provider, IOptions<ApiInfo> configOptions)
        {
            _provider = provider;
            _openApiInfo = configOptions.Value;
        }


        /// <inheritdoc />
        public void Configure(SwaggerGenOptions options)
        {
            //options.ExampleFilters();
            options.OperationFilter<SwaggerDefaultsFilter>();
            options.OperationFilter<RequiredRequestHeaders>();


            foreach (ApiVersionDescription description in _provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
            }


            XmlCommentsFiles.ForEach(file => options.IncludeXmlComments(file, includeControllerXmlComments: true));


            options.CustomSchemaIds(s =>
            {
                //This is here to match the UMB Canonical model pattern. Some models should belong to Model namespace and some belong to Interface namespace. This makes it "easy" to get the swagger document created to match that convention.
                //The model that needs to belong to the Interface namespace will need to end with ".Interface" so that the auto-generated swagger document creates the model correctly.
                if (s.Namespace.EndsWith(".Interface"))
                {
                    return $"Interface.{s.Name}";
                }
                return $"Model.{s.FullName}";
            });


            options.SchemaFilter<NamespaceSchemaFilter>();


        }


        private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
        {
            OpenApiInfo openApiInfo = new OpenApiInfo()
            {
                Title = _openApiInfo.Title,
                Version = description.ApiVersion.ToString(),
                Description = _openApiInfo.Description,
                TermsOfService = new Uri(_openApiInfo.TermsOfService),
                Contact = new OpenApiContact
                {
                    Name = _openApiInfo.Contact.Name,
                    Email = _openApiInfo.Contact.Email,
                    Url = new Uri(_openApiInfo.Contact.Url),
                },
                License = new OpenApiLicense
                {
                    Name = _openApiInfo.License.Name,
                    Url = new Uri(_openApiInfo.License.Url),
                }
            };


            if (description.IsDeprecated) openApiInfo.Description += " This API version has been deprecated.";


            return openApiInfo;
        }


        private static List<string> XmlCommentsFiles => Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.TopDirectoryOnly).ToList();
    }
}
