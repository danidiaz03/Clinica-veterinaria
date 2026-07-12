public interface IOpenAIAgent
{
    Task<string> ObtenerDiagnosticoAsync(string sintomas);
}
