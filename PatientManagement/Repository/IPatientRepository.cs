using Microsoft.AspNetCore.JsonPatch;
using PatientManagement.Data;
using PatientManagement.Model;

namespace PatientManagement.Repository
{
    public interface IPatientRepository
    {
        Task<List<PatientModel>> GetAllPatientsAsync();

        Task<PatientModel> GetPatientByIdAsync(int patientId);

        Task<Patient> GetPatientEntityAsync(int patientId);

        Task<bool> IsEmailExistsAsync(string email);

        Task<PatientModel> AddPatientAsync(PatientModel patientModel);

        Task<bool> IsEmailExistsAsync(string email, int patientId);

        Task<PatientModel> UpdateEmployeeAsync(Patient patient, PatientModel patientModel);

        Task<PatientModel> PatchPatientAsync(Patient patient, JsonPatchDocument PatientModel);

        Task DeletePatientAsync(Patient patient);

    }
}