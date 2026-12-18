using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TeploobmenWeb.Infrastructure;

/// <summary>
/// Привязывает вещественные числа из формы независимо от культуры сервера:
/// десятичный разделитель может быть как запятой, так и точкой.
/// </summary>
public sealed class FlexibleDoubleModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        ArgumentNullException.ThrowIfNull(bindingContext);

        var field = bindingContext.ModelMetadata.GetDisplayName();
        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

        if (valueResult == ValueProviderResult.None)
        {
            if (bindingContext.ModelMetadata.ModelType == typeof(double?))
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(
                    bindingContext.ModelName,
                    $"Поле «{field}» должно быть заполнено.");
            }

            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);
        var raw = valueResult.FirstValue;

        if (string.IsNullOrWhiteSpace(raw))
        {
            if (bindingContext.ModelMetadata.ModelType == typeof(double?))
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(
                    bindingContext.ModelName,
                    $"Поле «{field}» должно быть заполнено.");
            }

            return Task.CompletedTask;
        }

        if (TryParse(raw, out var value))
        {
            bindingContext.Result = ModelBindingResult.Success(value);
            return Task.CompletedTask;
        }

        bindingContext.ModelState.TryAddModelError(
            bindingContext.ModelName,
            $"Поле «{field}» должно быть числом.");
        return Task.CompletedTask;
    }

    public static bool TryParse(string? raw, out double value)
    {
        value = 0;

        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        var normalized = raw.Trim()
            .Replace('\u2212', '-')
            .Replace(',', '.');

        return double.TryParse(
                   normalized,
                   NumberStyles.Float,
                   CultureInfo.InvariantCulture,
                   out value)
               && double.IsFinite(value);
    }
}

public sealed class FlexibleDoubleModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var type = context.Metadata.ModelType;
        return type == typeof(double) || type == typeof(double?)
            ? new FlexibleDoubleModelBinder()
            : null;
    }
}
