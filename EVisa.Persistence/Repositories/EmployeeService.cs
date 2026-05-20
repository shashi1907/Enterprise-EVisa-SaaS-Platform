using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EVisa.Application.Interfaces;
using EVisa.Domain.Entities;
using EVisa.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EVisa.Persistence.Repositories
{
    public class EmployeeRepository : IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task AddEmployeeAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Employee>> SearchEmployeesAsync(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return await _context.Employees.ToListAsync();
            }

            return await _context.Employees
                .Where(e =>
                    e.FirstName.Contains(searchText) ||
                    e.LastName.Contains(searchText) ||
                    e.Email.Contains(searchText) ||
                    e.Department.Contains(searchText) ||
                    e.Designation.Contains(searchText))
                .ToListAsync();
        }

        public async Task<int> GetEmployeeCountAsync()
        {
            return await _context.Employees.CountAsync();
        }

    }
}