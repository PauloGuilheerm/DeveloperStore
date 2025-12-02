namespace DeveloperStore.Infrastructure.Repositories;

using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

internal static class QueryExtensions
{
    public static IQueryable<T> ApplyOrdering<T>(
        this IQueryable<T> query,
        string? order)
    {
        if (string.IsNullOrWhiteSpace(order))
        {
            return query;
        }

        var fields = order
            .Replace("\"", string.Empty, StringComparison.Ordinal)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        IOrderedQueryable<T>? ordered = null;

        foreach (var field in fields)
        {
            var parts = field.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var propertyName = parts[0];
            var direction = parts.Length > 1 ? parts[1].ToLowerInvariant() : "asc";

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = BuildPropertyExpression(parameter, propertyName);
            var lambda = Expression.Lambda(property, parameter);

            var methodName = ordered == null
                ? direction == "desc" ? "OrderByDescending" : "OrderBy"
                : direction == "desc" ? "ThenByDescending" : "ThenBy";

            var result = typeof(Queryable).GetMethods()
                .Where(m => m.Name == methodName && m.GetParameters().Length == 2)
                .Single()
                .MakeGenericMethod(typeof(T), property.Type)
                .Invoke(null, new object[] { ordered ?? query, lambda })!;

            ordered = (IOrderedQueryable<T>)result;
        }

        return ordered ?? query;
    }

    public static IQueryable<T> ApplyFilters<T>(
        this IQueryable<T> query,
        IDictionary<string, string?> filters)
    {
        foreach (var (key, value) in filters)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            if (key.StartsWith("_min", StringComparison.OrdinalIgnoreCase)
                || key.StartsWith("_max", StringComparison.OrdinalIgnoreCase))
            {
                query = ApplyRangeFilter(query, key, value!);
            }
            else
            {
                query = ApplyStringOrExactFilter(query, key, value!);
            }
        }

        return query;
    }

    private static IQueryable<T> ApplyRangeFilter<T>(
        IQueryable<T> query,
        string key,
        string value)
    {
        var isMin = key.StartsWith("_min", StringComparison.OrdinalIgnoreCase);
        var propertyName = key[4..];

        var parameter = Expression.Parameter(typeof(T), "x");
        var property = BuildPropertyExpression(parameter, propertyName);

        var constant = Expression.Constant(Convert.ChangeType(value, property.Type));

        Expression comparison = isMin
            ? Expression.GreaterThanOrEqual(property, constant)
            : Expression.LessThanOrEqual(property, constant);

        var lambda = Expression.Lambda<Func<T, bool>>(comparison, parameter);
        return query.Where(lambda);
    }

    private static IQueryable<T> ApplyStringOrExactFilter<T>(
        IQueryable<T> query,
        string key,
        string value)
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        var property = BuildPropertyExpression(parameter, key);

        if (property.Type == typeof(string))
        {
            var method = GetStringMethod(value, out var processedValue);
            var constant = Expression.Constant(processedValue);
            var body = Expression.Call(property, method, constant);
            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);
            return query.Where(lambda);
        }
        else
        {
            var constant = Expression.Constant(Convert.ChangeType(value, property.Type));
            var equals = Expression.Equal(property, constant);
            var lambda = Expression.Lambda<Func<T, bool>>(equals, parameter);
            return query.Where(lambda);
        }
    }

    private static Expression BuildPropertyExpression(Expression parameter, string key)
    {
        var parts = key.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        Expression current = parameter;

        foreach (var part in parts)
        {
            var name = char.ToUpperInvariant(part[0]) + part[1..];
            current = Expression.PropertyOrField(current, name);
        }

        return current;
    }

    private static MethodInfo GetStringMethod(string value, out string processed)
    {
        var startsWith = value.EndsWith("*", StringComparison.Ordinal);
        var endsWith = value.StartsWith("*", StringComparison.Ordinal);

        if (startsWith && endsWith)
        {
            processed = value.Trim('*');
            return typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
        }

        if (startsWith)
        {
            processed = value.TrimEnd('*');
            return typeof(string).GetMethod(nameof(string.StartsWith), new[] { typeof(string) })!;
        }

        if (endsWith)
        {
            processed = value.TrimStart('*');
            return typeof(string).GetMethod(nameof(string.EndsWith), new[] { typeof(string) })!;
        }

        processed = value;
        return typeof(string).GetMethod(nameof(string.Equals), new[] { typeof(string) })!;
    }
}


