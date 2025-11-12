using Countries.OpenApi.Models;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Countries.OpenApi.Filters
{
    public class NamespaceSchemaFilter : ISchemaFilter
    {
        private static SwaggerSchema _schemas;

        
        public NamespaceSchemaFilter(IOptions<SwaggerSchema> options)
        {
            _schemas = options.Value;
        }


        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (schema is null)
            {
                throw new ArgumentNullException(nameof(schema));
            }


            if (context is null)
            {
                throw new ArgumentNullException(nameof(context));
            }


            schema.Title = $"{(_schemas.Interfaces.Contains(context.Type.Name) ? "Interface" : "Model")}.{context.Type.Name}";
        }

       
    }
}
