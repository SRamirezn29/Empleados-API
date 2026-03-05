namespace EmployeeManagement.API.Models
{
    public class EnlaceSQLRequest
    {
        public string Scheme { get; set; } = string.Empty;
        public string Database { get; set; } = string.Empty;
        public string StoredProcedure { get; set; } = string.Empty;

        public Dictionary<string, object> Parameters { get; set; } = new();
    }
}
