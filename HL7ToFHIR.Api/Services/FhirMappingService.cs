using NHapi.Base.Model;
using NHapi.Base.Util;
using Hl7.Fhir.Model;


public class FhirMappingService : IFhirMappingService
{
    public Bundle MapToFhir(IMessage message)
    {
        var terser = new Terser(message);


        var patient = PatientMapper.Map(terser);
        var encounter = EncounterMapper.Map(terser);


        var bundle = new Bundle { Type = Bundle.BundleType.Collection };
        bundle.AddResourceEntry(patient, "urn:uuid:patient");
        bundle.AddResourceEntry(encounter, "urn:uuid:encounter");


        return bundle;
    }
}