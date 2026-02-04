using Hl7.Fhir.Model;
using NHapi.Base.Util;


public static class PatientMapper
{
    public static Patient Map(Terser terser)
    {
        return new Patient
        {
            Identifier = { new Identifier { Value = terser.Get("/PID-3-1") } },
            Name =
{
new HumanName
{
Family = terser.Get("/PID-5-1"),
Given = new[] { terser.Get("/PID-5-2") }
}
},
            Gender = terser.Get("/PID-8") == "M"
        ? AdministrativeGender.Male
        : AdministrativeGender.Female,
            BirthDate = terser.Get("/PID-7")
        };
    }
}