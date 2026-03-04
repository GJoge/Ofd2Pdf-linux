// Ofd2Pdf - Convert OFD files to PDF
// Based on: https://github.com/taurusxin/Ofd2Pdf
// Modifications: Removed Windows GUI, focused on Linux CLI
// Original Copyright (c) 2024 TaurusXin
// Modified Copyright (c) 2026 GJoge
// Licensed under MIT License

using Spire.Pdf.Conversion;
using System;
using System.IO;

namespace Ofd2Pdf.Cli
{
    public enum ConvertResult
    {
        Successful,
        Failed
    }

    public class Converter
    {
        public ConvertResult ConvertToPdf(string input, string output)
        {
            Console.WriteLine($"Converting: {input} -> {output}");

            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(output))
            {
                Console.WriteLine("Error: Input or output path is null or empty");
                return ConvertResult.Failed;
            }

            if (!File.Exists(input))
            {
                Console.WriteLine($"Error: Input file not found: {input}");
                return ConvertResult.Failed;
            }

            try
            {
                OfdConverter converter = new OfdConverter(input);
                converter.ToPdf(output);
                return ConvertResult.Successful;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                    Console.WriteLine($"Inner stack trace: {ex.InnerException.StackTrace}");
                }
                return ConvertResult.Failed;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                ShowUsage();
                Environment.Exit(1);
            }

            Converter converter = new Converter();
            bool hasFailed = false;

            for (int i = 0; i < args.Length; i++)
            {
                string file = args[i];

                if (!File.Exists(file))
                {
                    Console.WriteLine($"[Failed]: File not found - {file}");
                    hasFailed = true;
                    continue;
                }

                // Check if file has .ofd extension (case insensitive)
                if (!file.EndsWith(".ofd", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"[Warning]: File does not have .ofd extension: {file}");
                }

                string pdfName = Path.ChangeExtension(file, ".pdf");

                var result = converter.ConvertToPdf(file, pdfName);

                if (result == ConvertResult.Failed)
                {
                    Console.WriteLine($"[Failed]: {file}");
                    hasFailed = true;
                }
                else
                {
                    Console.WriteLine($"[Success]: {file} -> {pdfName}");
                }
            }

            Environment.Exit(hasFailed ? 1 : 0);
        }

        static void ShowUsage()
        {
            Console.WriteLine("Ofd2Pdf - Convert OFD files to PDF");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  Ofd2Pdf.Cli <ofd-file1> [ofd-file2] [ofd-file3] ...");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("  Ofd2Pdf.Cli document.ofd");
            Console.WriteLine("  Ofd2Pdf.Cli doc1.ofd doc2.ofd doc3.ofd");
            Console.WriteLine();
            Console.WriteLine("Output PDF files will be saved with the same name but .pdf extension.");
        }
    }
}
