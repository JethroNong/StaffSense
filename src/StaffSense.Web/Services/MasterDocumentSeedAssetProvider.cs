using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using StaffSense.Web.Data.Entities;

namespace StaffSense.Web.Services;

public interface IMasterDocumentSeedAssetProvider
{
    Task<SeedAsset?> TryGetTemplateAsync(MasterDocumentTemplateEntity template, string suggestedFileName, CancellationToken cancellationToken = default);
    Task<SeedAsset?> TryGetVersionFileAsync(MasterDocumentEntity document, MasterDocumentVersionEntity version, MasterDocumentFileEntity file, string suggestedFileName, CancellationToken cancellationToken = default);
}

public sealed record SeedAsset(Stream Content, string ContentType, string FileName);

public sealed class MasterDocumentSeedAssetProvider : IMasterDocumentSeedAssetProvider
{
    private static readonly UTF8Encoding Utf8NoBom = new(false);

    public Task<SeedAsset?> TryGetTemplateAsync(MasterDocumentTemplateEntity template, string suggestedFileName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!string.Equals(template.StorageProvider, "Seed", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<SeedAsset?>(null);
        }

        var paragraphs = new List<string>
        {
            $"Template key: {template.TemplateKey}",
            $"Document type: {template.DocumentType}",
            $"Lifecycle stage: {template.LifecycleStage}",
            $"Version: {template.VersionLabel}",
            template.RequiresApproval ? "Requires approval before publication" : "Approval optional",
            string.IsNullOrWhiteSpace(template.Description) ? "Seeded master template" : template.Description,
            $"Generated: {DateTime.UtcNow:yyyy-MM-dd}"
        };
        paragraphs.RemoveAll(string.IsNullOrWhiteSpace);

        var stream = CreateDocx(template.Name, paragraphs);
        var contentType = string.IsNullOrWhiteSpace(template.ContentType)
            ? "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            : template.ContentType;

        return Task.FromResult<SeedAsset?>(new SeedAsset(stream, contentType, suggestedFileName));
    }

    public Task<SeedAsset?> TryGetVersionFileAsync(MasterDocumentEntity document, MasterDocumentVersionEntity version, MasterDocumentFileEntity file, string suggestedFileName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!string.Equals(file.StorageProvider, "Seed", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<SeedAsset?>(null);
        }

        var rawLines = new List<string?>
        {
            $"Doc number: {document.DocNumber}",
            $"Stage: {version.Stage} · Status: {version.Status}",
            string.IsNullOrWhiteSpace(document.Owner) ? null : $"Owner: {document.Owner}",
            string.IsNullOrWhiteSpace(document.Department) ? null : $"Department: {document.Department}",
            version.EffectiveDate.HasValue ? $"Effective: {version.EffectiveDate:yyyy-MM-dd}" : null,
            $"Generated {DateTime.UtcNow:yyyy-MM-dd} for demo use only"
        };
        var contentLines = rawLines
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line!.Trim())
            .ToList();

        if (contentLines.Count == 0)
        {
            contentLines.Add("Seeded compliance document placeholder");
        }

        if (string.Equals(file.MimeType, "application/pdf", StringComparison.OrdinalIgnoreCase))
        {
            var pdf = CreatePdf(document.Title, contentLines);
            return Task.FromResult<SeedAsset?>(new SeedAsset(pdf, "application/pdf", suggestedFileName));
        }

        var stream = CreateDocx(document.Title, contentLines);
        var contentType = string.IsNullOrWhiteSpace(file.MimeType)
            ? "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            : file.MimeType;
        return Task.FromResult<SeedAsset?>(new SeedAsset(stream, contentType, suggestedFileName));
    }

    private static MemoryStream CreateDocx(string title, IReadOnlyCollection<string> paragraphs)
    {
        var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            WriteEntry(archive, "[Content_Types].xml", BuildContentTypes());
            WriteEntry(archive, "_rels/.rels", BuildRootRelationships());
            WriteEntry(archive, "docProps/core.xml", BuildCoreProperties(title));
            WriteEntry(archive, "docProps/app.xml", BuildAppProperties());
            WriteEntry(archive, "word/_rels/document.xml.rels", BuildDocumentRelationships());
            WriteEntry(archive, "word/styles.xml", BuildStyles());
            WriteEntry(archive, "word/document.xml", BuildDocumentXml(title, paragraphs));
        }

        stream.Position = 0;
        return stream;
    }

    private static MemoryStream CreatePdf(string title, IReadOnlyCollection<string> lines)
    {
        var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Encoding.ASCII, bufferSize: 1024, leaveOpen: true)
        {
            NewLine = "\n"
        };

        writer.Write("%PDF-1.4\n");
        writer.Flush();
        var offsets = new List<long> { 0L };

        void WriteObject(int id, string body)
        {
            writer.Flush();
            offsets.Add(stream.Position);
            writer.Write($"{id} 0 obj\n{body}\nendobj\n");
        }

        WriteObject(1, "<< /Type /Catalog /Pages 2 0 R >>");
        WriteObject(2, "<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
        WriteObject(3, "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 5 0 R >> >> /Contents 4 0 R >>");

        var formattedLines = new List<string> { EscapePdf(title) };
        foreach (var line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                formattedLines.Add(EscapePdf(line));
            }
        }

        if (formattedLines.Count == 0)
        {
            formattedLines.Add("StaffSense Seed Document");
        }

        var content = BuildPdfContent(formattedLines);
        var encoded = Encoding.ASCII.GetBytes(content);
        var streamBody = $"<< /Length {encoded.Length} >>\nstream\n{content}\nendstream";
        WriteObject(4, streamBody);
        WriteObject(5, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");

        writer.Flush();
        var xrefPosition = stream.Position;
        writer.Write($"xref\n0 {offsets.Count}\n");
        writer.Write("0000000000 65535 f \n");
        for (var i = 1; i < offsets.Count; i++)
        {
            writer.Write($"{offsets[i]:D10} 00000 n \n");
        }
        writer.Write($"trailer<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{xrefPosition}\n%%EOF");
        writer.Flush();
        stream.Position = 0;
        return stream;
    }

    private static void WriteEntry(ZipArchive archive, string entryName, string content)
    {
        var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
        using var writer = new StreamWriter(entry.Open(), Utf8NoBom);
        writer.Write(content);
    }

    private static string BuildContentTypes()
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
               "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
               "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
               "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
               "<Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/>" +
               "<Override PartName=\"/word/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml\"/>" +
               "<Override PartName=\"/docProps/core.xml\" ContentType=\"application/vnd.openxmlformats-package.core-properties+xml\"/>" +
               "<Override PartName=\"/docProps/app.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.extended-properties+xml\"/>" +
               "</Types>";
    }

    private static string BuildRootRelationships()
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
               "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
               "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/>" +
               "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties\" Target=\"docProps/core.xml\"/>" +
               "<Relationship Id=\"rId3\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties\" Target=\"docProps/app.xml\"/>" +
               "</Relationships>";
    }

    private static string BuildDocumentRelationships()
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
               "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
               "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
               "</Relationships>";
    }

    private static string BuildStyles()
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
               "<w:styles xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
               "<w:style w:type=\"paragraph\" w:default=\"1\" w:styleId=\"Normal\">" +
               "<w:name w:val=\"Normal\"/>" +
               "</w:style>" +
               "</w:styles>";
    }

    private static string BuildCoreProperties(string title)
    {
        var safeTitle = EscapeXml(string.IsNullOrWhiteSpace(title) ? "Seed Document" : title);
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
               "<cp:coreProperties xmlns:cp=\"http://schemas.openxmlformats.org/package/2006/metadata/core-properties\" xmlns:dc=\"http://purl.org/dc/elements/1.1/\" xmlns:dcterms=\"http://purl.org/dc/terms/\" xmlns:dcmitype=\"http://purl.org/dc/dcmitype/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
               $"<dc:title>{safeTitle}</dc:title>" +
               "<dc:creator>StaffSense Seed Data</dc:creator>" +
               "<cp:lastModifiedBy>StaffSense Seed Data</cp:lastModifiedBy>" +
               $"<dcterms:created xsi:type=\"dcterms:W3CDTF\">{timestamp}</dcterms:created>" +
               $"<dcterms:modified xsi:type=\"dcterms:W3CDTF\">{timestamp}</dcterms:modified>" +
               "</cp:coreProperties>";
    }

    private static string BuildAppProperties()
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
               "<Properties xmlns=\"http://schemas.openxmlformats.org/officeDocument/2006/extended-properties\" xmlns:vt=\"http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes\">" +
               "<Application>StaffSense Seed Generator</Application>" +
               "<DocSecurity>0</DocSecurity>" +
               "<ScaleCrop>false</ScaleCrop>" +
               "<Company>StaffSense</Company>" +
               "</Properties>";
    }

    private static string BuildDocumentXml(string title, IReadOnlyCollection<string> paragraphs)
    {
        var builder = new StringBuilder();
        builder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        builder.Append("<w:document xmlns:wpc=\"http://schemas.microsoft.com/office/word/2010/wordprocessingCanvas\" xmlns:mc=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:wp14=\"http://schemas.microsoft.com/office/word/2010/wordprocessingDrawing\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" xmlns:w14=\"http://schemas.microsoft.com/office/word/2010/wordml\" xmlns:wpg=\"http://schemas.microsoft.com/office/word/2010/wordprocessingGroup\" xmlns:wpi=\"http://schemas.microsoft.com/office/word/2010/wordprocessingInk\" xmlns:wne=\"http://schemas.microsoft.com/office/word/2006/wordml\" xmlns:wps=\"http://schemas.microsoft.com/office/word/2010/wordprocessingShape\" mc:Ignorable=\"w14 wp14\">");
        builder.Append("<w:body>");
        builder.Append("<w:p><w:r><w:t xml:space=\"preserve\">");
        builder.Append(EscapeXml(string.IsNullOrWhiteSpace(title) ? "Seed Document" : title));
        builder.Append("</w:t></w:r></w:p>");
        foreach (var paragraph in paragraphs)
        {
            if (string.IsNullOrWhiteSpace(paragraph))
            {
                builder.Append("<w:p/>");
                continue;
            }

            builder.Append("<w:p><w:r><w:t xml:space=\"preserve\">");
            builder.Append(EscapeXml(paragraph));
            builder.Append("</w:t></w:r></w:p>");
        }

        builder.Append("<w:sectPr><w:pgSz w:w=\"12240\" w:h=\"15840\"/><w:pgMar w:top=\"1440\" w:right=\"1440\" w:bottom=\"1440\" w:left=\"1440\" w:header=\"720\" w:footer=\"720\" w:gutter=\"0\"/><w:cols w:space=\"720\"/><w:docGrid w:linePitch=\"360\"/></w:sectPr>");
        builder.Append("</w:body></w:document>");
        return builder.ToString();
    }

    private static string BuildPdfContent(IReadOnlyList<string> lines)
    {
        var builder = new StringBuilder();
        builder.Append("BT /F1 18 Tf 72 730 Td ");
        var firstLine = lines.FirstOrDefault() ?? string.Empty;
        builder.Append('(').Append(firstLine).Append(") Tj ");
        foreach (var line in lines.Skip(1))
        {
            builder.Append("0 -24 Td (").Append(line).Append(") Tj ");
        }
        builder.Append("ET");
        return builder.ToString();
    }

    private static string EscapeXml(string value)
    {
        return string.IsNullOrEmpty(value) ? string.Empty : System.Security.SecurityElement.Escape(value) ?? string.Empty;
    }

    private static string EscapePdf(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }
}






