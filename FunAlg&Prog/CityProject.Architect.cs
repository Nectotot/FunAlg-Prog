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
            rect.StrokeThickness = 1;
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
        el.StrokeThickness = 1.5;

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
        double houseW = 72;
        double floorH = 30;
        double houseH = floors * floorH + 26;
        double topY = groundY - houseH;

        // Корпус модуля и крыша
        DrawRect(canvas, x, topY, houseW, houseH, Brushes.LightGray, Brushes.Black);
        DrawRect(canvas, x + 6, topY - 8, houseW - 12, 8, Brushes.DarkGray, Brushes.Black);

        // Шлюз
        double midX = x + houseW / 2;
        DrawRect(canvas, midX - 9, groundY - 22, 18, 22, Brushes.DimGray, Brushes.Black);

        // Иллюминаторы (вложенные циклы: этажи x окна)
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

        // Номер модуля (допзадание 3)
        if (ShowNumbers)
        {
            DrawText(canvas, midX - 11, groundY + 8, $"М-{number}", Brushes.White, 12);
        }
    }

    public void DrawCity(Canvas canvas, int[] floors, int windows)
    {
        canvas.Children.Clear();

        double groundY = 360;

        // Фон и поверхность
        DrawRect(canvas, 0, 0, 800, 420, Brushes.Black);
        DrawRect(canvas, 0, groundY, 800, 60, Brushes.Gray);

        // Немного простых звёзд
        Random starRnd = new Random(Team + 10);
        for (int i = 0; i < 20; i++)
        {
            double sx = starRnd.Next(15, 785);
            double sy = starRnd.Next(15, 220);
            DrawCircle(canvas, sx, sy, 1, Brushes.White);
        }

        // Ряд модулей базы
        Random lightRnd = new Random(Team * 10);
        for (int i = 0; i < floors.Length; i++)
        {
            double x = 35 + i * 92;
            DrawHouse(canvas, x, floors[i], windows, i + 1, lightRnd);
        }
    }
}
