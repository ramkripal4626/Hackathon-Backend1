using Newtonsoft.Json;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using SkiaSharp;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public class CanvasRenderer
    {
        private readonly BarcodeRenderer _barcodeRenderer;

        public CanvasRenderer(BarcodeRenderer barcodeRenderer)
        {
            _barcodeRenderer = barcodeRenderer;
        }

        public byte[] RenderToPdf(string jsonData)
        {
            var template = JsonConvert.DeserializeObject<CanvasTemplate>(jsonData);
            using var doc = new PdfDocument();
            var page = doc.AddPage();
            page.Width = template.Width;
            page.Height = template.Height;

            using var gfx = XGraphics.FromPdfPage(page);

            // Draw background
            var bgColor = XColor.FromArgb(255, 255, 255); // fallback white
            if (!string.IsNullOrWhiteSpace(template.Background))
            {
                try { bgColor = XColor.FromName(template.Background); } catch { }
            }
            gfx.DrawRectangle(new XSolidBrush(bgColor), 0, 0, template.Width, template.Height);

            foreach (var obj in template.Objects)
            {
                if (obj.Type == "text")
                {
                    var font = new XFont("Arial", obj.FontSize);
                    gfx.DrawString(obj.Text ?? "", font, XBrushes.Black, obj.X, obj.Y);
                }
                else if (obj.Type == "barcode")
                {
                    var barcodeBmp = _barcodeRenderer.GenerateBarcode(
                        obj.Value ?? "EMPTY",
                        obj.BarcodeType ?? "CODE_128",
                        obj.Width,
                        obj.Height
                    );

                    using var ms = new MemoryStream();
                    barcodeBmp.Encode(ms, SKEncodedImageFormat.Png, 100);
                    ms.Seek(0, SeekOrigin.Begin);

                    var xImg = XImage.FromStream(() => ms);
                    gfx.DrawImage(xImg, obj.X, obj.Y, obj.Width, obj.Height);
                }
            }

            using var output = new MemoryStream();
            doc.Save(output, false);
            return output.ToArray();
        }
    }
}
