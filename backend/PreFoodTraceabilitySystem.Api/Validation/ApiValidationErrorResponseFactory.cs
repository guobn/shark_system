using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PreFoodTraceabilitySystem.Api.Validation;

public static class ApiValidationErrorResponseFactory
{
    private static readonly Regex InvalidValueRegex = new(@"The value '.*' is not valid\.", RegexOptions.Compiled);
    private static readonly Regex JsonPathRegex = new(@"(?:Path:\s*)?\$(?<path>(\.[A-Za-z0-9_]+)+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static ValidationProblemDetails Create(ActionContext context)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in context.ModelState)
        {
            var originalKey = string.IsNullOrWhiteSpace(entry.Key) ? "Request" : entry.Key;
            var translatedErrors = entry.Value.Errors
                .Select(error => TranslateError(originalKey, error))
                .Where(item => !string.IsNullOrWhiteSpace(item.Message))
                .ToArray();

            foreach (var group in translatedErrors.GroupBy(item => item.Key, StringComparer.OrdinalIgnoreCase))
            {
                errors[group.Key] = group
                    .Select(item => item.Message)
                    .Distinct()
                    .ToArray();
            }
        }

        SuppressGenericRequestErrorWhenFieldErrorExists(errors);

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "请求参数校验失败",
            Detail = "请按提示检查并修改后再提交。"
        };
    }

    private static ValidationMessage TranslateError(string originalKey, ModelError error)
    {
        var message = error.ErrorMessage?.Trim();
        var resolvedFieldKey = ResolveFieldKey(originalKey, message, error.Exception);
        var fieldName = ResolveFieldName(resolvedFieldKey);

        if (IsDateField(resolvedFieldKey) && IsDateFormatError(message, error.Exception))
        {
            return new ValidationMessage(resolvedFieldKey, $"{fieldName}格式错误，请使用 yyyy-MM-dd 格式。");
        }

        if (string.Equals(resolvedFieldKey, "Request", StringComparison.OrdinalIgnoreCase) &&
            IsRequestBodyMissingError(message))
        {
            return new ValidationMessage("Request", "请求体不能为空。");
        }

        if (!string.IsNullOrWhiteSpace(message) &&
            message.Contains("required", StringComparison.OrdinalIgnoreCase))
        {
            return new ValidationMessage(resolvedFieldKey, $"{fieldName}不能为空。");
        }

        return new ValidationMessage(
            resolvedFieldKey,
            string.IsNullOrWhiteSpace(message) ? "请求参数校验失败。" : message);
    }

    private static string ResolveFieldKey(string originalKey, string? message, Exception? exception)
    {
        if (IsDateField(originalKey))
        {
            return originalKey;
        }

        var fromKey = TryExtractFieldKey(originalKey);
        if (!string.IsNullOrWhiteSpace(fromKey))
        {
            return fromKey;
        }

        var fromMessage = TryExtractFieldKey(message);
        if (!string.IsNullOrWhiteSpace(fromMessage))
        {
            return fromMessage;
        }

        var fromException = TryExtractFieldKey(exception?.Message);
        if (!string.IsNullOrWhiteSpace(fromException))
        {
            return fromException;
        }

        return originalKey;
    }

    private static string? TryExtractFieldKey(string? source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return null;
        }

        if (source.Contains("harvestDate", StringComparison.OrdinalIgnoreCase))
        {
            return "HarvestDate";
        }

        if (source.Contains("inboundDate", StringComparison.OrdinalIgnoreCase))
        {
            return "InboundDate";
        }

        var match = JsonPathRegex.Match(source);
        if (!match.Success)
        {
            return null;
        }

        var path = match.Groups["path"].Value;
        if (path.Contains(".harvestDate", StringComparison.OrdinalIgnoreCase))
        {
            return "HarvestDate";
        }

        if (path.Contains(".inboundDate", StringComparison.OrdinalIgnoreCase))
        {
            return "InboundDate";
        }

        return null;
    }

    private static bool IsDateFormatError(string? message, Exception? exception)
    {
        return ContainsDateConversionError(message) || ContainsDateConversionError(exception?.Message);
    }

    private static bool ContainsDateConversionError(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        return text.Contains("could not be converted to System.DateTime", StringComparison.OrdinalIgnoreCase) ||
               text.Contains("could not be converted to System.Nullable`1[System.DateTime]", StringComparison.OrdinalIgnoreCase) ||
               text.Contains("could not be converted to System.Nullable<System.DateTime>", StringComparison.OrdinalIgnoreCase) ||
               text.Contains("The JSON value could not be converted", StringComparison.OrdinalIgnoreCase) ||
               text.Contains("The supplied value is invalid.", StringComparison.OrdinalIgnoreCase) ||
               text.Contains("The value '' is invalid.", StringComparison.OrdinalIgnoreCase) ||
               InvalidValueRegex.IsMatch(text);
    }

    private static bool IsRequestBodyMissingError(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return false;
        }

        return message.Contains("A non-empty request body is required", StringComparison.OrdinalIgnoreCase) ||
               message.Contains("The request field is required", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsDateField(string key)
    {
        return key.EndsWith("HarvestDate", StringComparison.OrdinalIgnoreCase) ||
               key.EndsWith("InboundDate", StringComparison.OrdinalIgnoreCase);
    }

    private static string ResolveFieldName(string key)
    {
        if (key.EndsWith("HarvestDate", StringComparison.OrdinalIgnoreCase))
        {
            return "采收日期";
        }

        if (key.EndsWith("InboundDate", StringComparison.OrdinalIgnoreCase))
        {
            return "入库日期";
        }

        if (string.Equals(key, "Request", StringComparison.OrdinalIgnoreCase))
        {
            return "请求体";
        }

        return key;
    }

    private static void SuppressGenericRequestErrorWhenFieldErrorExists(Dictionary<string, string[]> errors)
    {
        var hasSpecificDateError =
            errors.ContainsKey("HarvestDate") ||
            errors.ContainsKey("InboundDate") ||
            errors.ContainsKey("$.harvestDate") ||
            errors.ContainsKey("$.inboundDate");

        if (hasSpecificDateError)
        {
            errors.Remove("Request");
        }
    }

    private sealed record ValidationMessage(string Key, string Message);
}
