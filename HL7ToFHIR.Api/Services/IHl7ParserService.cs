using NHapi.Base.Model;


public interface IHl7ParserService
{
    IMessage Parse(string hl7);
}