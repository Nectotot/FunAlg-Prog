using System;
using System.Windows.Controls;
using System.Windows.Media;

namespace FunAlg_Prog;

public partial class CityProject
{
    //Дома и окна (Архитектор)
    public void DrawHouse(Canvas canvas, double x, int floors, int windows, int number, Random lightRnd)
    {
        double groundY = 360;
        double houseW = 72;
        double floorH = 30;
        double houseH = floors * floorH + 26;
        double topY = groundY - houseH;

        //Корпус модуля и крыша
        DrawRect(canvas, x, topY, houseW, houseH, Brushes.LightGray, Brushes.Black);
        DrawRect(canvas, x + 6, topY - 8, houseW - 12, 8, Brushes.DarkGray, Brushes.Black);

        //Шлюз
        double midX = x + houseW / 2;
        DrawRect(canvas, midX - 9, groundY - 22, 18, 22, Brushes.DimGray, Brushes.Black);

        //Иллюминаторы (этажи x окна)
        double stepX = (houseW - 22) / (windows > 1 ? windows - 1 : 1);

        for (int f = 0; f < floors; f++)
        {
            double winY = groundY - 26 - f * floorH - 15;

            for (int w = 0; w < windows; w++)
            {
                double winX = windows == 1 ? midX : x + 11 + w * stepX;

                Brush color = Brushes.Yellow;
                if (RandomLights && lightRnd.Next(0, 10) < 4)
                {
                    color = Brushes.DarkSlateGray;
                }

                DrawCircle(canvas, winX, winY, 6, color, Brushes.Black);
            }
        }

        //Номер модуля
        if (ShowNumbers)
        {
            DrawText(canvas, midX - 11, groundY + 8, $"М-{number}", Brushes.White, 12);
        }
    }

    public void DrawCity(Canvas canvas, int[] floors, int windows)
    {
        canvas.Children.Clear();

        double groundY = 360;

        //Фон и поверхность
        DrawRect(canvas, 0, 0, 800, 420, Brushes.Black);
        DrawRect(canvas, 0, groundY, 800, 60, Brushes.Gray);

        //Звёзды
        Random starRnd = new Random(Team + 10);
        for (int i = 0; i < 20; i++)
        {
            double sx = starRnd.Next(15, 785);
            double sy = starRnd.Next(15, 220);
            DrawCircle(canvas, sx, sy, 1, Brushes.White);
        }

        //Ряд модулей базы
        Random lightRnd = new Random(Team * 10);
        for (int i = 0; i < floors.Length; i++)
        {
            double x = 35 + i * 92;
            DrawHouse(canvas, x, floors[i], windows, i + 1, lightRnd);
        }
    }
}
