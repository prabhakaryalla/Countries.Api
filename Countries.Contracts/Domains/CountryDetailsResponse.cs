namespace Countries.Contracts.Domains
{
    public class CountryDetailsResponse
    {
        public string Name { get; set; }
        public string Capital { get; set; }
        public string[] TimeZones { get; set; } 
    }
}
