using HospitalAPI.Interface;
using HospitalAPI.IServices;
using HospitalAPI.Models;

namespace HospitalAPI.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _repository;
        public PatientService(IPatientRepository repository)
        {
            _repository = repository;  
        }
        public async Task AddAsync(Patient patient)
        {
            await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

      

    }
}
