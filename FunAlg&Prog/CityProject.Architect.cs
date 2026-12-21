using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FunAlg_Prog;

public partial class CityProject
{
    // ===== Дома и окна (Архитектор) =====
    private static Brush BrushFromHex(string colorHex)
    {
        return (Brush)new BrushConverter().ConvertFromString(colorHex)!;
    }

    public void DrawRect(
        Canvas canvas,
        double x,
        double y,
        double width,
        double height,
        string colorHex,
        string? strokeHex = null,
        double strokeThickness = 0,
        double radius = 0)
    {
        Rectangle rect = new Rectangle
        {
            Width = Math.Max(0, width),
            Height = Math.Max(0, height),
            Fill = BrushFromHex(colorHex),
            RadiusX = radius,
            RadiusY = radius
        };

        if (strokeHex is not null && strokeThickness > 0)
        {
            rect.Stroke = BrushFromHex(strokeHex);
            rect.StrokeThickness = strokeThickness;
        }

        Canvas.SetLeft(rect, x);
        Canvas.SetTop(rect, y);
        canvas.Children.Add(rect);
    }

    public void DrawCircle(
        Canvas canvas,
        double centerX,
        double centerY,
        double radius,
        string colorHex,
        string? strokeHex = null,
        double strokeThickness = 0)
    {
        Ellipse ellipse = new Ellipse
        {
            Width = radius * 2,
            Height = radius * 2,
            Fill = BrushFromHex(colorHex)
        };

        if (strokeHex is not null && strokeThickness > 0)
        {
            ellipse.Stroke = BrushFromHex(strokeHex);
            ellipse.StrokeThickness = strokeThickness;
        }

        Canvas.SetLeft(ellipse, centerX - radius);
        Canvas.SetTop(ellipse, centerY - radius);
        canvas.Children.Add(ellipse);
    }

    public void DrawEllipse(
        Canvas canvas,
        double x,
        double y,
        double width,
        double height,
        string? fillHex,
        string? strokeHex = null,
        double strokeThickness = 0)
    {
        Ellipse ellipse = new Ellipse
        {
            Width = width,
            Height = height,
            Fill = fillHex is null ? Brushes.Transparent : BrushFromHex(fillHex)
        };

        if (strokeHex is not null && strokeThickness > 0)
        {
            ellipse.Stroke = BrushFromHex(strokeHex);
            ellipse.StrokeThickness = strokeThickness;
        }

        Canvas.SetLeft(ellipse, x);
        Canvas.SetTop(ellipse, y);
        canvas.Children.Add(ellipse);
    }

    public void DrawLine(
        Canvas canvas,
        double x1,
        double y1,
        double x2,
        double y2,
        string colorHex,
        double thickness = 2)
    {
        Line line = new Line
        {
            X1 = x1,
            Y1 = y1,
            X2 = x2,
            Y2 = y2,
            Stroke = BrushFromHex(colorHex),
            StrokeThickness = thickness
        };

        canvas.Children.Add(line);
    }

    public void DrawText(
        Canvas canvas,
        double x,
        double y,
        string text,
        string colorHex,
        double fontSize = 12,
        bool bold = false)
    {
        TextBlock label = new TextBlock
        {
            Text = text,
            Foreground = BrushFromHex(colorHex),
            FontSize = fontSize,
            FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal
        };

        Canvas.SetLeft(label, x);
        Canvas.SetTop(label, y);
        canvas.Children.Add(label);
    }

    public void DrawSpaceBackdrop(Canvas canvas, double width, double height, double groundY)
    {
        DrawRect(canvas, 0, 0, width, height, "#070B1A");

        Random starRnd = new Random(Team * 31 + 7);
        for (int i = 0; i < 65; i++)
        {
            double sx = starRnd.NextDouble() * (width - 16) + 8;
            double sy = starRnd.NextDouble() * (groundY - 40) + 8;
            double r = starRnd.NextDouble() < 0.25 ? 2.0 : 1.1;
            string starColor = starRnd.NextDouble() < 0.3 ? "#BAE6FD" : "#E2E8F0";
            DrawCircle(canvas, sx, sy, r, starColor);
        }

        double planetX = width - 135;
        double planetY = 72;
        DrawCircle(canvas, planetX, planetY, 34, "#1E3A8A", "#60A5FA", 1.5);
        DrawEllipse(canvas, planetX - 54, planetY - 10, 108, 22, null, "#93C5FD", 2.0);
        DrawCircle(canvas, planetX - 10, planetY - 8, 7, "#2563EB");

        DrawRect(canvas, 0, groundY, width, height - groundY, "#1B2236");
        DrawLine(canvas, 0, groundY, width, groundY, "#38BDF8", 2);

        DrawEllipse(canvas, 95, groundY + 26, 62, 16, "#111827", "#334155", 1);
        DrawEllipse(canvas, 340, groundY + 34, 84, 18, "#111827", "#334155", 1);
        DrawEllipse(canvas, 610, groundY + 22, 56, 14, "#111827", "#334155", 1);
    }

    public void DrawHouse(
        Canvas canvas,
        double x,
        int floors,
        int windows,
        int moduleNumber = 0,
        Random? lightRnd = null,
        double groundY = 378)
    {
        double moduleWidth = 78;
        double floorHeight = 32;
        double baseAirlockHeight = 28;
        double moduleHeight = floors * floorHeight + baseAirlockHeight;
        double topY = groundY - moduleHeight;

        DrawRect(canvas, x + 8, groundY - 6, 10, 10, "#475569", "#94A3B8", 1);
        DrawRect(canvas, x + moduleWidth - 18, groundY - 6, 10, 10, "#475569", "#94A3B8", 1);

        DrawRect(canvas, x, topY, moduleWidth, moduleHeight - 4, "#24344D", "#64748B", 1.5, 6);
        DrawRect(canvas, x + 6, topY - 10, moduleWidth - 12, 12, "#1E293B", "#475569", 1.2, 4);

        double centerX = x + moduleWidth / 2.0;
        DrawLine(canvas, centerX, topY - 10, centerX, topY - 26, "#94A3B8", 2);
        DrawCircle(canvas, centerX, topY - 28, 3.2, "#38BDF8");

        DrawRect(canvas, centerX - 11, groundY - 24, 22, 20, "#0F172A", "#22D3EE", 1.4, 3);

        double horizontalPadding = 12;
        double usableWidth = moduleWidth - horizontalPadding * 2;
        double stepX = windows > 1 ? usableWidth / (windows - 1) : 0;
        double portholeRadius = windows <= 3 ? 6.5 : 5.0;

        for (int f = 0; f < floors; f++)
        {
            double rowCenterY = groundY - baseAirlockHeight - f * floorHeight - floorHeight / 2.0;
            for (int w = 0; w < windows; w++)
            {
                double colCenterX = windows == 1
                    ? centerX
                    : x + horizontalPadding + w * stepX;

                bool lit = !RandomWindowLights || (lightRnd is null || lightRnd.NextDouble() > 0.35);
                string fillColor = lit
                    ? (f % 2 == 0 ? "#FDE047" : "#38BDF8")
                    : "#0F172A";

                DrawCircle(canvas, colCenterX, rowCenterY, portholeRadius, fillColor, "#94A3B8", 1.2);
            }
        }

        if (ShowModuleNumbers && moduleNumber > 0)
        {
            DrawRect(canvas, centerX - 18, groundY + 8, 36, 18, "#0F172A", "#38BDF8", 1, 4);
            DrawText(canvas, centerX - 12, groundY + 9, $"М-{moduleNumber}", "#E0F2FE", 11, true);
        }
    }

    public void DrawCity(Canvas canvas, int[] floors, int windows)
    {
        canvas.Children.Clear();

        double width = canvas.ActualWidth > 100 ? canvas.ActualWidth : (canvas.Width > 100 ? canvas.Width : 860);
        double height = canvas.ActualHeight > 100 ? canvas.ActualHeight : (canvas.Height > 100 ? canvas.Height : 440);
        double groundY = height - 62;

        DrawSpaceBackdrop(canvas, width, height, groundY);

        double startX = 42;
        double stepX = 96;
        double moduleWidth = 78;

        for (int i = 0; i < floors.Length - 1; i++)
        {
            double tubeX = startX + i * stepX + moduleWidth;
            double tubeWidth = stepX - moduleWidth;
            DrawRect(canvas, tubeX, groundY - 20, tubeWidth, 10, "#334155", "#64748B", 1);
        }

        Random lightRnd = new Random(Team * 101 + 17);
        for (int i = 0; i < floors.Length; i++)
        {
            double x = startX + i * stepX;
            DrawHouse(canvas, x, floors[i], windows, i + 1, lightRnd, groundY);
        }
    }
}
