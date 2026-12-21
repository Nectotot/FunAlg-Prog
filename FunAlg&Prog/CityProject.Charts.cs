using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FunAlg_Prog;

public partial class CityProject
{
    // ===== Графики (Визуализатор) =====
    private void DrawAlignedText(
        Canvas canvas,
        double x,
        double y,
        double width,
        string text,
        string colorHex,
        double fontSize = 11,
        bool bold = false,
        TextAlignment alignment = TextAlignment.Center)
    {
        TextBlock label = new TextBlock
        {
            Text = text,
            Width = width,
            TextAlignment = alignment,
            Foreground = BrushFromHex(colorHex),
            FontSize = fontSize,
            FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal
        };

        Canvas.SetLeft(label, x);
        Canvas.SetTop(label, y);
        canvas.Children.Add(label);
    }

    private void DrawResidentsBarChart(
        Canvas canvas,
        double cardX,
        double cardY,
        double cardW,
        double cardH,
        int[] residents)
    {
        DrawRect(canvas, cardX, cardY, cardW, cardH, "#111B2E", "#334155", 1.2, 10);
        DrawAlignedText(canvas, cardX, cardY + 12, cardW, "Жители по модулям", "#F1F5F9", 14, true);

        double plotLeft = cardX + 52;
        double plotRight = cardX + cardW - 20;
        double plotTop = cardY + 52;
        double plotBottom = cardY + cardH - 50;
        double plotW = plotRight - plotLeft;
        double plotH = plotBottom - plotTop;

        DrawAlignedText(canvas, cardX + 8, plotTop - 22, 60, "чел.", "#94A3B8", 10, false, TextAlignment.Left);
        DrawAlignedText(canvas, plotLeft, cardY + cardH - 22, plotW, "Модули", "#94A3B8", 10);

        int maxRes = 1;
        int maxIdx = 0;
        for (int i = 0; i < residents.Length; i++)
        {
            if (residents[i] > maxRes)
            {
                maxRes = residents[i];
                maxIdx = i;
            }
        }

        double yMax = Math.Ceiling(maxRes * 1.15 / 10.0) * 10.0;
        if (yMax < 10)
        {
            yMax = 10;
        }

        int gridSteps = 4;
        for (int s = 0; s <= gridSteps; s++)
        {
            double ratio = (double)s / gridSteps;
            double gy = plotBottom - ratio * plotH;
            double val = ratio * yMax;

            DrawLine(canvas, plotLeft, gy, plotRight, gy, s == 0 ? "#64748B" : "#1E293B", s == 0 ? 1.5 : 1.0);
            DrawAlignedText(canvas, cardX + 4, gy - 8, 42, $"{val:0}", "#94A3B8", 10, false, TextAlignment.Right);
        }

        DrawLine(canvas, plotLeft, plotTop, plotLeft, plotBottom, "#64748B", 1.5);

        int count = Math.Max(1, residents.Length);
        double slotW = plotW / count;
        double barW = Math.Min(38, slotW * 0.58);

        for (int i = 0; i < residents.Length; i++)
        {
            double barH = (residents[i] / yMax) * plotH;
            double barX = plotLeft + i * slotW + (slotW - barW) / 2.0;
            double barY = plotBottom - barH;

            string fill = i == maxIdx ? "#38BDF8" : "#0284C7";
            string stroke = i == maxIdx ? "#BAE6FD" : "#38BDF8";

            DrawRect(canvas, barX, barY, barW, barH, fill, stroke, 1.2, 4);
            DrawAlignedText(canvas, barX - 8, barY - 18, barW + 16, $"{residents[i]}", "#E0F2FE", 11, true);
            DrawAlignedText(canvas, barX - 8, plotBottom + 6, barW + 16, $"М-{i + 1}", "#CBD5E1", 11);
        }
    }

    private void DrawEnergyLineChart(
        Canvas canvas,
        double cardX,
        double cardY,
        double cardW,
        double cardH,
        double[,] energy)
    {
        DrawRect(canvas, cardX, cardY, cardW, cardH, "#111B2E", "#334155", 1.2, 10);
        DrawAlignedText(canvas, cardX, cardY + 12, cardW, "Расход энергии базы за год", "#F1F5F9", 14, true);

        double[] monthly = SumByColumns(energy);
        int peakIdx = ArgMax(monthly);

        double plotLeft = cardX + 62;
        double plotRight = cardX + cardW - 22;
        double plotTop = cardY + 52;
        double plotBottom = cardY + cardH - 50;
        double plotW = plotRight - plotLeft;
        double plotH = plotBottom - plotTop;

        DrawAlignedText(canvas, cardX + 8, plotTop - 22, 60, "кВт·ч", "#94A3B8", 10, false, TextAlignment.Left);
        DrawAlignedText(canvas, plotLeft, cardY + cardH - 22, plotW, "Месяцы", "#94A3B8", 10);

        double maxVal = 1;
        for (int i = 0; i < monthly.Length; i++)
        {
            if (monthly[i] > maxVal)
            {
                maxVal = monthly[i];
            }
        }

        double yMax = Math.Ceiling(maxVal * 1.15 / 1000.0) * 1000.0;
        if (yMax < 100)
        {
            yMax = Math.Ceiling(maxVal * 1.15 / 10.0) * 10.0;
        }

        int gridSteps = 4;
        for (int s = 0; s <= gridSteps; s++)
        {
            double ratio = (double)s / gridSteps;
            double gy = plotBottom - ratio * plotH;
            double val = ratio * yMax;

            DrawLine(canvas, plotLeft, gy, plotRight, gy, s == 0 ? "#64748B" : "#1E293B", s == 0 ? 1.5 : 1.0);
            DrawAlignedText(canvas, cardX + 4, gy - 8, 52, $"{val:0}", "#94A3B8", 10, false, TextAlignment.Right);
        }

        DrawLine(canvas, plotLeft, plotTop, plotLeft, plotBottom, "#64748B", 1.5);

        int count = monthly.Length;
        double stepX = count > 1 ? plotW / (count - 1) : 0;
        Polyline polyline = new Polyline
        {
            Stroke = BrushFromHex("#22D3EE"),
            StrokeThickness = 2.4
        };

        Point[] pts = new Point[count];
        for (int i = 0; i < count; i++)
        {
            double px = plotLeft + i * stepX;
            double py = plotBottom - (monthly[i] / yMax) * plotH;
            pts[i] = new Point(px, py);
            polyline.Points.Add(pts[i]);
        }

        canvas.Children.Add(polyline);

        for (int i = 0; i < count; i++)
        {
            bool isPeak = i == peakIdx;
            DrawCircle(canvas, pts[i].X, pts[i].Y, isPeak ? 4.8 : 3.4, isPeak ? "#F43F5E" : "#38BDF8", "#0F172A", 1.2);

            string mLabel = i < MonthNames.Length ? MonthNames[i] : $"{i + 1}";
            DrawAlignedText(canvas, pts[i].X - 15, plotBottom + 6, 30, mLabel, isPeak ? "#FDA4AF" : "#CBD5E1", 9.5, isPeak);

            if (isPeak)
            {
                double badgeCenterX = Math.Clamp(pts[i].X, plotLeft + 36, plotRight - 36);
                DrawAlignedText(canvas, badgeCenterX - 42, pts[i].Y - 22, 84, $"Пик: {monthly[i]:0}", "#FDA4AF", 10.5, true);
            }
        }
    }

    public void ShowCharts(Canvas chartCanvas, int[] residents, double[,] energy)
    {
        chartCanvas.Children.Clear();

        double width = chartCanvas.ActualWidth > 100 ? chartCanvas.ActualWidth : (chartCanvas.Width > 100 ? chartCanvas.Width : 860);
        double height = chartCanvas.ActualHeight > 100 ? chartCanvas.ActualHeight : (chartCanvas.Height > 100 ? chartCanvas.Height : 420);

        DrawRect(chartCanvas, 0, 0, width, height, "#070B1A");

        double margin = 16;
        double gap = 16;
        double cardW = (width - margin * 2 - gap) / 2.0;
        double cardH = height - margin * 2;

        DrawResidentsBarChart(chartCanvas, margin, margin, cardW, cardH, residents);
        DrawEnergyLineChart(chartCanvas, margin + cardW + gap, margin, cardW, cardH, energy);
    }

    public void SaveCanvasToPng(Canvas canvas, string filePath)
    {
        double width = canvas.ActualWidth > 0 ? canvas.ActualWidth : (canvas.Width > 0 ? canvas.Width : 860);
        double height = canvas.ActualHeight > 0 ? canvas.ActualHeight : (canvas.Height > 0 ? canvas.Height : 420);

        if (canvas.ActualWidth <= 0 || canvas.ActualHeight <= 0)
        {
            Size size = new Size(width, height);
            canvas.Measure(size);
            canvas.Arrange(new Rect(size));
            canvas.UpdateLayout();
        }

        RenderTargetBitmap rtb = new RenderTargetBitmap(
            (int)Math.Ceiling(width),
            (int)Math.Ceiling(height),
            96,
            96,
            PixelFormats.Pbgra32);

        rtb.Render(canvas);

        PngBitmapEncoder encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(rtb));

        string? dir = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(filePath));
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        using FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        encoder.Save(fs);
    }
}
