using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using PatientManagement.Data;
using PatientManagement.Model;

namespace PatientManagement.Repository
{
    public class PatientRepository : IPatientRepository
    {
        private readonly PatientDbContext _context;
        private readonly IMapper _mapper;
        

        public PatientRepository(PatientDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PatientModel>> GetAllPatientsAsync()
        {
            var patients = await _context.Patients.ToListAsync();

            return _mapper.Map<List<PatientModel>>(patients);
        }

        public async Task<PatientModel> GetPatientByIdAsync(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);

            return _mapper.Map<PatientModel>(patient);
        }

        public async Task<Patient> GetPatientEntityAsync(int patientId)
        {
            return await _context.Patients.FindAsync(patientId);
        }

        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _context.Patients.AnyAsync(e => e.Email.ToLower() == email.ToLower());
        }

        public async Task<PatientModel> AddPatientAsync(PatientModel patientModel)
        {
            var patient = _mapper.Map<Patient>(patientModel);
            patient.Email = patientModel.Email.ToLower();
            patient.CreatedDate = DateTime.Now;

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return _mapper.Map<PatientModel>(patient);
        }

        public async Task<bool> IsEmailExistsAsync(string email, int patientId)
        {
            return await _context.Patients.AnyAsync(e => e.Email.ToLower() == email.ToLower() && e.Id != patientId);
        }

        public async Task<PatientModel> UpdateEmployeeAsync(Patient patient, PatientModel patientModel)
        {
            _mapper.Map(patientModel, patient);
            patient.UpdatedDate = DateTime.Now;
            patient.Email = patientModel.Email.ToLower();

            await _context.SaveChangesAsync();

            return _mapper.Map<PatientModel>(patient);
        }

        public async Task<PatientModel> PatchPatientAsync(Patient patient, JsonPatchDocument PatientModel)
        {
            PatientModel.ApplyTo(patient);
            patient.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return _mapper.Map<PatientModel>(patient);
        }

        public async Task DeletePatientAsync(Patient patient)
        {
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
        }
    }
}
