namespace EmployeeManagement.API.Models
{
    public class Employee
    {
        public int id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Puesto { get; set; } = string.Empty;
        public  decimal Salario { get; set; }
        public DateTime FechaContratacion { get; set; }
    }
}
