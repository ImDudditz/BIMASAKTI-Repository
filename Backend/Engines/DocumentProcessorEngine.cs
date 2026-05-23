using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace BimasaktiRepository.Backend.Engines
{
    public enum DocumentType
    {
        Word,
        Excel,
        PowerPoint,
        Pdf,
        Unknown
    }

    public class DocumentMetadata
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string FileSizeFormatted { get; set; } = string.Empty;
        public int PageOrSheetCount { get; set; } = 1;
        public string ExtractedText { get; set; } = string.Empty;
        public DocumentType DetectedType { get; set; } = DocumentType.Unknown;
    }

    public interface IDocumentProcessorEngine
    {
        byte[] CreateDocument(DocumentType type, string title, string content);
        string ReadDocumentText(string physicalPath);
        DocumentMetadata ExtractMetadata(string physicalPath);
        void UpdateDocument(string physicalPath, string newContent);
    }

    public class DocumentProcessorEngine : IDocumentProcessorEngine
    {
        public byte[] CreateDocument(DocumentType type, string title, string content)
        {
            using (var memoryStream = new MemoryStream())
            {
                switch (type)
                {
                    case DocumentType.Word:
                        GenerateWordDocx(memoryStream, content);
                        break;
                    case DocumentType.Excel:
                        GenerateExcelXlsx(memoryStream, content);
                        break;
                    case DocumentType.PowerPoint:
                        GeneratePowerPointPptx(memoryStream, content);
                        break;
                    case DocumentType.Pdf:
                        GeneratePdf(memoryStream, content);
                        break;
                    default:
                        throw new ArgumentException("Unsupported document type for creation.");
                }
                return memoryStream.ToArray();
            }
        }

        public string ReadDocumentText(string physicalPath)
        {
            if (!File.Exists(physicalPath))
            {
                throw new FileNotFoundException("Target file not found.", physicalPath);
            }

            var type = DetectType(physicalPath);
            switch (type)
            {
                case DocumentType.Word:
                    return ReadWordText(physicalPath);
                case DocumentType.Excel:
                    return ReadExcelText(physicalPath);
                case DocumentType.PowerPoint:
                    return ReadPowerPointText(physicalPath);
                case DocumentType.Pdf:
                    return ReadPdfText(physicalPath);
                default:
                    // Muted/fallback to simple text reading for other/txt types
                    return File.ReadAllText(physicalPath, Encoding.UTF8);
            }
        }

        public DocumentMetadata ExtractMetadata(string physicalPath)
        {
            if (!File.Exists(physicalPath))
            {
                throw new FileNotFoundException("Target file not found.", physicalPath);
            }

            var fileInfo = new FileInfo(physicalPath);
            var type = DetectType(physicalPath);
            var text = ReadDocumentText(physicalPath);

            var metadata = new DocumentMetadata
            {
                Title = Path.GetFileNameWithoutExtension(physicalPath),
                Author = "Bimasakti System Engine",
                FileSizeFormatted = FormatBytes(fileInfo.Length),
                ExtractedText = text.Length > 200 ? text.Substring(0, 200) + "..." : text,
                DetectedType = type
            };

            // Custom metrics based on type
            if (type == DocumentType.Excel)
            {
                metadata.PageOrSheetCount = 1; // Default basic sheet
            }
            else if (type == DocumentType.Word || type == DocumentType.Pdf)
            {
                // Guess page counts based on word count densities
                int words = text.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
                metadata.PageOrSheetCount = Math.Max(1, (int)Math.Ceiling(words / 300.0));
            }

            return metadata;
        }

        public void UpdateDocument(string physicalPath, string newContent)
        {
            if (!File.Exists(physicalPath))
            {
                throw new FileNotFoundException("Target file not found to update.", physicalPath);
            }

            var type = DetectType(physicalPath);
            var title = Path.GetFileNameWithoutExtension(physicalPath);
            
            // Re-generate file contents with new parameters (standard update pattern for compiled formats)
            byte[] updatedBytes = CreateDocument(type, title, newContent);
            File.WriteAllBytes(physicalPath, updatedBytes);
        }

        // --- NATIVE FILE DETECTOR ---
        private DocumentType DetectType(string physicalPath)
        {
            var ext = Path.GetExtension(physicalPath).ToLowerInvariant();
            switch (ext)
            {
                case ".docx": return DocumentType.Word;
                case ".xlsx": return DocumentType.Excel;
                case ".pptx": return DocumentType.PowerPoint;
                case ".pdf": return DocumentType.Pdf;
                default: return DocumentType.Unknown;
            }
        }

        // --- WORD (.docx) GENERATOR & PARSER ---
        private void GenerateWordDocx(Stream stream, string textContent)
        {
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, true))
            {
                // 1. [Content_Types].xml
                var contentTypesEntry = archive.CreateEntry("[Content_Types].xml");
                using (var writer = new StreamWriter(contentTypesEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/></Types>");
                }

                // 2. _rels/.rels
                var relsEntry = archive.CreateEntry("_rels/.rels");
                using (var writer = new StreamWriter(relsEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
                }

                // 3. word/document.xml
                var docEntry = archive.CreateEntry("word/document.xml");
                using (var writer = new StreamWriter(docEntry.Open(), Encoding.UTF8))
                {
                    writer.Write($"<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\"?><w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body><w:p><w:r><w:t>{XmlEscape(textContent)}</w:t></w:r></w:p></w:body></w:document>");
                }
            }
        }

        private string ReadWordText(string physicalPath)
        {
            var textBuilder = new StringBuilder();
            using (var archive = ZipFile.OpenRead(physicalPath))
            {
                var docEntry = archive.GetEntry("word/document.xml");
                if (docEntry != null)
                {
                    using (var stream = docEntry.Open())
                    using (var reader = XmlReader.Create(stream))
                    {
                        while (reader.Read())
                        {
                            if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "t")
                            {
                                textBuilder.Append(reader.ReadElementContentAsString());
                                textBuilder.Append(" ");
                            }
                        }
                    }
                }
            }
            return textBuilder.ToString().Trim();
        }

        // --- EXCEL (.xlsx) GENERATOR & PARSER ---
        private void GenerateExcelXlsx(Stream stream, string cellContent)
        {
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, true))
            {
                // 1. [Content_Types].xml
                var contentTypesEntry = archive.CreateEntry("[Content_Types].xml");
                using (var writer = new StreamWriter(contentTypesEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/></Types>");
                }

                // 2. _rels/.rels
                var relsEntry = archive.CreateEntry("_rels/.rels");
                using (var writer = new StreamWriter(relsEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
                }

                // 3. xl/workbook.xml
                var workbookEntry = archive.CreateEntry("xl/workbook.xml");
                using (var writer = new StreamWriter(workbookEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"Sheet1\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
                }

                // 4. xl/_rels/workbook.xml.rels
                var workbookRelsEntry = archive.CreateEntry("xl/_rels/workbook.xml.rels");
                using (var writer = new StreamWriter(workbookRelsEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/></Relationships>");
                }

                // 5. xl/worksheets/sheet1.xml
                var sheetEntry = archive.CreateEntry("xl/worksheets/sheet1.xml");
                using (var writer = new StreamWriter(sheetEntry.Open(), Encoding.UTF8))
                {
                    writer.Write($"<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData><row r=\"1\"><c r=\"A1\" t=\"inlineStr\"><is><t>{XmlEscape(cellContent)}</t></is></c></row></sheetData></worksheet>");
                }
            }
        }

        private string ReadExcelText(string physicalPath)
        {
            var textBuilder = new StringBuilder();
            using (var archive = ZipFile.OpenRead(physicalPath))
            {
                var sheetEntry = archive.GetEntry("xl/worksheets/sheet1.xml");
                if (sheetEntry != null)
                {
                    using (var stream = sheetEntry.Open())
                    using (var reader = XmlReader.Create(stream))
                    {
                        while (reader.Read())
                        {
                            if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "t")
                            {
                                textBuilder.Append(reader.ReadElementContentAsString());
                                textBuilder.Append(" ");
                            }
                        }
                    }
                }
            }
            return textBuilder.ToString().Trim();
        }

        // --- POWERPOINT (.pptx) GENERATOR & PARSER ---
        private void GeneratePowerPointPptx(Stream stream, string textContent)
        {
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, true))
            {
                // 1. [Content_Types].xml
                var contentTypesEntry = archive.CreateEntry("[Content_Types].xml");
                using (var writer = new StreamWriter(contentTypesEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/ppt/presentation.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.presentationml.presentation.main+xml\"/><Override PartName=\"/ppt/slides/slide1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.presentationml.slide+xml\"/></Types>");
                }

                // 2. _rels/.rels
                var relsEntry = archive.CreateEntry("_rels/.rels");
                using (var writer = new StreamWriter(relsEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"ppt/presentation.xml\"/></Relationships>");
                }

                // 3. ppt/presentation.xml
                var presentationEntry = archive.CreateEntry("ppt/presentation.xml");
                using (var writer = new StreamWriter(presentationEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\"?><p:presentation xmlns:p=\"http://schemas.openxmlformats.org/presentationml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><p:sldIdLst><p:sldId id=\"256\" r:id=\"rId1\"/></p:sldIdLst></p:presentation>");
                }

                // 4. ppt/_rels/presentation.xml.rels
                var presentationRelsEntry = archive.CreateEntry("ppt/_rels/presentation.xml.rels");
                using (var writer = new StreamWriter(presentationRelsEntry.Open(), Encoding.UTF8))
                {
                    writer.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/slide\" Target=\"slides/slide1.xml\"/></Relationships>");
                }

                // 5. ppt/slides/slide1.xml
                var slideEntry = archive.CreateEntry("ppt/slides/slide1.xml");
                using (var writer = new StreamWriter(slideEntry.Open(), Encoding.UTF8))
                {
                    writer.Write($"<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\"?><p:sld xmlns:p=\"http://schemas.openxmlformats.org/presentationml/2006/main\" xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\"><p:cSld><p:spTree><p:nvGrpSpPr><p:cNvPr id=\"1\" name=\"\"/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr><p:grpSpPr/><p:sp><p:nvSpPr><p:cNvPr id=\"2\" name=\"Title\"/><p:cNvSpPr/><p:nvPr/></p:nvSpPr><p:spPr/><p:txBody><a:bodyPr/><a:lstStyle/><a:p><a:r><a:t>{XmlEscape(textContent)}</a:t></a:r></a:p></p:txBody></p:sp></p:spTree></p:cSld></p:sld>");
                }
            }
        }

        private string ReadPowerPointText(string physicalPath)
        {
            var textBuilder = new StringBuilder();
            using (var archive = ZipFile.OpenRead(physicalPath))
            {
                var slideEntry = archive.GetEntry("ppt/slides/slide1.xml");
                if (slideEntry != null)
                {
                    using (var stream = slideEntry.Open())
                    using (var reader = XmlReader.Create(stream))
                    {
                        while (reader.Read())
                        {
                            if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "t")
                            {
                                textBuilder.Append(reader.ReadElementContentAsString());
                                textBuilder.Append(" ");
                            }
                        }
                    }
                }
            }
            return textBuilder.ToString().Trim();
        }

        // --- PDF GENERATOR & STREAM SCANNER PARSER ---
        private void GeneratePdf(Stream stream, string textContent)
        {
            var writer = new StreamWriter(stream, Encoding.ASCII);
            
            // Collect text stream content
            var escapedText = textContent.Replace("(", "\\(").Replace(")", "\\)");
            var textStreamBytes = Encoding.ASCII.GetBytes($"BT\n/F1 12 Tf\n70 700 Td\n({escapedText}) Tj\nET");
            var streamLength = textStreamBytes.Length;

            // Maintain offsets of elements for XRef table
            var offsets = new long[5];

            // 1. Header
            writer.Write("%PDF-1.4\n");
            writer.Flush();

            // Object 1: Catalog
            offsets[0] = stream.Position;
            writer.Write("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
            writer.Flush();

            // Object 2: Pages list
            offsets[1] = stream.Position;
            writer.Write("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");
            writer.Flush();

            // Object 3: Main Page
            offsets[2] = stream.Position;
            writer.Write("3 0 obj\n<< /Type /Page /Parent 2 0 R /Resources << /Font << /F1 4 0 R >> >> /MediaBox [0 0 612 792] /Contents 5 0 R >>\nendobj\n");
            writer.Flush();

            // Object 4: Font mapping
            offsets[3] = stream.Position;
            writer.Write("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\nendobj\n");
            writer.Flush();

            // Object 5: Content stream object
            offsets[4] = stream.Position;
            writer.Write($"5 0 obj\n<< /Length {streamLength} >>\nstream\n");
            writer.Flush();
            stream.Write(textStreamBytes, 0, textStreamBytes.Length);
            stream.Flush();
            writer.Write("\nendstream\nendobj\n");
            writer.Flush();

            // Xref block
            var startXref = stream.Position;
            writer.Write("xref\n0 6\n0000000000 65535 f \n");
            for (int i = 0; i < 5; i++)
            {
                writer.Write($"{offsets[i]:D10} 00000 n \n");
            }
            writer.Flush();

            // Trailer & EOF signature
            writer.Write($"trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n{startXref}\n%%EOF\n");
            writer.Flush();
        }

        private string ReadPdfText(string physicalPath)
        {
            var textBuilder = new StringBuilder();
            var rawText = File.ReadAllText(physicalPath, Encoding.ASCII);

            // PDFs contain string tokens inside parentheses inside text object streams, e.g. (My text) Tj
            var matches = Regex.Matches(rawText, @"\(([^)]*)\)\s*Tj");
            foreach (Match match in matches)
            {
                var matchVal = match.Groups[1].Value;
                // Unescape standard parentheses
                matchVal = matchVal.Replace("\\(", "(").Replace("\\)", ")");
                textBuilder.Append(matchVal);
                textBuilder.Append(" ");
            }

            // Fallback: If no Tj text tags were matched, scan inside raw stream block
            if (textBuilder.Length == 0)
            {
                var streamMatches = Regex.Matches(rawText, @"stream[\r\n]+(.*?)[\r\n]+endstream", RegexOptions.Singleline);
                foreach (Match sm in streamMatches)
                {
                    var streamContent = sm.Groups[1].Value;
                    var literalMatches = Regex.Matches(streamContent, @"\((.*?)\)");
                    foreach (Match lm in literalMatches)
                    {
                        textBuilder.Append(lm.Groups[1].Value).Append(" ");
                    }
                }
            }

            return textBuilder.ToString().Trim();
        }

        // --- HELPER STRINGS UTILS ---
        private string XmlEscape(string text)
        {
            return System.Security.SecurityElement.Escape(text);
        }

        private string FormatBytes(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
