using System;
using System.Text;

namespace FunAlg_Prog;

public partial class CityProject
{
    // ===== Паспорт и данные (Аналитик) =====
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
}
