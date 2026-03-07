using Diploma1.Domain.Entities;
using Diploma1.Domain.Interfaces;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Diploma1.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Employee?> GetByIdAsync(Guid id) =>
            await _context.Employees.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

        public async Task<IEnumerable<Employee>> GetAllAsync() =>
            await _context.Employees.AsNoTracking().ToListAsync();

        public async Task AddAsync(Employee employee) => await _context.Employees.AddAsync(employee);
        public async Task UpdateAsync(Employee employee)
        {
            var local = _context.Employees.Local.FirstOrDefault(x => x.Id == employee.Id);
            if (local is not null)
            {
                _context.Entry(local).State = EntityState.Detached;
            }

            var existing = await _context.Employees.FirstOrDefaultAsync(x => x.Id == employee.Id);
            if (existing is null)
            {
                _context.Employees.Attach(employee);
                _context.Entry(employee).State = EntityState.Modified;
            }
            else
            {
                existing.Position = employee.Position;
                existing.DepartmentId = employee.DepartmentId;
                existing.WorkplaceId = employee.WorkplaceId;
                existing.Role = employee.Role;
                existing.AssignedEngineerId = employee.AssignedEngineerId;
                existing.FullName = employee.FullName;
                existing.Email = employee.Email;
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Employees.FindAsync(id);
            if (entity is null)
                return;

            var medicalAsEmployee = _context.MedicalCommissions.Where(x => x.EmployeeId == id);
            var medicalAsDoctor = _context.MedicalCommissions.Where(x => x.DoctorId == id);
            _context.MedicalCommissions.RemoveRange(medicalAsEmployee);
            _context.MedicalCommissions.RemoveRange(medicalAsDoctor);

            var ppeInventories = _context.PpeInventories.Where(x => x.ResponsibleEmployeeId == id);
            _context.PpeInventories.RemoveRange(ppeInventories);

            var testResults = _context.TestResults.Where(x => x.EmployeeId == id);
            _context.TestResults.RemoveRange(testResults);

            var monitoring = _context.MonitoringRecords.Where(x => x.EmployeeId == id);
            _context.MonitoringRecords.RemoveRange(monitoring);

            var attestationsAsEmployee = _context.Attestations.Where(x => x.EmployeeId == id);
            var attestationsAsEngineer = _context.Attestations.Where(x => x.ResponsibleEngineerId == id);
            _context.Attestations.RemoveRange(attestationsAsEmployee);
            _context.Attestations.RemoveRange(attestationsAsEngineer);

            _context.Employees.Remove(entity);
        }
    }
}