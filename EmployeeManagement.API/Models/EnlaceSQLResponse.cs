using System.Text.Json;

namespace EmployeeManagement.API.Models
{
    public class EnlaceSQLResponse
    {
        public string Error { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public List<JsonElement> Data { get; set; } = new(); 
    }
}
