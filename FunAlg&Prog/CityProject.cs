using System;
using System.Windows.Controls;

namespace FunAlg_Prog;

public class CityProject
{
    public int Team = 1;
    public string City = "Космическая база";
    public int Houses = 6;
    public int Windows = 3;
    public int People = 2;
    public double EnergyPerPerson = 95.0;

    public int[] Floors = new int[6];
    public int[] Residents = new int[6];
    public double[,] Energy = new double[6, 12];

    public void BuildData()
    {
        Random rnd = new Random(Team);
        for (int i = 0; i < Houses; i++)
        {
            Floors[i] = rnd.Next(2, 9);
            Residents[i] = Floors[i] * Windows * People;
        }
    }

    public string BuildReport()
    {
        return $"{City}";
    }

    public void DrawRect(Canvas canvas, double x, double y, double width, double height, string colorHex)
    {
    }

    public void DrawHouse(Canvas canvas, double x, int floors, int windows)
    {
    }

    public void DrawCity(Canvas canvas, int[] floors, int windows)
    {
    }

    public void DrawTier(Canvas canvas, double x, double y, double width)
    {
        if (width < 20)
        {
            return;
        }

        DrawTier(canvas, x, y - 22, width * 0.72);
    }

    public void DrawPark(Canvas canvas)
    {
    }

    public void ShowCharts(Canvas chartCanvas, int[] residents, double[,] energy)
    {
    }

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
