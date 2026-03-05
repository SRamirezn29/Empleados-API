using System.Text;
using System.Text.Json;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Repositories
{

    public class EmployeeRepository
    {
        private readonly HttpClient _httpClient;
        private const string Scheme = "dbo";
        private const string Database = "BHCTableDB";


        public EmployeeRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private async Task<EnlaceSQLResponse?> CallEnlaceSQL(EnlaceSQLRequest enlaceSQLrequest)
        {
            try
            {
                var jsonReques = JsonSerializer.Serialize(enlaceSQLrequest);
                var content = new StringContent(jsonReques, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("petition/request", content);
                response.EnsureSuccessStatusCode();
                var responseBody = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<EnlaceSQLResponse>(responseBody,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true});
            }
            catch (HttpRequestException ex) 
            {
                Console.WriteLine($"Error contacto a EnlaceSQL: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            var request = new EnlaceSQLRequest
            {
                Scheme = Scheme,
                Database = Database,
                StoredProcedure = "SP_SEL_EMPLOYEES",
                Parameters = new Dictionary<string, object>()
            };

            var result = await CallEnlaceSQL(request);
            if(result == null || result.Error != "00") return new List<Employee>();
            return result.Data
                .Select(e => JsonSerializer.Deserialize<Employee>(e.GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true})!)
                .Where(e => e != null)
                .ToList();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            var request = new EnlaceSQLRequest
            {
                Scheme = Scheme,
                Database = Database,
                StoredProcedure = "SP_SEL_EMPLOYEE_BY_ID",
                Parameters = new Dictionary<string, object> { { "Id", id } }
            };
            var result = await CallEnlaceSQL(request);
            if (result == null || result.Error != "00" || result.Data.Count == 0) return null;
            return JsonSerializer.Deserialize<Employee>(result.Data[0].GetRawText(), new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });
        }

        public async Task<bool> CreateAsync(Employee employee )
        {
            var request = new EnlaceSQLRequest
            {
                Scheme = Scheme,
                Database = Database,
                StoredProcedure = "SP_INS_EMPLOYEE",
                Parameters = new Dictionary<string, object>
                {
                    {"Nombre",employee.Nombre },
                    {"Puesto",employee.Puesto },
                    {"Salario",employee.Salario },
                    {"FechaContratacion",employee.FechaContratacion },

                }
            };

            var result = await CallEnlaceSQL(request);
            return result?.Error == "00";
        }

        public async Task<bool> Update (int  id,  Employee employee )
        {
            var reques = new EnlaceSQLRequest
            {
                Scheme = Scheme,
                Database = Database,
                StoredProcedure = "SP_UPD_EMPLOYEE",
                Parameters = new Dictionary<string, object>
                {
                    { "Id",employee.id},
                    {"Nombre",employee.Nombre },
                    {"Puesto",employee.Puesto },
                    {"Salario",employee.Salario },
                    {"FechaContratacion",employee.FechaContratacion },
                }
            };
            var result = await CallEnlaceSQL (reques);
            return result?.Error == "00";
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var request = new EnlaceSQLRequest
            {
                Scheme = Scheme,
                Database = Database,
                StoredProcedure = "SP_DEL_EMPLOYEES",
                Parameters = new Dictionary<string, object> { { "Id", id} }
            };
            var result = await CallEnlaceSQL(request);
            return result?.Error == "00";
        }
    }
}
