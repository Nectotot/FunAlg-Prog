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

        // Концентрическое кольцо радиосигнала антенны
        DrawEllipse(canvas, x - width / 2, y - width / 2, width, width, Brushes.Transparent, Brushes.LightSkyBlue);

        // Рекурсивный вызов с меньшим диаметром кольца
        DrawTier(canvas, x, y, width * 0.72);
    }

    public void DrawPark(Canvas canvas)
    {
        double groundY = 360;

        // Главная радиоантенна с рекурсивными кольцами сигнала
        double towerX = 640;
        double towerTopY = 230;
        DrawLine(canvas, towerX - 18, groundY, towerX, towerTopY, Brushes.Gray, 2);
        DrawLine(canvas, towerX + 18, groundY, towerX, towerTopY, Brushes.Gray, 2);
        DrawLine(canvas, towerX - 10, groundY - 50, towerX + 10, groundY - 50, Brushes.Gray, 1.5);
        DrawLine(canvas, towerX - 5, groundY - 90, towerX + 5, groundY - 90, Brushes.Gray, 1.5);
        DrawCircle(canvas, towerX, towerTopY, 4, Brushes.White);
        DrawTier(canvas, towerX, towerTopY, 84);

        // Вторая радиоантенна справа
        double rightX = 740;
        double rightTopY = 265;
        DrawLine(canvas, rightX - 14, groundY, rightX, rightTopY, Brushes.Gray, 2);
        DrawLine(canvas, rightX + 14, groundY, rightX, rightTopY, Brushes.Gray, 2);
        DrawLine(canvas, rightX - 8, groundY - 40, rightX + 8, groundY - 40, Brushes.Gray, 1.5);
        DrawCircle(canvas, rightX, rightTopY, 3, Brushes.White);
        DrawTier(canvas, rightX, rightTopY, 60);
    }
}
