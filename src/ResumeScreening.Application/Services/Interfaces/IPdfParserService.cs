namespace ResumeScreening.Application.Services.Interfaces;

public interface IPdfParserService
{
    Task<string> ExtractTextAsync(string filePath);
}
