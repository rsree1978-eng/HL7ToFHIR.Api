using Hl7.Fhir.Model;
using NHapi.Base.Util;


public static class EncounterMapper
{
    public static Encounter Map(Terser terser)
    {
        return new Encounter
        {
            Status = Encounter.EncounterStatus.InProgress,
            Class = new Coding("http://terminology.hl7.org/CodeSystem/v3-ActCode",
        terser.Get("/PV1-2")),
            Period = new Period { Start = DateTimeOffset.UtcNow.ToString("o") }
        };
    }
}