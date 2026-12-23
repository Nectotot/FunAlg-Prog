using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FunAlg_Prog;

public partial class CityProject
{
    //Базовые фигуры для рисования на Canvas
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
}
