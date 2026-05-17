
using Laba_11.DTOs;
using Laba_11.Services;
using Microsoft.AspNetCore.Mvc;

namespace Laba_11.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   public class ApplicantsController : ControllerBase
   {
            private readonly IApplicantService _applicantService;

            public ApplicantsController(IApplicantService applicantService)
            {
                _applicantService = applicantService;
            }

            [HttpGet]
            public ActionResult<List<ApplicantDto>> GetAll()
            {
                return Ok(_applicantService.GetAll());
            }

            [HttpGet("{id}")]
            public ActionResult<ApplicantDto> GetById(int id)
            {
                var applicant = _applicantService.GetById(id);

                if (applicant == null)
                {
                    return NotFound();
                }

                return Ok(applicant);
            }

            [HttpPost]
            public ActionResult<ApplicantDto> Create(CreateApplicantDto dto)
            {
                var createdApplicant = _applicantService.Create(dto);

                return Created("", createdApplicant);
            }

            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
                bool result = _applicantService.Delete(id);

                if (result == false)
                {
                    return NotFound();
                }

                return Ok();






            }
   }

}
