using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using PatientManagement.Data;
using PatientManagement.Model;
using PatientManagement.Repository;

namespace PatientManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository _patientRepository;

        public PatientController(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var patients = await _patientRepository.GetAllPatientsAsync();

            if (patients.Count == 0)
            {
                return NotFound("No Patients found");
            }

            return Ok(patients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id)
        {
            var patient = await _patientRepository.GetPatientByIdAsync(id);

            if (id <= 0)
            {
                return BadRequest("Id should be great than zero");
            }

            if (patient == null)
            {
                return NotFound();
            }

            return Ok(patient);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] PatientModel patientModel)
        {
            bool emailExist = await _patientRepository.IsEmailExistsAsync(patientModel.Email);

            if (emailExist)
            {
                return Conflict("Email Already exists for another patient");
            }

            var patient = await _patientRepository.AddPatientAsync(patientModel);

            return Ok(patient);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] PatientModel patientModel)
        {
            var patient = await _patientRepository.GetPatientEntityAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            bool emailExist = await _patientRepository.IsEmailExistsAsync(patientModel.Email, id);

            if (emailExist)
            {
                return Conflict("Email Already exists for another patient");
            }

            var updatedEmployee = await _patientRepository.UpdateEmployeeAsync(patient, patientModel);

            return Ok(updatedEmployee);
        }


        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdatePatchAsync([FromRoute] int id, [FromBody] JsonPatchDocument patientModel)
        {
            var patient = await _patientRepository.GetPatientEntityAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            var updatedPatient = await _patientRepository.PatchPatientAsync(patient, patientModel);

            return Ok(updatedPatient);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id)
        {
            var patient = await _patientRepository.GetPatientEntityAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            await _patientRepository.DeletePatientAsync(patient);

            return Ok("Deleted Successfully");
        }
    }
}
