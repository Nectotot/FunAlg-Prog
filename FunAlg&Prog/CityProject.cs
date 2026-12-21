using System.Windows.Controls;

namespace FunAlg_Prog;

public partial class CityProject
{
    // ===== Паспорт базы =====
    public int Team = 1;
    public string City = "Космическая база";
    public int Houses = 6;
    public int Windows = 3;
    public int People = 2;
    public double EnergyPerPerson = 95;

    // Допзадания
    public bool RandomLights = true;
    public bool ShowBranchTree = true;
    public bool ShowNumbers = true;

    public string[] Months = { "Янв", "Фев", "Мар", "Апр", "Май", "Июн", "Июл", "Авг", "Сен", "Окт", "Ноя", "Дек" };
    public double[] Season = { 1.25, 1.2, 1.1, 1.0, 0.9, 0.85, 0.88, 0.92, 1.0, 1.12, 1.22, 1.3 };

    public int[] Floors = new int[6];
    public int[] Residents = new int[6];
    public double[,] Energy = new double[6, 12];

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
