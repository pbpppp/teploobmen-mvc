namespace TeploobmenLib;

/// <summary>
/// Результаты расчета: температуры потоков и разность температур по высоте слоя.
/// </summary>
public class OutputModel
{
    public InputModel Input { get; set; } = new();

    public List<double> Heights { get; set; } = new();
    public List<double> TMaterial { get; set; } = new();
    public List<double> TGas { get; set; } = new();
    public List<double> DeltaT { get; set; } = new();

    public double Area { get; set; }
    public double Wm { get; set; }
    public double WgFlow { get; set; }
    public double M { get; set; }
    public double Y0 { get; set; }
    public double MaterialOut { get; set; }
    public double GasOut { get; set; }
    public double HeatFluxKw { get; set; }
    public string? Note { get; set; }

    public bool HasResult => TMaterial.Count > 0;
}
