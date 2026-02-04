using Microsoft.AspNetCore.Mvc;
using Hl7.Fhir.Model;


[ApiController]
[Route("api/fhir")]
public class FhirController : ControllerBase
{
    private readonly IFhirToHl7Service _service;


    public FhirController(IFhirToHl7Service service)
    {
        _service = service;
    }


    [HttpPost("convert-to-hl7")]
    public IActionResult ConvertToHl7([FromBody] Bundle bundle)
    {
        var hl7 = _service.Convert(bundle);
        return Ok(hl7);
    }
}