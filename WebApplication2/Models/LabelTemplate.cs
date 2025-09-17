using System;
using System.Collections.Generic;

namespace WebApplication2.Models
{
    public class LabelTemplate
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string TemplateName { get; set; }
        public string JsonData { get; set; }
    }

    // Parsed structure from JsonData
    public class CanvasTemplate
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public string Background { get; set; } = "#FFFFFF";
        public List<CanvasObject> Objects { get; set; } = new();
    }

    public class CanvasObject
    {
        public string Type { get; set; }   // "text" or "barcode"
        public string Text { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int FontSize { get; set; } = 16;

        // Barcode-specific
        public string Value { get; set; }
        public string BarcodeType { get; set; }
        public int Width { get; set; } = 200;
        public int Height { get; set; } = 80;
    }
}
