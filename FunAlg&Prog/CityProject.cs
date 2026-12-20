using System;
using System.Text;
using System.Windows.Controls;

namespace FunAlg_Prog;

public class CityProject
{
    // ===== Паспорт и данные (Аналитик) =====
    public int Team = 1;
    public string City = "Космическая база";
    public int Houses = 6;
    public int Windows = 3;
    public int People = 2;
    public double EnergyPerPerson = 95.0;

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

    public void BuildData()
    {
        Floors = new int[Houses];
        Residents = new int[Houses];
        Energy = new double[Houses, 12];

        Random rnd = new Random(Team);
        for (int i = 0; i < Houses; i++)
        {
            Floors[i] = rnd.Next(2, 9);
            Residents[i] = Floors[i] * Windows * People;

            for (int m = 0; m < 12; m++)
            {
                Energy[i, m] = Math.Round(Residents[i] * EnergyPerPerson * SeasonFactors[m], 1);
            }
        }
    }

    public double[] SumByRows(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        double[] result = new double[rows];

        for (int i = 0; i < rows; i++)
        {
            double sum = 0;
            for (int j = 0; j < cols; j++)
            {
                sum += matrix[i, j];
            }
            result[i] = sum;
        }

        return result;
    }

    public double[] SumByColumns(double[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        double[] result = new double[cols];

        for (int j = 0; j < cols; j++)
        {
            double sum = 0;
            for (int i = 0; i < rows; i++)
            {
                sum += matrix[i, j];
            }
            result[j] = sum;
        }

        return result;
    }

    public int ArgMax(double[] values)
    {
        int bestIndex = 0;
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > values[bestIndex])
            {
                bestIndex = i;
            }
        }
        return bestIndex;
    }

    public string BuildReport()
    {
        double[] energyByHouse = SumByRows(Energy);
        double[] energyByMonth = SumByColumns(Energy);

        int totalResidents = 0;
        int totalFloors = 0;
        double totalEnergy = 0;

        for (int i = 0; i < Houses; i++)
        {
            totalResidents += Residents[i];
            totalFloors += Floors[i];
            totalEnergy += energyByHouse[i];
        }

        double avgFloors = (double)totalFloors / Houses;
        int maxHouseIndex = ArgMax(energyByHouse);
        int maxMonthIndex = ArgMax(energyByMonth);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"=== {City} (Команда №{Team}) ===");
        sb.AppendLine($"Модулей: {Houses} | Иллюминаторов на этаже: {Windows} | Жителей на иллюминатор: {People}");
        sb.AppendLine($"Базовый расход энергии на жителя: {EnergyPerPerson:0.#} кВт·ч/мес");
        sb.AppendLine();

        for (int i = 0; i < Houses; i++)
        {
            sb.AppendLine($"Модуль М-{i + 1}: этажей = {Floors[i]}, жителей = {Residents[i]}, расход за год = {energyByHouse[i]:0.#} кВт·ч");
        }

        sb.AppendLine();
        sb.AppendLine($"Всего жителей: {totalResidents}");
        sb.AppendLine($"Средняя этажность: {avgFloors:0.00}");
        sb.AppendLine($"Общий расход за год: {totalEnergy:0.#} кВт·ч");
        sb.AppendLine($"Самый затратный модуль: М-{maxHouseIndex + 1} ({energyByHouse[maxHouseIndex]:0.#} кВт·ч)");
        sb.AppendLine($"Самый затратный месяц: {MonthNames[maxMonthIndex]} ({energyByMonth[maxMonthIndex]:0.#} кВт·ч)");

        return sb.ToString();
    }

    // ===== Дома и окна (Архитектор) =====
    public void DrawRect(Canvas canvas, double x, double y, double width, double height, string colorHex)
    {
    }

    public void DrawHouse(Canvas canvas, double x, int floors, int windows)
    {
    }

    public void DrawCity(Canvas canvas, int[] floors, int windows)
    {
    }

    // ===== Парк: рекурсия (Озеленитель) =====
    public void DrawTier(Canvas canvas, double x, double y, double width)
    {
        if (width < 20) // когда остановиться
        {
            return;
        }

        // 1. нарисовать ярус шириной width
        // 2. вызвать DrawTier выше и с меньшей шириной
        DrawTier(canvas, x, y - 22, width * 0.72);
    }

    public void DrawPark(Canvas canvas)
    {
    }

    // ===== Графики (Визуализатор) =====
    public void ShowCharts(Canvas chartCanvas, int[] residents, double[,] energy)
    {
    }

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
