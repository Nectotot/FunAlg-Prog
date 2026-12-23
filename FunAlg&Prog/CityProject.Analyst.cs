using System;

namespace FunAlg_Prog;

public partial class CityProject
{
    //Паспорт и данные (Аналитик)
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
                Energy[i, m] = Math.Round(Residents[i] * EnergyPerPerson * Season[m], 1);
            }
        }
    }

    //Сумма по строкам (энергия по модулям)
    public double[] SumByRows(double[,] table)
    {
        int rows = table.GetLength(0);
        int cols = table.GetLength(1);
        double[] sums = new double[rows];

        for (int i = 0; i < rows; i++)
        {
            double s = 0;
            for (int j = 0; j < cols; j++)
            {
                s += table[i, j];
            }
            sums[i] = s;
        }

        return sums;
    }

    //Сумма по столбцам (энергия по месяцам)
    public double[] SumByColumns(double[,] table)
    {
        int rows = table.GetLength(0);
        int cols = table.GetLength(1);
        double[] sums = new double[cols];

        for (int j = 0; j < cols; j++)
        {
            double s = 0;
            for (int i = 0; i < rows; i++)
            {
                s += table[i, j];
            }
            sums[j] = s;
        }

        return sums;
    }

    //Индекс максимума
    public int ArgMax(double[] arr)
    {
        int maxIndex = 0;
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > arr[maxIndex])
            {
                maxIndex = i;
            }
        }
        return maxIndex;
    }

    //Текстовый отчёт
    public string BuildReport()
    {
        double[] byHouse = SumByRows(Energy);
        double[] byMonth = SumByColumns(Energy);

        int totalResidents = 0;
        int totalFloors = 0;
        double totalEnergy = 0;

        for (int i = 0; i < Houses; i++)
        {
            totalResidents += Residents[i];
            totalFloors += Floors[i];
            totalEnergy += byHouse[i];
        }

        double avgFloors = (double)totalFloors / Houses;
        int maxHouse = ArgMax(byHouse);
        int maxMonth = ArgMax(byMonth);

        string text = "";
        text += $"Проект: {City} (Команда {Team})\n";
        text += $"Модулей: {Houses}, иллюминаторов на этаже: {Windows}, жителей на иллюминатор: {People}\n";
        text += $"Расход на человека: {EnergyPerPerson} кВт·ч\n\n";

        for (int i = 0; i < Houses; i++)
        {
            text += $"Модуль М-{i + 1}: этажей {Floors[i]}, жителей {Residents[i]}, энергия за год {byHouse[i]:0.#} кВт·ч\n";
        }

        text += "\n";
        text += $"Всего жителей: {totalResidents}\n";
        text += $"Средняя этажность: {avgFloors:0.00}\n";
        text += $"Расход за год: {totalEnergy:0.#} кВт·ч\n";
        text += $"Самый затратный модуль: М-{maxHouse + 1} ({byHouse[maxHouse]:0.#} кВт·ч)\n";
        text += $"Самый затратный месяц: {Months[maxMonth]} ({byMonth[maxMonth]:0.#} кВт·ч)\n";

        return text;
    }
}
