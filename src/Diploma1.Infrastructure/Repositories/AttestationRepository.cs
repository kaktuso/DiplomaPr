using Diploma1.Domain.Entities;
using Diploma1.Domain.Interfaces;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Diploma1.Infrastructure.Repositories
{
    public class AttestationRepository : IAttestationRepository
    {
        private readonly AppDbContext _context;
        public AttestationRepository(AppDbContext context) { _context = context; }
        public async Task<Attestation?> GetByIdAsync(Guid id) =>
            await _context.Attestations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

        public async Task<IEnumerable<Attestation>> GetAllAsync() =>
            await _context.Attestations.AsNoTracking().ToListAsync();

        public async Task AddAsync(Attestation attestation) => await _context.Attestations.AddAsync(attestation);
        public async Task UpdateAsync(Attestation attestation)
        {
            var local = _context.Attestations.Local.FirstOrDefault(x => x.Id == attestation.Id);
            if (local is not null)
            {
                _context.Entry(local).State = EntityState.Detached;
            }

            var existing = await _context.Attestations.FirstOrDefaultAsync(x => x.Id == attestation.Id);
            if (existing is null)
            {
                _context.Attestations.Attach(attestation);
                _context.Entry(attestation).State = EntityState.Modified;
            }
            else
            {
                existing.EmployeeId = attestation.EmployeeId;
                existing.ResponsibleEngineerId = attestation.ResponsibleEngineerId;
                existing.Date = attestation.Date;
                existing.Status = attestation.Status;
                existing.NextAttemptDate = attestation.NextAttemptDate;
                existing.ResultDocumentPath = attestation.ResultDocumentPath;
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Attestations.FindAsync(id);
            if (entity != null) _context.Attestations.Remove(entity);
        }
    }
}