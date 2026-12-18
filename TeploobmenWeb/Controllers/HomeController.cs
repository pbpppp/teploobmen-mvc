using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TeploobmenLib;
using TeploobmenWeb.Data;
using TeploobmenWeb.Models;
using Calculator = TeploobmenLib.TeploobmenLib;

namespace TeploobmenWeb.Controllers;

public class HomeController : Controller
{
    private readonly TeploobmenContext _context;
    private readonly ILogger<HomeController> _logger;
    private readonly Calculator _calculator = new();

    public HomeController(TeploobmenContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    private int? CurrentUserId
    {
        get
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
                ? id
                : null;
        }
    }

    [HttpGet]
    public IActionResult Index(int id = 0)
    {
        var model = new OutputModel { Input = new InputModel() };

        if (id != 0)
        {
            var userId = CurrentUserId;
            var saved = _context.InputDatas.FirstOrDefault(
                x => x.Id == id && (x.UserId == null || x.UserId == userId));
            if (saved is not null)
            {
                var input = ToInputModel(saved);
                model = _calculator.Calculate(input);
                model.Input = input;
                ViewBag.SavedName = saved.Name;
                ViewBag.SavedId = saved.Id;
            }
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index([Bind(Prefix = "Input")] InputModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(new OutputModel { Input = input });
        }

        var result = _calculator.Calculate(input);
        return View(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save([Bind(Prefix = "Input")] InputModel input, string? name)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", new OutputModel { Input = input });
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            var result = _calculator.Calculate(input);
            ViewBag.SaveError = "Введите название варианта.";
            ViewBag.SaveName = name;
            return View("Index", result);
        }

        var calculated = _calculator.Calculate(input);
        var entity = ToInputData(input, name.Trim(), calculated, CurrentUserId);
        _context.InputDatas.Add(entity);
        _context.SaveChanges();

        TempData["Message"] = $"Расчет «{entity.Name}» сохранен.";
        return RedirectToAction(nameof(List));
    }

    [HttpGet]
    public IActionResult List()
    {
        var userId = CurrentUserId;
        var variants = _context.InputDatas
            .Where(x => x.UserId == null || x.UserId == userId)
            .OrderByDescending(x => x.Id)
            .ToList();

        return View(variants);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var userId = CurrentUserId;
        var variant = _context.InputDatas.FirstOrDefault(
            x => x.Id == id && (x.UserId == null || x.UserId == userId));

        if (variant is not null)
        {
            _context.InputDatas.Remove(variant);
            _context.SaveChanges();
            TempData["Message"] = "Вариант удален.";
        }

        return RedirectToAction(nameof(List));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static InputModel ToInputModel(InputData data) => new()
    {
        H0 = data.H0,
        TMaterialIn = data.TMaterialIn,
        TGasIn = data.TGasIn,
        Wg = data.Wg,
        Cg = data.Cg,
        Gm = data.Gm,
        Cm = data.Cm,
        AlphaV = data.AlphaV,
        D = data.D
    };

    private static InputData ToInputData(InputModel input, string name, OutputModel result, int? userId) => new()
    {
        Name = name,
        CreatedAt = DateTime.Now,
        UserId = userId,
        H0 = input.H0,
        TMaterialIn = input.TMaterialIn,
        TGasIn = input.TGasIn,
        Wg = input.Wg,
        Cg = input.Cg,
        Gm = input.Gm,
        Cm = input.Cm,
        AlphaV = input.AlphaV,
        D = input.D,
        MaterialOut = result.MaterialOut,
        GasOut = result.GasOut,
        HeatFluxKw = result.HeatFluxKw
    };
}
