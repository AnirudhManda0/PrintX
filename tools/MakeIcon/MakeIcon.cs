// MakeIcon.cs — Converts a PNG to a multi-size ICO file
// Usage: MakeIcon.exe <input.png> <output.ico>
// Creates ICO with 16x16, 32x32, 48x48, 256x256 embedded PNGs

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class MakeIcon
{
    static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: MakeIcon.exe <input.png> <output.ico>");
            return 1;
        }

        string inputPath = args[0];
        string outputPath = args[1];

        if (!File.Exists(inputPath))
        {
            Console.WriteLine("Input file not found: " + inputPath);
            return 1;
        }

        try
        {
            int[] sizes = { 16, 32, 48, 256 };
            byte[][] pngData = new byte[sizes.Length][];

            using (var source = new Bitmap(inputPath))
            {
                for (int i = 0; i < sizes.Length; i++)
                {
                    int size = sizes[i];
                    using (var resized = new Bitmap(size, size, PixelFormat.Format32bppArgb))
                    {
                        using (var g = Graphics.FromImage(resized))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.SmoothingMode = SmoothingMode.HighQuality;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.CompositingQuality = CompositingQuality.HighQuality;
                            g.DrawImage(source, 0, 0, size, size);
                        }

                        using (var ms = new MemoryStream())
                        {
                            resized.Save(ms, ImageFormat.Png);
                            pngData[i] = ms.ToArray();
                        }
                    }

                    Console.WriteLine("  Created {0}x{0} image ({1} bytes)", size, pngData[i].Length);
                }
            }

            // Write ICO file
            using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            using (var writer = new BinaryWriter(fs))
            {
                int imageCount = sizes.Length;

                // ICO Header (6 bytes)
                writer.Write((short)0);      // Reserved
                writer.Write((short)1);      // Type: 1 = ICO
                writer.Write((short)imageCount);

                // Calculate offsets: header (6) + directory entries (imageCount * 16)
                int dataOffset = 6 + (imageCount * 16);

                // Write directory entries (16 bytes each)
                for (int i = 0; i < imageCount; i++)
                {
                    byte widthByte = (byte)(sizes[i] >= 256 ? 0 : sizes[i]);
                    byte heightByte = (byte)(sizes[i] >= 256 ? 0 : sizes[i]);

                    writer.Write(widthByte);        // Width (0 = 256)
                    writer.Write(heightByte);       // Height (0 = 256)
                    writer.Write((byte)0);          // Color count (0 for 32bpp)
                    writer.Write((byte)0);          // Reserved
                    writer.Write((short)1);         // Color planes
                    writer.Write((short)32);        // Bits per pixel
                    writer.Write(pngData[i].Length); // Size of image data
                    writer.Write(dataOffset);       // Offset to image data

                    dataOffset += pngData[i].Length;
                }

                // Write image data
                for (int i = 0; i < imageCount; i++)
                {
                    writer.Write(pngData[i]);
                }
            }

            var fileInfo = new FileInfo(outputPath);
            Console.WriteLine("\nICO file created: {0} ({1:N0} bytes)", outputPath, fileInfo.Length);
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return 1;
        }
    }
}
