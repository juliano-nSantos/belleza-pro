using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BellezaPro.API.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (IsFormDataRequest(context.HttpContext.Request))
            {
                await next();
                return;
            }

            if (!context.ModelState.IsValid)
            {
                var modelStateErrors = context.ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .SelectMany(ms =>
                    {
                        if (ms.Key.StartsWith("$"))
                        {
                            return ms.Value.Errors.Select(e =>
                                new ValidationFailure(ms.Key, e.ErrorMessage));
                        }

                        return Enumerable.Empty<ValidationFailure>();
                    })
                    .ToList();

                if (modelStateErrors.Any())
                {
                    context.Result = new BadRequestObjectResult(new ValidationResult(modelStateErrors));
                    return;
                }
            }

            if (!context.ActionArguments.Any())
            {
                await next();
                return;
            }

            var allErrors = new List<ValidationFailure>();

            foreach (var arg in context.ActionArguments)
            {
                if (arg.Value is null) continue;

                var argType = arg.Value.GetType();

                // SKIP: Tipos primitivos/ simples
                if (IsSimpleType(argType))
                {
                    // Não valida propriedades de tipos simples
                    continue;
                }

                if (IsUploadType(argType))
                {
                    continue;
                }

                //Valida o objeto principal
                var validatorType = typeof(IValidator<>).MakeGenericType(argType);
                var validator = context.HttpContext.RequestServices.GetService(validatorType) as IValidator;

                if (validator != null)
                {
                    var validationContext = new ValidationContext<object>(arg.Value);
                    var result = await validator.ValidateAsync(validationContext);

                    if (!result.IsValid)
                    {
                        allErrors.AddRange(result.Errors);
                    }
                }

                //valida itens dentro de listas
                await ValidateCollectionItems(arg.Value, allErrors, context);
            }

            // Se encontrou qualquer erro, retorna todos
            if (allErrors.Any())
            {
                context.Result = new BadRequestObjectResult(new ValidationResult(allErrors));
                return;
            }

            await next();
        }

        private async Task ValidateCollectionItems(object obj, List<ValidationFailure> allErrors, ActionExecutingContext context)
        {
            var properties = obj.GetType().GetProperties();

            foreach (var property in properties)
            {
                var propertyValue = property.GetValue(obj);
                if (propertyValue == null) continue;

                var propertyType = propertyValue.GetType();

                //verifica se é uma  List<T>
                if (property.PropertyType.IsGenericType &&
                    property.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                {
                    var list = propertyValue as System.Collections.IList;
                    if (list != null)
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            var item = list[i];
                            if (item == null) continue;

                            //valida cada item da lista
                            await ValidateObjectRecursive(item, allErrors, context, $"{property.Name}[{i}]");
                        }
                    }
                }
                else if (!propertyType.IsPrimitive &&
                    propertyType != typeof(string) &&
                    !propertyType.IsEnum)
                {
                    await ValidateObjectRecursive(propertyValue, allErrors, context, $"{property.Name}");
                }
            }
        }

        private async Task ValidateObjectRecursive(object obj, List<ValidationFailure> allErrors, ActionExecutingContext context, string prefix = "")
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(obj.GetType());
            var validator = context.HttpContext.RequestServices.GetService(validatorType) as IValidator;

            if (validator != null)
            {
                var validationContext = new ValidationContext<object>(obj);
                var result = await validator.ValidateAsync(validationContext);

                if (!result.IsValid)
                {
                    //adiciona o indice do item ao nome da propriedade
                    foreach (var error in result.Errors)
                    {
                        allErrors.Add(new ValidationFailure($"{prefix}.{error.PropertyName}", error.ErrorMessage));
                    }
                }
            }

            //Valida recursivamente as propriedades do objeto
            await ValidateCollectionItems(obj, allErrors, context);
        }

        private bool IsSimpleType(Type type)
        {
            return type.IsPrimitive ||
                   type == typeof(string) ||
                   type == typeof(DateTime) ||
                   type == typeof(DateTime?) ||
                   type == typeof(decimal) ||
                   type == typeof(decimal?) ||
                   type.IsEnum ||
                   Nullable.GetUnderlyingType(type)?.IsPrimitive == true;
        }

        private bool IsUploadType(Type type)
        {
            return type == typeof(IFormFile) ||
                   type == typeof(IFormFile[]) ||
                   type == typeof(List<IFormFile>) ||
                   type == typeof(IFormCollection) ||
                   type == typeof(Microsoft.AspNetCore.Http.FormCollection) ||
                   type.Name.Contains("FormData") ||
                   type.Name.Contains("FormCollection") ||
                   type.Name.Contains("IFormFile");
        }

        private bool IsFormDataRequest(HttpRequest request)
        {
            return request.ContentType != null &&
                request.ContentType.StartsWith("multipart/form-data", StringComparison.OrdinalIgnoreCase);
        }
    }
}
