using Microsoft.AspNetCore.Mvc;
using NHapi.Base.Model;


[ApiController]
[Route("api/hl7")]
public class Hl7Controller : ControllerBase
{
    private readonly IHl7ParserService _parser;
    private readonly IFhirMappingService _mapper;


    public Hl7Controller(IHl7ParserService parser, IFhirMappingService mapper)
    {
        _parser = parser;
        _mapper = mapper;
    }


    [HttpPost("convert-to-fhir")]
    public IActionResult ConvertToFhir([FromBody] string hl7Message)
    {
        IMessage message = _parser.Parse(hl7Message);
        var bundle = _mapper.MapToFhir(message);
        return Ok(bundle);
    }
}