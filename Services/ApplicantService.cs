using Laba_11.Models;
using Laba_11.DTOs;
namespace Laba_11.Services
{
    public class ApplicantService : IApplicantService
    {
        private readonly List<Applicant> _applicants = new()
        {
            new Applicant { Id = 1, FullName = "John Doe" },
            new Applicant { Id = 2, FullName = "Jane Smith" },
            new Applicant { Id = 3, FullName = "Alice Johnson" }
        };

        public List<ApplicantDto> GetAll() 
        { 
            List<ApplicantDto> result = new List<ApplicantDto>();

            foreach (var a in _applicants)
            {
                ApplicantDto dto = new ApplicantDto();
                dto.Id = a.Id;
                dto.FullName = a.FullName;
                result.Add(dto);
            }
            return result;
                
        }
        public ApplicantDto? GetById(int id)
        {
            Applicant applicant = null;

            foreach (var a in _applicants) {
                if (a.Id == id)
                {
                    applicant = a;
                    break;
                }
           
            }
            if (applicant == null)
            {   
                return null;
            }
            
            ApplicantDto dto = new ApplicantDto();
            dto.Id = applicant.Id;
            dto.FullName = applicant.FullName;

            return dto;

        }

        public ApplicantDto Create(CreateApplicantDto dto)
        {
            Applicant applicant = new Applicant();

            applicant.Id = 4;
            applicant.FullName = dto.FullName;

            _applicants.Add(applicant);

            ApplicantDto result = new ApplicantDto();

            result.Id = applicant.Id;
            result.FullName = applicant.FullName;

            return result;
        }

        public bool Delete(int id)
        {
            Applicant applicant = null;
            foreach (var a in _applicants)
            {

                if (a.Id == id) 
                { 
                    applicant = a;
                    break;
                }
            }
            if (applicant == null)
            {
                return false;
            }
            _applicants.Remove(applicant);

            return true;
        }


    }

           

        
       
        
        
    
}
