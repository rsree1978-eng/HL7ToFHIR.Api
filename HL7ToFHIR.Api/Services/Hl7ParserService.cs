using NHapi.Base.Parser;
using NHapi.Base.Model;


public class Hl7ParserService : IHl7ParserService
{
    public IMessage Parse(string hl7)
    {
        return new PipeParser().Parse(hl7);
    }
}