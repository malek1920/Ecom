using System.Globalization;
using Ecom.Core.DTO;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Ecom.API.Helper;

// Les formulaires multipart peuvent provenir d'un navigateur ou de Swagger en français.
internal sealed class ProductPriceBinder : IModelBinderProvider, IModelBinder
{
    public IModelBinder GetBinder(ModelBinderProviderContext context)
        => context.Metadata.ModelType == typeof(decimal) &&
           typeof(AddProductDTO).IsAssignableFrom(context.Metadata.ContainerType) ? this : null;

    public Task BindModelAsync(ModelBindingContext context)
    {
        var value = context.ValueProvider.GetValue(context.ModelName);
        if (value == ValueProviderResult.None) return Task.CompletedTask;
        context.ModelState.SetModelValue(context.ModelName, value);
        var text = value.FirstValue?.Trim().Replace(',', '.');
        if (decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out var price) && price == decimal.Round(price, 2))
            context.Result = ModelBindingResult.Success(price);
        else
            context.ModelState.AddModelError(context.ModelName, "Saisissez un prix avec au plus deux décimales.");
        return Task.CompletedTask;
    }
}
