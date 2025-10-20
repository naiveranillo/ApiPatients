using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientsApi.DTOs;
using PatientsApi.Entidades;
using System.Text;

namespace PatientsApi.Controllers
{
    [ApiController]
    [Route("api/v1/patients")]
    public class PatientsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public PatientsController(ApplicationDbContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult> CreatePatient(PatientDto patient)
        {
            bool exists = await _context.Patients
                .AnyAsync(p => p.DocumentType == patient.DocumentType
                    && p.DocumentNumber == patient.DocumentNumber);

            if (exists)
            {
                return BadRequest(new
                {
                    Succeeded = false,
                    Message = "Ya existe un paciente con ese tipo y número de documento"
                });
            }

            var newPatient = _mapper.Map<Patient>(patient);

            _context.Add(newPatient);
            await _context.SaveChangesAsync();

            _context.Auditlogs.Add(new Auditlog { 
                Entity = "Patient", 
                Action = "Create" ,
                EntityId = newPatient.PatientId,
                Username = User?.Identity?.Name ?? "Anonymous",
            });

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Succeeded = true,
                Message = "Paciente agregado correctamente.",
                Response = newPatient
            });
        }

        [HttpGet]
        public async Task<ActionResult<PagedResponseDTO<Patient>>> GetPatients([FromQuery] PatientFilterDTO filter)
        {

            var query = _context.Patients.AsQueryable();

            if(!string.IsNullOrEmpty(filter.Name))
            {
                query = query.Where(p => p.FirstName.Contains(filter.Name) || p.LastName.Contains(filter.Name));
            }

            if (!string.IsNullOrEmpty(filter.DocumentNumber))
            {
                query = query.Where(p => p.DocumentNumber == filter.DocumentNumber);
            }

            if(filter.CreatedFrom.HasValue)
            {
                query = query.Where(p => p.CreatedAt >= filter.CreatedFrom.Value);
            }

            if(filter.CreatedTo.HasValue)
            {
                query = query.Where(p => p.CreatedAt <= filter.CreatedTo.Value);
            }

            var total = await query.CountAsync();

            query = filter.SortBy.ToLower() switch
            {
                "firstname" => filter.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.FirstName)
                    : query.OrderBy(p => p.FirstName),
                "createdat" => filter.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.CreatedAt)
                    : query.OrderBy(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            if(filter.PageSize > 100)
            {
                filter.PageSize = 100;
            }

            var patients = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var response = new PagedResponseDTO<Patient>
            {
                Items = patients,
                Total = total,
                Page = filter.Page,
                PageSize = filter.PageSize
            };

            return Ok(new
            {
                Succeeded = true,
                Message = "Pacientes obtenidos correctamente.",
                Response = response
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Patient>> GetPatient(int id)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.PatientId == id);

            if(patient == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                Succeeded = true,
                Message = "Paciente obtenido correctamente.",
                Response = patient
            });
        }
        
        [HttpPatch("{id:int}")]
        public async Task<ActionResult> UpdatePatient(int id, [FromBody] JsonPatchDocument<PatientDto> patchDoc, [FromQuery] byte[] rowVersion)
        {
            if (patchDoc == null) return BadRequest();

            var patient = await _context.Patients.FindAsync(id);

            if (patient == null) return NotFound();

            var patientDto = _mapper.Map<PatientDto>(patient);

            patchDoc.ApplyTo(patientDto, ModelState);

            TryValidateModel(patientDto);
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            _mapper.Map(patientDto, patient);

            if (patchDoc.Operations.Any(o => o.path.Contains("CreatedAt", StringComparison.OrdinalIgnoreCase) ||
                                     o.path.Contains("PatientId", StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest("Algunos campos no pueden modificarse.");
            }

            _context.Entry(patient).OriginalValues["RowVersion"] = rowVersion;

            await _context.SaveChangesAsync();

            _context.Auditlogs.Add(new Auditlog
            {
                Entity = "Patient",
                Action = "Update",
                EntityId = id,
                Username = User?.Identity?.Name ?? "Anonymous",
            });

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Succeeded = true,
                Message = "Paciente actualizado correctamente.",
                Response = patient
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeletePatient(int id, [FromHeader] byte[] rowVersion)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null){
                return NotFound(new
                {
                    Succeeded = false,
                    Message = "El paciente no existe."
                });
            }

            _context.Entry(patient).OriginalValues["RowVersion"] = rowVersion;

            _context.Auditlogs.Add(new Auditlog
            {
                Entity = "Patient",
                Action = "Delete",
                EntityId = id,
                Username = User?.Identity?.Name ?? "Anonymous",
            });

            _context.Patients.Remove(patient);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Succeeded = true,
                Message = "Paciente eliminado correctamente.",
                Response = id
            });
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportPatients([FromQuery] PatientExport filter)
        {
            var query = _context.Patients.AsQueryable();

            if (!string.IsNullOrEmpty(filter.Name))
            {
                query = query.Where(p => p.FirstName.Contains(filter.Name) || p.LastName.Contains(filter.Name));
            }

            if (!string.IsNullOrEmpty(filter.DocumentNumber))
            {
                query = query.Where(p => p.DocumentNumber == filter.DocumentNumber);
            }

            if (filter.CreatedFrom.HasValue)
            {
                query = query.Where(p => p.CreatedAt >= filter.CreatedFrom.Value);
            }

            if (filter.CreatedTo.HasValue)
            {
                query = query.Where(p => p.CreatedAt <= filter.CreatedTo.Value);
            }

            query = filter.SortBy.ToLower() switch
            {
                "firstname" => filter.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.FirstName)
                    : query.OrderBy(p => p.FirstName),
                "createdat" => filter.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.CreatedAt)
                    : query.OrderBy(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var csv = new StringBuilder();
            csv.AppendLine("PatientId,FirstName,LastName,CreatedAt");

            var patients = await query.ToListAsync();

            foreach (var p in patients)
            {
                csv.AppendLine($"{p.PatientId},{p.FirstName},{p.LastName},{p.CreatedAt:yyyy-MM-dd}");
            }

            var fileName = $"Patients_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", fileName);
        }
    }
}
