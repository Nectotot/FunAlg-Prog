using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FunAlg_Prog;

public partial class CityProject
{
    // ===== Дома и окна (Архитектор) =====
    public void DrawRect(Canvas canvas, double x, double y, double w, double h, Brush fill, Brush? stroke = null)
    {
        Rectangle rect = new Rectangle();
        rect.Width = w;
        rect.Height = h;
        rect.Fill = fill;

        if (stroke != null)
        {
            rect.Stroke = stroke;
            rect.StrokeThickness = 1.5;
        }

        Canvas.SetLeft(rect, x);
        Canvas.SetTop(rect, y);
        canvas.Children.Add(rect);
    }

    public void DrawCircle(Canvas canvas, double cx, double cy, double r, Brush fill, Brush? stroke = null)
    {
        Ellipse circle = new Ellipse();
        circle.Width = r * 2;
        circle.Height = r * 2;
        circle.Fill = fill;

        if (stroke != null)
        {
            circle.Stroke = stroke;
            circle.StrokeThickness = 1;
        }

        Canvas.SetLeft(circle, cx - r);
        Canvas.SetTop(circle, cy - r);
        canvas.Children.Add(circle);
    }

    public void DrawEllipse(Canvas canvas, double x, double y, double w, double h, Brush fill, Brush stroke)
    {
        Ellipse el = new Ellipse();
        el.Width = w;
        el.Height = h;
        el.Fill = fill;
        el.Stroke = stroke;
        el.StrokeThickness = 2;

        Canvas.SetLeft(el, x);
        Canvas.SetTop(el, y);
        canvas.Children.Add(el);
    }

    public void DrawLine(Canvas canvas, double x1, double y1, double x2, double y2, Brush color, double thickness)
    {
        Line line = new Line();
        line.X1 = x1;
        line.Y1 = y1;
        line.X2 = x2;
        line.Y2 = y2;
        line.Stroke = color;
        line.StrokeThickness = thickness;
        canvas.Children.Add(line);
    }

    public void DrawText(Canvas canvas, double x, double y, string text, Brush color, double size)
    {
        TextBlock tb = new TextBlock();
        tb.Text = text;
        tb.Foreground = color;
        tb.FontSize = size;

        Canvas.SetLeft(tb, x);
        Canvas.SetTop(tb, y);
        canvas.Children.Add(tb);
    }

    public void DrawHouse(Canvas canvas, double x, int floors, int windows, int number, Random lightRnd)
    {
        double groundY = 360;
        double houseW = 75;
        double floorH = 30;
        double houseH = floors * floorH + 26;
        double topY = groundY - houseH;

        // Корпус модуля и крыша
        DrawRect(canvas, x, topY, houseW, houseH, Brushes.SlateGray, Brushes.LightSteelBlue);
        DrawRect(canvas, x + 8, topY - 10, houseW - 16, 10, Brushes.DarkSlateGray, Brushes.LightSteelBlue);

        // Шпиль на крыше
        double midX = x + houseW / 2;
        DrawLine(canvas, midX, topY - 10, midX, topY - 24, Brushes.LightGray, 2);
        DrawCircle(canvas, midX, topY - 25, 3, Brushes.DeepSkyBlue);

        // Входной шлюз
        DrawRect(canvas, midX - 10, groundY - 22, 20, 22, Brushes.MidnightBlue, Brushes.Cyan);

        // Иллюминаторы (вложенные циклы: этажи x окна)
        double stepX = (houseW - 22) / (windows > 1 ? windows - 1 : 1);

        for (int f = 0; f < floors; f++)
        {
            double winY = groundY - 26 - f * floorH - 15;

            for (int w = 0; w < windows; w++)
            {
                double winX = windows == 1 ? midX : x + 11 + w * stepX;

                Brush color = Brushes.Gold;
                if (RandomLights && lightRnd.Next(0, 10) < 4)
                {
                    color = Brushes.MidnightBlue;
                }

                DrawCircle(canvas, winX, winY, 6, color, Brushes.White);
            }
        }

        // Номер модуля (допзадание 3)
        if (ShowNumbers)
        {
            DrawText(canvas, midX - 12, groundY + 8, $"М-{number}", Brushes.White, 12);
        }
    }

    public void DrawCity(Canvas canvas, int[] floors, int windows)
    {
        canvas.Children.Clear();

        double groundY = 360;

        // Космическое небо и поверхность
        DrawRect(canvas, 0, 0, 800, 420, Brushes.MidnightBlue);
        DrawRect(canvas, 0, groundY, 800, 60, Brushes.DarkSlateGray);
        DrawLine(canvas, 0, groundY, 800, groundY, Brushes.DeepSkyBlue, 2);

        // Звёзды
        Random starRnd = new Random(Team + 10);
        for (int i = 0; i < 45; i++)
        {
            double sx = starRnd.Next(10, 790);
            double sy = starRnd.Next(10, 320);
            DrawCircle(canvas, sx, sy, 1.5, Brushes.White);
        }

        // Планета с кольцом
        DrawCircle(canvas, 690, 70, 28, Brushes.RoyalBlue, Brushes.LightSkyBlue);
        DrawEllipse(canvas, 645, 62, 90, 16, Brushes.Transparent, Brushes.LightBlue);

        // Ряд модулей базы
        Random lightRnd = new Random(Team * 10);
        for (int i = 0; i < floors.Length; i++)
        {
            double x = 35 + i * 92;
            DrawHouse(canvas, x, floors[i], windows, i + 1, lightRnd);

            if (i < floors.Length - 1)
            {
                DrawRect(canvas, x + 75, groundY - 16, 17, 8, Brushes.DimGray);
            }
        }
    }
}
