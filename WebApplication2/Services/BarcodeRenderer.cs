using SkiaSharp;
using ZXing;
using ZXing.Common;
using System.Runtime.InteropServices;

namespace WebApplication2.Services
{
    public class BarcodeRenderer
    {
        // Generates an SKBitmap containing the barcode.
        public SKBitmap GenerateBarcode(string value, string barcodeType, int width, int height)
        {
            var writer = new BarcodeWriterPixelData
            {
                Format = barcodeType?.ToUpperInvariant() switch
                {
                    "QR_CODE" => BarcodeFormat.QR_CODE,
                    "EAN_13" => BarcodeFormat.EAN_13,
                    "CODE_39" => BarcodeFormat.CODE_39,
                    _ => BarcodeFormat.CODE_128
                },
                Options = new EncodingOptions
                {
                    Width = Math.Max(1, width),
                    Height = Math.Max(1, height),
                    Margin = 1
                }
            };

            var pixelData = writer.Write(value ?? "");

            // create SKBitmap and copy raw pixel bytes
            var bmp = new SKBitmap(pixelData.Width, pixelData.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
            // pixelData.Pixels is a byte[] in BGRA or RGBA depending on ZXing build.
            // Copy into SKBitmap's pixel buffer
            IntPtr dest = bmp.GetPixels(); // returns IntPtr to pixel buffer
            Marshal.Copy(pixelData.Pixels, 0, dest, pixelData.Pixels.Length);

            return bmp;
        }
    }
}
