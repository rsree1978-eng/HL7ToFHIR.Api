using Hl7.Fhir.Model;
using NHapi.Model.V25.Message;
using NHapi.Base.Parser;

public class FhirToHl7Service : IFhirToHl7Service
{
    public string Convert(Bundle bundle)
    {
        var adt = new ADT_A01();

        // MSH
        adt.MSH.MessageType.MessageCode.Value = "ADT";
        adt.MSH.MessageType.TriggerEvent.Value = "A01";
        adt.MSH.VersionID.VersionID.Value = "2.5";

        // Get Patient from FHIR Bundle
        var patient = bundle.Entry
            .Select(e => e.Resource)
            .OfType<Patient>()
            .First();

        var pid = adt.PID;

        // ✅ PID-3 Patient Identifier List
        pid.GetPatientIdentifierList(0).IDNumber.Value =
            patient.Identifier.First().Value;

        // ✅ PID-5 Patient Name
        pid.GetPatientName(0).FamilyName.Surname.Value =
            patient.Name.First().Family;

        pid.GetPatientName(0).GivenName.Value =
            patient.Name.First().Given.First();

        // ✅ PID-8 Administrative Sex
        pid.AdministrativeSex.Value =
            patient.Gender == AdministrativeGender.Male ? "M" : "F";

        return new PipeParser().Encode(adt);
    }
}