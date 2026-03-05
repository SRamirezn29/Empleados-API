using EmployeeManagement.API.Models;
using EmployeeManagement.API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    /// <summary>Controlador que maneja los endpoints CRUD de empleados.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeRepository _repository;

        public EmployeesController(EmployeeRepository repository)
        {
            _repository = repository;
        }

        /// <summary>Obtiene todos los empleados.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _repository.GetAllAsync();
            return Ok(employees);
        }

        /// <summary>Obtiene un empleado por su Id.</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _repository.GetByIdAsync(id);
            if (employee == null)
                return NotFound(new { message = $"Empleado con Id {id} no encontrado." });
            return Ok(employee);
        }

        /// <summary>Crea un nuevo empleado.</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var success = await _repository.CreateAsync(employee);
            if (!success)
                return StatusCode(500, new { message = "Error al crear el empleado." });
            return CreatedAtAction(nameof(GetById), new { id = employee.id }, employee);
        }

        /// <summary>Actualiza un empleado existente.</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var success = await _repository.Update(id, employee);
            if (!success)
                return NotFound(new { message = $"Empleado con Id {id} no encontrado." });
            return Ok(new { message = $"Empleado con Id {id} actualizado correctamente." });
        }

        /// <summary>Elimina un empleado por su Id.</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _repository.DeleteAsync(id);
            if (!success)
                return NotFound(new { message = $"Empleado con Id {id} no encontrado." });
            return Ok(new { message = $"Empleado con Id {id} eliminado correctamente." });
        }
    }
}