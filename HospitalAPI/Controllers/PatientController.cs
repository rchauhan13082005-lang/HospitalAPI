using HospitalAPI.DTO;
using HospitalAPI.Interface;
using HospitalAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace HospitalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository _service;
        public PatientController(IPatientRepository service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PatientDto dto)
        {
            var patient = new Patient
            {
               Name = dto.Name,
               Age = dto.Age,
               Gender = dto.Gender
            };
            await _service.AddAsync(patient);
            return Ok(patient);
        }
    }
}
