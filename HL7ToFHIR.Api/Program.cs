var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "HL7 ↔ FHIR Bidirectional Mapper API",
        Version = "v1",
        Description = "HL7 v2 ↔ FHIR R4 conversion using .NET 8 and NHapi"
    });
});

builder.Services.AddSingleton<IHl7ParserService, Hl7ParserService>();
builder.Services.AddSingleton<IFhirMappingService, FhirMappingService>();
builder.Services.AddSingleton<IFhirToHl7Service, FhirToHl7Service>();


var app = builder.Build();
app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "HL7 ↔ FHIR API v1");
    options.RoutePrefix = "swagger"; // http://localhost:5000/swagger
});
app.Run();