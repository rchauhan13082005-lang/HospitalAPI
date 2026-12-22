using HospitalAPI.Models;

namespace HospitalAPI.IServices
{
    public interface IPatientService
    {
        Task<IEnumerable<Patient>> GetAllAsync();
        Task AddAsync(Patient patient);

    }
}
