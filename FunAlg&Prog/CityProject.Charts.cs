using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FunAlg_Prog;

public partial class CityProject
{
    //Графики (Визуализатор)
    public void ShowCharts(Canvas chartCanvas, int[] residents, double[,] energy)
    {
        chartCanvas.Children.Clear();
        DrawRect(chartCanvas, 0, 0, 800, 400, Brushes.White);

        //График 1: Жители по модулям
        DrawText(chartCanvas, 100, 14, "Жители по модулям", Brushes.Black, 14);
        DrawText(chartCanvas, 10, 42, "чел.", Brushes.Black, 11);
        DrawText(chartCanvas, 175, 365, "Модули", Brushes.Black, 11);

        double left1 = 50;
        double bottom1 = 330;
        double width1 = 310;
        double height1 = 260;

        DrawLine(chartCanvas, left1, bottom1 - height1, left1, bottom1, Brushes.Black, 1);
        DrawLine(chartCanvas, left1, bottom1, left1 + width1, bottom1, Brushes.Black, 1);

        int maxRes = 1;
        for (int i = 0; i < residents.Length; i++)
        {
            if (residents[i] > maxRes)
            {
                maxRes = residents[i];
            }
        }

        DrawText(chartCanvas, 18, bottom1 - height1 + 18, maxRes.ToString(), Brushes.Black, 10);
        DrawText(chartCanvas, 28, bottom1 - 12, "0", Brushes.Black, 10);

        double barW = 34;
        double gap = 14;
        for (int i = 0; i < residents.Length; i++)
        {
            double barH = (double)residents[i] / maxRes * (height1 - 25);
            double bx = left1 + 15 + i * (barW + gap);
            double by = bottom1 - barH;

            DrawRect(chartCanvas, bx, by, barW, barH, Brushes.CornflowerBlue, Brushes.Black);
            DrawText(chartCanvas, bx + 8, by - 16, residents[i].ToString(), Brushes.Black, 10);
            DrawText(chartCanvas, bx + 6, bottom1 + 6, $"М-{i + 1}", Brushes.Black, 10);
        }

        //График 2: Расход энергии за год
        DrawText(chartCanvas, 500, 14, "Расход энергии за год", Brushes.Black, 14);
        DrawText(chartCanvas, 412, 42, "кВт·ч", Brushes.Black, 11);
        DrawText(chartCanvas, 585, 365, "Месяцы", Brushes.Black, 11);

        double[] monthly = SumByColumns(energy);
        int peakMonth = ArgMax(monthly);
        double maxEnergy = monthly[peakMonth];
        if (maxEnergy < 1)
        {
            maxEnergy = 1;
        }

        double left2 = 460;
        double bottom2 = 330;
        double width2 = 315;
        double height2 = 260;

        DrawLine(chartCanvas, left2, bottom2 - height2, left2, bottom2, Brushes.Black, 1);
        DrawLine(chartCanvas, left2, bottom2, left2 + width2, bottom2, Brushes.Black, 1);

        DrawText(chartCanvas, 412, bottom2 - height2 + 22, $"{maxEnergy:0}", Brushes.Black, 10);
        DrawText(chartCanvas, 442, bottom2 - 12, "0", Brushes.Black, 10);

        double stepX = width2 / 11;
        double prevX = 0;
        double prevY = 0;

        for (int m = 0; m < monthly.Length; m++)
        {
            double px = left2 + m * stepX;
            double py = bottom2 - (monthly[m] / maxEnergy) * (height2 - 30);

            if (m > 0)
            {
                DrawLine(chartCanvas, prevX, prevY, px, py, Brushes.Blue, 1.5);
            }

            DrawCircle(chartCanvas, px, py, 2.5, Brushes.Blue);
            DrawText(chartCanvas, px - 9, bottom2 + 6, Months[m], Brushes.Black, 9);

            prevX = px;
            prevY = py;
        }
    }

    //Сохранение графиков в png
    public void SaveChartsPng(Canvas chartCanvas, string fileName)
    {
        Size size = new Size(800, 400);
        chartCanvas.Measure(size);
        chartCanvas.Arrange(new Rect(size));
        chartCanvas.UpdateLayout();

        RenderTargetBitmap bmp = new RenderTargetBitmap(800, 400, 96, 96, PixelFormats.Pbgra32);
        bmp.Render(chartCanvas);

        PngBitmapEncoder encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bmp));

        using FileStream file = new FileStream(fileName, FileMode.Create);
        encoder.Save(file);
    }
}
