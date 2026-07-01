using System.Text;
using Microsoft.Extensions.Logging;
using ResumeScreening.Application.Services.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace ResumeScreening.Infrastructure.Services;

/// <summary>
/// Extracts text content from PDF files using the PdfPig library.
/// Handles multi-page documents and various PDF encodings.
/// </summary>
public class PdfParserService : IPdfParserService
{
    private readonly ILogger<PdfParserService> _logger;

    public PdfParserService(ILogger<PdfParserService> logger)
    {
        _logger = logger;
    }

    public Task<string> ExtractTextAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("PDF file not found.", filePath);

        try
        {
            var textBuilder = new StringBuilder();

            using var document = PdfDocument.Open(filePath);

            _logger.LogInformation("Parsing PDF with {PageCount} pages", document.NumberOfPages);

            foreach (var page in document.GetPages())
            {
                var pageText = page.Text;
                if (!string.IsNullOrWhiteSpace(pageText))
                {
                    textBuilder.AppendLine(pageText);
                    textBuilder.AppendLine(); // Separator between pages
                }
            }

            var result = textBuilder.ToString().Trim();

            if (string.IsNullOrWhiteSpace(result))
            {
                _logger.LogWarning("No text could be extracted from PDF: {FilePath}", filePath);
                return Task.FromResult("Unable to extract text from this PDF. The file may be image-based or corrupted.");
            }

            _logger.LogInformation("Successfully extracted {Length} characters from PDF", result.Length);
            return Task.FromResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing PDF file: {FilePath}", filePath);
            throw new InvalidOperationException($"Failed to parse PDF: {ex.Message}", ex);
        }
    }
}
