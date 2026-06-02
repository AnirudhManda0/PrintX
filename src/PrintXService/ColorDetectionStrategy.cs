using System;
using System.Globalization;
using PrintXCore;

namespace PrintXService
{
    internal static class ColorDetectionStrategy
    {
        internal const long DefaultBytesPerPageThreshold = 200000;

        internal static DetectionResult Classify(PrintJob rawJob, long bytesPerPageThreshold = DefaultBytesPerPageThreshold)
        {
            if (rawJob == null)
            {
                throw new ArgumentNullException(nameof(rawJob));
            }

            string printType;
            if (TryClassifyFromColorField(rawJob.RawColor, out printType))
            {
                return new DetectionResult
                {
                    PrintType = printType,
                    NeedsReview = rawJob.NeedsReview,
                    DetectionLayer = 1
                };
            }

            if (rawJob.Pages > 0 && rawJob.JobSizeBytes > 0)
            {
                var bytesPerPage = rawJob.JobSizeBytes / rawJob.Pages;
                return new DetectionResult
                {
                    PrintType = bytesPerPage > bytesPerPageThreshold ? "color" : "black_and_white",
                    NeedsReview = true,
                    DetectionLayer = 2
                };
            }

            return new DetectionResult
            {
                PrintType = "black_and_white",
                NeedsReview = true,
                DetectionLayer = 3
            };
        }

        private static bool TryClassifyFromColorField(string rawColor, out string printType)
        {
            printType = null;
            if (string.IsNullOrWhiteSpace(rawColor))
            {
                return false;
            }

            var value = rawColor.Trim();
            bool boolValue;
            if (bool.TryParse(value, out boolValue))
            {
                printType = boolValue ? "color" : "black_and_white";
                return true;
            }

            int numericValue;
            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out numericValue))
            {
                printType = numericValue > 1 ? "color" : "black_and_white";
                return true;
            }

            var normalized = Normalize(value);
            switch (normalized)
            {
                case "color":
                case "colour":
                case "rgb":
                case "fullcolor":
                case "fullcolour":
                case "true":
                case "yes":
                    printType = "color";
                    return true;
                case "blackandwhite":
                case "blackwhite":
                case "black":
                case "bw":
                case "mono":
                case "monochrome":
                case "grayscale":
                case "greyscale":
                case "false":
                case "no":
                    printType = "black_and_white";
                    return true;
                default:
                    return false;
            }
        }

        private static string Normalize(string value)
        {
            return value
                .Replace(" ", string.Empty)
                .Replace("_", string.Empty)
                .Replace("-", string.Empty)
                .Trim()
                .ToLowerInvariant();
        }
    }

    internal sealed class DetectionResult
    {
        public string PrintType { get; set; }
        public bool NeedsReview { get; set; }
        public int DetectionLayer { get; set; }
    }
}
