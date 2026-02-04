using NHapi.Base.Model;
using Hl7.Fhir.Model;


public interface IFhirMappingService
{
    Bundle MapToFhir(IMessage message);
}