using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using TeploobmenWeb.Data;
using TeploobmenWeb.Infrastructure;

namespace TeploobmenWeb;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("TeploobmenConnectionString")
            ?? "Data Source=Teploobmen.db";

        builder.Services.AddDbContext<TeploobmenContext>(options =>
            options.UseSqlite(connectionString));

        builder.Services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Login";
                options.AccessDeniedPath = "/Login";
                options.Cookie.Name = "TeploobmenAuth";
            });

        builder.Services.AddAuthorization();

        var ruRu = CultureInfo.GetCultureInfo("ru-RU");
        builder.Services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new RequestCulture(ruRu);
            options.SupportedCultures = new[] { ruRu };
            options.SupportedUICultures = new[] { ruRu };
        });

        builder.Services.AddControllersWithViews(options =>
        {
            options.ModelBinderProviders.Insert(0, new FlexibleDoubleModelBinderProvider());

            var messages = options.ModelBindingMessageProvider;
            messages.SetAttemptedValueIsInvalidAccessor((value, field) =>
                $"Значение «{value}» недопустимо для поля «{field}».");
            messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value =>
                $"Значение «{value}» недопустимо.");
            messages.SetUnknownValueIsInvalidAccessor(field =>
                $"Недопустимое значение поля «{field}».");
            messages.SetNonPropertyUnknownValueIsInvalidAccessor(() =>
                "Недопустимое значение.");
            messages.SetValueIsInvalidAccessor(value =>
                $"Значение «{value}» недопустимо.");
            messages.SetValueMustBeANumberAccessor(field =>
                $"Поле «{field}» должно быть числом.");
            messages.SetNonPropertyValueMustBeANumberAccessor(() =>
                "Значение должно быть числом.");
            messages.SetValueMustNotBeNullAccessor(value =>
                $"Значение «{value}» недопустимо.");
            messages.SetMissingBindRequiredValueAccessor(field =>
                $"Не указано значение для поля «{field}».");
            messages.SetMissingKeyOrValueAccessor(() => "Не указано значение.");
            messages.SetMissingRequestBodyRequiredValueAccessor(() =>
                "Не указано тело запроса.");
        });

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseRequestLocalization();
        app.UseStaticFiles();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<TeploobmenContext>();
            context.Database.Migrate();
        }

        app.Run();
    }
}
