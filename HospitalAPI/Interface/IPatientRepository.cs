using HospitalAPI.Models;

namespace HospitalAPI.Interface
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllAsync();
        Task<Patient> GetByIdAsync(int id);
        Task AddAsync(Patient patent);
        Task UpdateAsync(Patient Patient);
        Task DeleteAsync(int id);

    }
}
