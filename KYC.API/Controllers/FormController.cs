using KYC.API.KycForm.Model;
using KYC.API.KycForm.Services;
using Microsoft.AspNetCore.Mvc;

namespace KYC.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class FormController : ControllerBase
{

    private readonly FormServices _formServices;

    public FormController(FormServices formServices)
    {
        _formServices = formServices;
    }

    [HttpGet("Province")]
    public async Task<IEnumerable<Province>> GetProvinces()
    {
        return await _formServices.GetProvincesAsync();
    }

    [HttpGet("District/{ProvinceId}")]
    public async Task<IEnumerable<District>> GetDistricts(int ProvinceId)
    {
        return await _formServices.GetDistrictsByProvinceIdAsync(ProvinceId);
    }

    [HttpGet("municipality/{DistrictId}")]
    public async Task<IEnumerable<Municipality>> GetMunicipalities(int DistrictId)
    {
        return await _formServices.GetMunicipalitiesByDistrictIdAsync(DistrictId);
    }
    [HttpPost("submit")]
    public async Task<IActionResult> SubmitForm([FromBody] Form form)
    {
        if (!ModelState.IsValid)
            return BadRequest("Form is not valid");

        var success = await _formServices.CreateKycFormAsync(form);

        if (success)
            return Ok("✅ Form submitted successfully");
        else
            return StatusCode(500, "❌ Failed to submit form");
    }

}
