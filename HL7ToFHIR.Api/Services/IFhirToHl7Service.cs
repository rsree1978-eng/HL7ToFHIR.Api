using Hl7.Fhir.Model;


public interface IFhirToHl7Service
{
    string Convert(Bundle bundle);
}