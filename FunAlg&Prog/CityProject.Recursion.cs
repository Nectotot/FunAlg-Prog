using System;
using System.Windows.Controls;

namespace FunAlg_Prog;

public partial class CityProject
{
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
}
