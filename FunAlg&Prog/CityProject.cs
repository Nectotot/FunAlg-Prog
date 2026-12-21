using System.Windows.Controls;

namespace FunAlg_Prog;

public partial class CityProject
{
    // ===== Паспорт и настройки =====
    public int Team = 1;
    public string City = "Космическая база";
    public int Houses = 6;
    public int Windows = 3;
    public int People = 2;
    public double EnergyPerPerson = 95.0;
    public bool RandomWindowLights = true;
    public bool ShowModuleNumbers = true;
    public bool ShowBranchingMast = true;

    public string[] MonthNames =
    {
        "Янв", "Фев", "Мар", "Апр", "Май", "Июн",
        "Июл", "Авг", "Сен", "Окт", "Ноя", "Дек"
    };

    public double[] SeasonFactors =
    {
        1.25, 1.20, 1.10, 0.98, 0.90, 0.85,
        0.88, 0.92, 1.00, 1.12, 1.22, 1.30
    };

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
