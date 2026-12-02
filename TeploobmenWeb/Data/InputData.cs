using System.ComponentModel.DataAnnotations;

namespace TeploobmenWeb.Data;

/// <summary>
/// Сохраненный вариант расчета. Хранит исходные данные и краткие результаты,
/// чтобы список вариантов отображался без повторного расчета.
/// </summary>
public class InputData
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int? UserId { get; set; }
    public User? User { get; set; }

    public double H0 { get; set; }
    public double TMaterialIn { get; set; }
    public double TGasIn { get; set; }
    public double Wg { get; set; }
    public double Cg { get; set; }
    public double Gm { get; set; }
    public double Cm { get; set; }
    public double AlphaV { get; set; }
    public double D { get; set; }

    public double MaterialOut { get; set; }
    public double GasOut { get; set; }
    public double HeatFluxKw { get; set; }
}
