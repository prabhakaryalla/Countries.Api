using System.Net;

namespace Countries.Contracts.Domains
{
    public class HttpStatus
    {
        public HttpStatus(HttpStatusCode httpStatusCode)
        {
            StatusCode = httpStatusCode;
        }

        public HttpStatus(HttpStatusCode httpStatusCode, string? description)
        {
            StatusCode = httpStatusCode;
            Description = description;
        }

        public HttpStatus()
        {
            
        }

        public HttpStatusCode StatusCode { get; set; }
        public string? Description { get; set; }
        public bool IsSuccessful => (int)StatusCode > 199 && (int)StatusCode < 300;
    }

    public class  Status : HttpStatus
    {
        
    }
}
