namespace TeploobmenLib;

/// <summary>
/// Расчет стационарного теплообмена при противоточном движении газа и материала
/// в плотном продуваемом слое (модель термически тонких кусков).
/// </summary>
public class TeploobmenLib
{
    /// <summary>Число расчетных точек по высоте слоя (включая верх и низ).</summary>
    public const int PointsCount = 9;

    public OutputModel Calculate(InputModel input)
    {
        if (input.H0 <= 0 || input.D <= 0 || input.Wg <= 0 || input.Cg <= 0 ||
            input.Gm <= 0 || input.Cm <= 0 || input.AlphaV <= 0)
        {
            throw new ArgumentException("Исходные данные должны быть положительными.");
        }

        double area = Math.PI * input.D * input.D / 4.0;
        double wm = input.Gm * input.Cm;                 // кВт/К
        double wg = input.Wg * area * input.Cg;          // кВт/К
        double m = wm / wg;
        double y0 = input.AlphaV * input.H0 / (input.Wg * input.Cg * 1000.0);

        var result = new OutputModel
        {
            Input = input,
            Area = area,
            Wm = wm,
            WgFlow = wg,
            M = m,
            Y0 = y0
        };

        // При m = 1 формулы дают неопределенность 0/0, поэтому используется
        // предельное решение: температуры меняются линейно, а их разность постоянна.
        if (Math.Abs(m - 1.0) < 1e-9)
        {
            double denominator = y0 + 1.0;
            for (int i = 0; i < PointsCount; i++)
            {
                double share = (double)i / (PointsCount - 1);
                double height = input.H0 * share;
                double y = y0 * share;
                double j = y / denominator;
                double theta = (y + 1.0) / denominator;
                AddPoint(result, height, j, theta);
            }

            result.Note = "m ≈ 1: теплоемкости потоков равны, разность температур постоянна по высоте.";
        }
        else
        {
            double a = (m - 1.0) / m;
            double exponent0 = a * y0;

            if (a > 0 && exponent0 > 700.0)
            {
                // Предельный случай m > 1 при большой высоте: exp переполняется,
                // поэтому используем асимптотику.
                for (int i = 0; i < PointsCount; i++)
                {
                    double share = (double)i / (PointsCount - 1);
                    double height = input.H0 * share;
                    double y = y0 * share;
                    double ratio = Math.Exp(a * (y - y0));
                    AddPoint(result, height, ratio / m, ratio);
                }
            }
            else
            {
                double e0 = Math.Exp(exponent0);
                double denominator = 1.0 - m * e0;

                for (int i = 0; i < PointsCount; i++)
                {
                    double share = (double)i / (PointsCount - 1);
                    double height = input.H0 * share;
                    double y = y0 * share;
                    double e = Math.Exp(a * y);
                    double j = (1.0 - e) / denominator;
                    double theta = (1.0 - m * e) / denominator;
                    AddPoint(result, height, j, theta);
                }
            }

            result.Note = m < 1.0
                ? "m < 1: теплоемкость потока материала меньше, материал приближается к температуре входного газа."
                : "m > 1: теплоемкость потока материала больше, газ приближается к температуре входного материала.";
        }

        result.MaterialOut = result.TMaterial[^1];
        result.GasOut = result.TGas[0];
        result.HeatFluxKw = result.Wm * (result.MaterialOut - input.TMaterialIn);
        return result;
    }

    private static void AddPoint(OutputModel result, double height, double j, double theta)
    {
        double difference = result.Input.TGasIn - result.Input.TMaterialIn;
        double material = result.Input.TMaterialIn + difference * j;
        double gas = result.Input.TMaterialIn + difference * theta;

        result.Heights.Add(height);
        result.TMaterial.Add(material);
        result.TGas.Add(gas);
        result.DeltaT.Add(material - gas);
    }
}
