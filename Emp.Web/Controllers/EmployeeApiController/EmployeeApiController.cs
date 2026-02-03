using Emp.Application.Interfaces;
using Emp.Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Emp.Web.Controllers.EmployeeApiController
{
	[Route("api/[controller]")]
	[ApiController]
	public class EmployeeApiController : ControllerBase
	{
		private readonly IEmployeeService _employeeService;

		public EmployeeApiController(IEmployeeService employeeService)
		{
			_employeeService = employeeService;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var employees = await _employeeService.GetAllAsync();
			return Ok(employees);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var employee = await _employeeService.GetByIdAsync(id);
			if (employee == null)
				return NotFound();
			return Ok(employee);
		}

		[HttpPost]
		public async Task<IActionResult> Create(Employee empploye)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			await _employeeService.AddAsync(empploye);
			return CreatedAtAction(nameof(GetById), new { id = empploye.Id }, empploye);

		}

		[HttpPut]
		public async Task<IActionResult> Update(Employee empploye)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			await _employeeService.UpdateAsync(empploye);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			await _employeeService.DeleteAsync(id);
			return NoContent();
		}
	}
}
