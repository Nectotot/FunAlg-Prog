using System;
using System.Windows.Controls;
using System.Windows.Media;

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

        double h = width * 0.28;
        DrawEllipse(canvas, x - width / 2, y - h / 2, width, h, Brushes.Transparent, Brushes.DeepSkyBlue);

        // Рекурсивный вызов выше и с меньшей шириной
        DrawTier(canvas, x, y - 22, width * 0.72);
    }

    // Ветвящаяся мачта: два рекурсивных вызова (допзадание 2)
    public void DrawBranch(Canvas canvas, double x, double y, double length, double angle, int depth)
    {
        if (depth == 0) // когда остановиться
        {
            return;
        }

        double rad = angle * Math.PI / 180;
        double x2 = x + Math.Cos(rad) * length;
        double y2 = y - Math.Sin(rad) * length;

        DrawLine(canvas, x, y, x2, y2, Brushes.Cyan, depth);
        DrawCircle(canvas, x2, y2, 2.5, Brushes.Yellow);

        DrawBranch(canvas, x2, y2, length * 0.72, angle - 28, depth - 1);
        DrawBranch(canvas, x2, y2, length * 0.72, angle + 28, depth - 1);
    }

    public void DrawPark(Canvas canvas)
    {
        double groundY = 360;

        // Главная антенна с рекурсивными кольцами
        double towerX = 640;
        DrawRect(canvas, towerX - 15, groundY - 24, 30, 24, Brushes.SlateGray, Brushes.LightSteelBlue);
        DrawLine(canvas, towerX, groundY - 24, towerX, groundY - 145, Brushes.LightGray, 3);
        DrawTier(canvas, towerX, groundY - 40, 80);
        DrawCircle(canvas, towerX, groundY - 147, 4, Brushes.Red);

        // Вторая мачта справа (ветвящаяся или обычная)
        double rightX = 735;
        DrawRect(canvas, rightX - 12, groundY - 20, 24, 20, Brushes.SlateGray, Brushes.LightSteelBlue);

        if (ShowBranchTree)
        {
            DrawBranch(canvas, rightX, groundY - 20, 40, 90, 4);
        }
        else
        {
            DrawLine(canvas, rightX, groundY - 20, rightX, groundY - 115, Brushes.LightGray, 2.5);
            DrawTier(canvas, rightX, groundY - 35, 56);
            DrawCircle(canvas, rightX, groundY - 117, 3.5, Brushes.Red);
        }
    }
}
