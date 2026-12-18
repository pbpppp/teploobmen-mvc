using System.ComponentModel.DataAnnotations;

namespace TeploobmenLib;

/// <summary>
/// Исходные данные для расчета теплообмена в противотоке.
/// Значения по умолчанию соответствуют варианту 14.
/// </summary>
public class InputModel
{
    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Display(Name = "Высота слоя H₀, м")]
    [Range(0.1, 100.0, ErrorMessage = "Высота слоя должна быть от 0,1 до 100 м")]
    public double H0 { get; set; } = 4.0;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Display(Name = "Температура материала на входе t′, °C")]
    [Range(-100.0, 2000.0, ErrorMessage = "Температура должна быть от -100 до 2000 °C")]
    public double TMaterialIn { get; set; } = 10.0;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Display(Name = "Температура газа на входе T′, °C")]
    [Range(-100.0, 2000.0, ErrorMessage = "Температура должна быть от -100 до 2000 °C")]
    public double TGasIn { get; set; } = 700.0;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Display(Name = "Скорость газа wг, м/с")]
    [Range(0.01, 20.0, ErrorMessage = "Скорость газа должна быть от 0,01 до 20 м/с")]
    public double Wg { get; set; } = 0.73;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Display(Name = "Теплоемкость газа Cг, кДж/(м³·К)")]
    [Range(0.1, 10.0, ErrorMessage = "Теплоемкость газа должна быть от 0,1 до 10 кДж/(м³·К)")]
    public double Cg { get; set; } = 1.08;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Display(Name = "Расход материала Gм, кг/с")]
    [Range(0.01, 1000.0, ErrorMessage = "Расход материала должен быть от 0,01 до 1000 кг/с")]
    public double Gm { get; set; } = 1.66;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Display(Name = "Теплоемкость материала Cм, кДж/(кг·К)")]
    [Range(0.01, 10.0, ErrorMessage = "Теплоемкость материала должна быть от 0,01 до 10 кДж/(кг·К)")]
    public double Cm { get; set; } = 1.49;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Display(Name = "Объемный коэффициент теплоотдачи αV, Вт/(м³·К)")]
    [Range(1.0, 1_000_000.0, ErrorMessage = "Коэффициент теплоотдачи должен быть от 1 до 1 000 000 Вт/(м³·К)")]
    public double AlphaV { get; set; } = 2430.0;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Display(Name = "Диаметр шахты D, м")]
    [Range(0.1, 50.0, ErrorMessage = "Диаметр шахты должен быть от 0,1 до 50 м")]
    public double D { get; set; } = 2.3;
}
