using Laba_11.Models;
using Laba_11.DTOs;

namespace Laba_11.Services
{
    public interface IApplicantService
    {
        List<ApplicantDto> GetAll();
        ApplicantDto? GetById(int id);
        ApplicantDto Create(CreateApplicantDto dto);
        bool Delete(int id);



    }
}
