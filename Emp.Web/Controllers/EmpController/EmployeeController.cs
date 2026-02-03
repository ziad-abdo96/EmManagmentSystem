using Emp.Application.Interfaces;
using Emp.Application.Services;
using Emp.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Emp.Web.Controllers.EmpController
{
	public class EmployeeController :Controller
	{
		private readonly IEmployeeService _employeeService;

		public EmployeeController(IEmployeeService employeeService)
		{
			_employeeService = employeeService;
		}

		public async Task<IActionResult> Index()
		{
			var employees = await _employeeService.GetAllAsync();
			return View(employees);
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Create(Employee employee)
		{
			if(!ModelState.IsValid)
			{
				return View(employee);
			}

			await _employeeService.AddAsync(employee);
			return RedirectToAction(nameof(Index));
		}

		[HttpGet]
		public async Task<IActionResult> Edit(int id)
		{
			var emp = await _employeeService.GetByIdAsync(id);
			if (emp == null) return NotFound();
			return View(emp);
		}

		[HttpPost]
		public async Task<IActionResult> Edit(Employee employee)
		{
			if (!ModelState.IsValid)
				return View(employee);

			await _employeeService.UpdateAsync(employee);
			return RedirectToAction(nameof(Index));
		}
		public async Task<IActionResult> Delete(int id)
		{
			await _employeeService.DeleteAsync(id);
			return RedirectToAction(nameof(Index));
		}
	}
}
