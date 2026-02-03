using Emp.Core;
using Emp.Core.Entities;

namespace Emp.Application.Interfaces
{
	public interface IEmployeeService
	{
		Task<List<Employee>> GetAllAsync();
		Task<Employee> GetByIdAsync(int id);
		Task AddAsync(Employee employee);
		Task UpdateAsync(Employee employee);
		Task DeleteAsync(int id);
	}
}
