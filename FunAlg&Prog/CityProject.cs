using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FunAlg_Prog;

public class CityProject
{
    // ===== Паспорт и данные (Аналитик) =====
    public int Team = 1;
    public string City = "Космическая база";
    public int Houses = 6;
    public int Windows = 3;
    public int People = 2;
    public double EnergyPerPerson = 95.0;
    public bool RandomWindowLights = true;
    public bool ShowModuleNumbers = true;
    public bool ShowBranchingMast = true;

    public string[] MonthNames =
    {
        "Янв", "Фев", "Мар", "Апр", "Май", "Июн",
        "Июл", "Авг", "Сен", "Окт", "Ноя", "Дек"
    };

    public double[] SeasonFactors =
    {
        1.25, 1.20, 1.10, 0.98, 0.90, 0.85,
        0.88, 0.92, 1.00, 1.12, 1.22, 1.30
    };

    public int[] Floors = new int[6];
    public int[] Residents = new int[6];
    public double[,] Energy = new double[6, 12];

    public void BuildData()
    {
        Floors = new int[Houses];
        Residents = new int[Houses];
        Energy = new double[Houses, 12];

        Random rnd = new Random(Team);
        for (int i = 0; i < Houses; i++)
        {
            Floors[i] = rnd.Next(2, 9);
            Residents[i] = Floors[i] * Windows * People;

            for (int m = 0; m < 12; m++)
            {
                Energy[i, m] = Math.Round(Residents[i] * EnergyPerPerson * SeasonFactors[m], 1);
            }
        }
    }

    public double[] SumByRows(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        double[] result = new double[rows];

        for (int i = 0; i < rows; i++)
        {
            double sum = 0;
            for (int j = 0; j < cols; j++)
            {
                sum += matrix[i, j];
            }
            result[i] = sum;
        }

        return result;
    }

    public double[] SumByColumns(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        double[] result = new double[cols];

        for (int j = 0; j < cols; j++)
        {
            double sum = 0;
            for (int i = 0; i < rows; i++)
            {
                sum += matrix[i, j];
            }
            result[j] = sum;
        }

        return result;
    }

    public int ArgMax(double[] values)
    {
        int bestIndex = 0;
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > values[bestIndex])
            {
                bestIndex = i;
            }
        }
        return bestIndex;
    }

    public string BuildReport()
    {
        double[] energyByHouse = SumByRows(Energy);
        double[] energyByMonth = SumByColumns(Energy);

        int totalResidents = 0;
        int totalFloors = 0;
        double totalEnergy = 0;

        for (int i = 0; i < Houses; i++)
        {
            totalResidents += Residents[i];
            totalFloors += Floors[i];
            totalEnergy += energyByHouse[i];
        }

        double avgFloors = (double)totalFloors / Houses;
        int maxHouseIndex = ArgMax(energyByHouse);
        int maxMonthIndex = ArgMax(energyByMonth);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"=== {City} (Команда №{Team}) ===");
        sb.AppendLine($"Модулей: {Houses} | Иллюминаторов на этаже: {Windows} | Жителей на иллюминатор: {People}");
        sb.AppendLine($"Базовый расход энергии на жителя: {EnergyPerPerson:0.#} кВт·ч/мес");
        sb.AppendLine();

        for (int i = 0; i < Houses; i++)
        {
            sb.AppendLine($"Модуль М-{i + 1}: этажей = {Floors[i]}, жителей = {Residents[i]}, расход за год = {energyByHouse[i]:0.#} кВт·ч");
        }

        sb.AppendLine();
        sb.AppendLine($"Всего жителей: {totalResidents}");
        sb.AppendLine($"Средняя этажность: {avgFloors:0.00}");
        sb.AppendLine($"Общий расход за год: {totalEnergy:0.#} кВт·ч");
        sb.AppendLine($"Самый затратный модуль: М-{maxHouseIndex + 1} ({energyByHouse[maxHouseIndex]:0.#} кВт·ч)");
        sb.AppendLine($"Самый затратный месяц: {MonthNames[maxMonthIndex]} ({energyByMonth[maxMonthIndex]:0.#} кВт·ч)");

        return sb.ToString();
    }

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

    // ===== Парк: рекурсия (Озеленитель) =====
    public void DrawTier(Canvas canvas, double x, double y, double width)
    {
        if (width < 20) // когда остановиться
        {
            return;
        }

        double ringHeight = Math.Max(10, width * 0.26);
        DrawEllipse(canvas, x - width / 2.0, y - ringHeight / 2.0, width, ringHeight, null, "#38BDF8", 2.0);
        DrawCircle(canvas, x - width / 2.0, y, 2.6, "#7DD3FC");
        DrawCircle(canvas, x + width / 2.0, y, 2.6, "#7DD3FC");

        DrawTier(canvas, x, y - 22, width * 0.72);
    }

    public void DrawBranch(Canvas canvas, double x, double y, double length, double angleDeg, int depth)
    {
        if (depth <= 0 || length < 12) // когда остановиться
        {
            return;
        }

        double rad = angleDeg * Math.PI / 180.0;
        double endX = x + Math.Cos(rad) * length;
        double endY = y - Math.Sin(rad) * length;

        string branchColor = depth >= 3 ? "#94A3B8" : "#38BDF8";
        DrawLine(canvas, x, y, endX, endY, branchColor, Math.Max(1.4, depth * 0.75));
        DrawCircle(canvas, endX, endY, depth == 1 ? 3.0 : 2.2, depth == 1 ? "#FDE047" : "#7DD3FC");

        DrawBranch(canvas, endX, endY, length * 0.72, angleDeg - 28, depth - 1);
        DrawBranch(canvas, endX, endY, length * 0.72, angleDeg + 28, depth - 1);
    }

    private void DrawAntennaTower(Canvas canvas, double centerX, double groundY, double startWidth)
    {
        int levels = 0;
        double w = startWidth;
        while (w >= 20)
        {
            levels++;
            w *= 0.72;
        }

        double baseHeight = 28;
        double firstRingY = groundY - baseHeight - 16;
        double topRingY = firstRingY - Math.Max(0, levels - 1) * 22;
        double mastTopY = topRingY - 22;

        DrawRect(canvas, centerX - 18, groundY - baseHeight, 36, baseHeight, "#24344D", "#64748B", 1.5, 4);
        DrawRect(canvas, centerX - 8, groundY - 14, 16, 12, "#0F172A", "#22D3EE", 1.2, 2);
        DrawLine(canvas, centerX, groundY - baseHeight, centerX, mastTopY, "#CBD5E1", 3);

        DrawTier(canvas, centerX, firstRingY, startWidth);

        DrawCircle(canvas, centerX, mastTopY - 3, 4.2, "#F43F5E", "#FDA4AF", 1.2);
    }

    public void DrawPark(Canvas canvas)
    {
        double width = canvas.ActualWidth > 100 ? canvas.ActualWidth : (canvas.Width > 100 ? canvas.Width : 860);
        double height = canvas.ActualHeight > 100 ? canvas.ActualHeight : (canvas.Height > 100 ? canvas.Height : 440);
        double groundY = height - 62;

        double mainTowerX = Math.Min(width - 175, 678);
        double secondTowerX = Math.Min(width - 70, 786);

        DrawRect(canvas, 600, groundY - 14, Math.Max(0, mainTowerX - 618), 6, "#334155", "#64748B", 1);

        DrawAntennaTower(canvas, mainTowerX, groundY, 84);

        if (ShowBranchingMast)
        {
            DrawRect(canvas, secondTowerX - 14, groundY - 22, 28, 22, "#24344D", "#64748B", 1.5, 4);
            DrawBranch(canvas, secondTowerX, groundY - 22, 46, 90, 4);
        }
        else
        {
            DrawAntennaTower(canvas, secondTowerX, groundY, 58);
        }
    }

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

    // ===== Сборка программы =====
    public string Run(Canvas cityCanvas, Canvas chartCanvas)
    {
        BuildData();
        string report = BuildReport();
        ShowCharts(chartCanvas, Residents, Energy);
        DrawCity(cityCanvas, Floors, Windows);
        DrawPark(cityCanvas);
        return report;
    }
}
