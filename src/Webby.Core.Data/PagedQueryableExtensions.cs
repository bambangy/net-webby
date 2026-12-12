using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using Webby.Core.Shared;

namespace Webby.Core.Data
{
    /// <summary>
    /// Builds the <c>Where</c>/<c>OrderBy</c> clauses for <see cref="PagedRequest"/> dynamically, by
    /// field name, so a module's repository doesn't hand-write a filter/sort switch per entity.
    /// </summary>
    public static class PagedQueryableExtensions
    {
        public static IQueryable<T> ApplyFilters<T>(this IQueryable<T> query, IReadOnlyCollection<PagedFilterRequest>? filters)
        {
            if (filters is null || filters.Count == 0)
            {
                return query;
            }

            var parameter = Expression.Parameter(typeof(T), "x");
            Expression? combined = null;

            foreach (var filter in filters)
            {
                var expression = BuildExpression(filter, parameter);
                combined = combined is null ? expression : Expression.AndAlso(combined, expression);
            }

            return combined is null ? query : query.Where(Expression.Lambda<Func<T, bool>>(combined, parameter));
        }

        public static IQueryable<T> ApplySorts<T>(this IQueryable<T> query, IReadOnlyCollection<PagedSortRequest>? sorts)
        {
            if (sorts is null || sorts.Count == 0)
            {
                return query;
            }

            IOrderedQueryable<T>? ordered = null;

            foreach (var sort in sorts)
            {
                ordered = ordered is null ? ApplyOrder(query, sort, isFirst: true) : ApplyOrder(ordered, sort, isFirst: false);
            }

            return ordered ?? query;
        }

        private static Expression BuildExpression(PagedFilterRequest filter, ParameterExpression parameter)
        {
            if (filter.Filters is { Length: > 0 })
            {
                Expression? combined = null;

                foreach (var child in filter.Filters)
                {
                    var expression = BuildExpression(child, parameter);
                    combined = combined is null
                        ? expression
                        : filter.Logical == LogicalOperator.Or
                            ? Expression.OrElse(combined, expression)
                            : Expression.AndAlso(combined, expression);
                }

                return combined ?? Expression.Constant(true);
            }

            var segments = filter.Field.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (segments.Length == 0)
            {
                throw new ArgumentException("Filter field cannot be empty.", nameof(filter));
            }

            return BuildPathExpression(parameter, segments, 0, leaf => BuildLeafComparison(leaf, filter.Operation, filter.Value));
        }

        /// <summary>
        /// Walks a dotted field path (e.g. "Category.Books.Author") against <paramref name="current"/>.
        /// A segment whose property is a to-many navigation (<see cref="IList{T}"/>, <see cref="ICollection{T}"/>,
        /// any other non-string <see cref="IEnumerable{T}"/>) switches to an <c>Any(...)</c> over its element
        /// type for the remaining segments, instead of a plain member access, so "Category.Books.Author" reads
        /// as "this entity has a Category whose Books collection has an item whose Author matches".
        /// </summary>
        private static Expression BuildPathExpression(Expression current, string[] segments, int index, Func<Expression, Expression> leafFactory)
        {
            var property = GetProperty(current.Type, segments[index]);
            var access = Expression.Property(current, property);

            if (index == segments.Length - 1)
            {
                return leafFactory(access);
            }

            var elementType = GetCollectionElementType(property.PropertyType);

            if (elementType is null)
            {
                return BuildPathExpression(access, segments, index + 1, leafFactory);
            }

            var elementParameter = Expression.Parameter(elementType, "e");
            var body = BuildPathExpression(elementParameter, segments, index + 1, leafFactory);
            var predicate = Expression.Lambda(body, elementParameter);

            var anyMethod = typeof(Enumerable).GetMethods()
                .Single(m => m.Name == nameof(Enumerable.Any) && m.GetParameters().Length == 2)
                .MakeGenericMethod(elementType);

            return Expression.Call(anyMethod, access, predicate);
        }

        private static Type? GetCollectionElementType(Type type)
        {
            if (type == typeof(string))
            {
                return null;
            }

            if (!typeof(IEnumerable).IsAssignableFrom(type))
            {
                return null;
            }

            var enumerableInterface = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                ? type
                : type.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));

            return enumerableInterface?.GetGenericArguments()[0];
        }

        private static Expression BuildLeafComparison(Expression member, OperationOperator operation, object? rawValue)
        {
            if (operation == OperationOperator.IsNull)
            {
                return BuildNullCheck(member, negate: false);
            }

            if (operation == OperationOperator.IsNotNull)
            {
                return BuildNullCheck(member, negate: true);
            }

            if (operation == OperationOperator.In)
            {
                return BuildContainsExpression(member, rawValue);
            }

            if (operation == OperationOperator.NotIn)
            {
                return Expression.Not(BuildContainsExpression(member, rawValue));
            }

            if (operation == OperationOperator.Between)
            {
                var (lower, upper) = GetBetweenBounds(rawValue, member.Type);
                return Expression.AndAlso(
                    Expression.GreaterThanOrEqual(member, Expression.Constant(lower, member.Type)),
                    Expression.LessThanOrEqual(member, Expression.Constant(upper, member.Type)));
            }

            var value = ConvertValue(rawValue, member.Type);
            var constant = Expression.Constant(value, member.Type);

            if (operation == OperationOperator.Equal)
            {
                return Expression.Equal(member, constant);
            }

            if (operation == OperationOperator.NotEqual)
            {
                return Expression.NotEqual(member, constant);
            }

            if (operation == OperationOperator.GreaterThan)
            {
                return Expression.GreaterThan(member, constant);
            }

            if (operation == OperationOperator.GreaterThanOrEqual)
            {
                return Expression.GreaterThanOrEqual(member, constant);
            }

            if (operation == OperationOperator.LessThan)
            {
                return Expression.LessThan(member, constant);
            }

            if (operation == OperationOperator.LessThanOrEqual)
            {
                return Expression.LessThanOrEqual(member, constant);
            }

            if (operation == OperationOperator.Contains)
            {
                return Expression.Call(member, ContainsMethod, constant);
            }

            if (operation == OperationOperator.StartsWith)
            {
                return Expression.Call(member, StartsWithMethod, constant);
            }

            if (operation == OperationOperator.EndsWith)
            {
                return Expression.Call(member, EndsWithMethod, constant);
            }

            throw new NotSupportedException($"Filter operation '{operation.Value}' is not supported.");
        }

        private static readonly MethodInfo ContainsMethod = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;
        private static readonly MethodInfo StartsWithMethod = typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;
        private static readonly MethodInfo EndsWithMethod = typeof(string).GetMethod(nameof(string.EndsWith), [typeof(string)])!;

        private static PropertyInfo GetProperty(Type type, string name)
        {
            var property = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (property is null)
            {
                throw new ArgumentException($"'{type.Name}' has no public property named '{name}'.", nameof(name));
            }

            return property;
        }

        private static Expression BuildNullCheck(Expression member, bool negate)
        {
            var isNullable = Nullable.GetUnderlyingType(member.Type) is not null || !member.Type.IsValueType;

            if (!isNullable)
            {
                throw new NotSupportedException(
                    $"'{(negate ? OperationOperator.IsNotNull : OperationOperator.IsNull).Value}' is not supported on non-nullable member type '{member.Type.Name}'.");
            }

            var nullCheck = Expression.Equal(member, Expression.Constant(null, member.Type));
            return negate ? Expression.Not(nullCheck) : nullCheck;
        }

        /// <summary>Builds <c>list.Contains(member)</c> for the "in"/"notin" operators.</summary>
        private static Expression BuildContainsExpression(Expression member, object? rawValue)
        {
            if (rawValue is not IEnumerable enumerable || rawValue is string)
            {
                throw new ArgumentException("'in'/'notin' filters require an array/list value.", nameof(rawValue));
            }

            var listType = typeof(List<>).MakeGenericType(member.Type);
            var list = (IList)Activator.CreateInstance(listType)!;

            foreach (var item in enumerable)
            {
                list.Add(ConvertValue(item, member.Type));
            }

            var constant = Expression.Constant(list, listType);
            var containsMethod = listType.GetMethod(nameof(List<object>.Contains), [member.Type])!;

            return Expression.Call(constant, containsMethod, member);
        }

        private static (object? Lower, object? Upper) GetBetweenBounds(object? rawValue, Type targetType)
        {
            if (rawValue is not IEnumerable enumerable || rawValue is string)
            {
                throw new ArgumentException("'between' filters require a two-element array/list value.", nameof(rawValue));
            }

            var items = enumerable.Cast<object?>().ToArray();

            if (items.Length != 2)
            {
                throw new ArgumentException("'between' filters require exactly two values (lower, upper).", nameof(rawValue));
            }

            return (ConvertValue(items[0], targetType), ConvertValue(items[1], targetType));
        }

        private static object? ConvertValue(object? value, Type targetType)
        {
            if (value is null)
            {
                return null;
            }

            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (underlyingType.IsInstanceOfType(value))
            {
                return value;
            }

            if (underlyingType.IsEnum)
            {
                return Enum.Parse(underlyingType, value.ToString()!, ignoreCase: true);
            }

            return Convert.ChangeType(value, underlyingType);
        }

        private static IOrderedQueryable<T> ApplyOrder<T>(IQueryable<T> query, PagedSortRequest sort, bool isFirst)
        {
            var segments = sort.Field.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (segments.Length == 0)
            {
                throw new ArgumentException("Sort field cannot be empty.", nameof(sort));
            }

            var parameter = Expression.Parameter(typeof(T), "x");
            Expression member = parameter;

            // Sorting has no meaningful "Any" collapse for a to-many segment, so only plain
            // (single-valued) nested paths such as "Author.Name" are supported here.
            foreach (var segment in segments)
            {
                var property = GetProperty(member.Type, segment);

                if (GetCollectionElementType(property.PropertyType) is not null)
                {
                    throw new NotSupportedException($"Sort field '{sort.Field}' crosses a to-many relation ('{segment}'), which cannot be ordered by directly.");
                }

                member = Expression.Property(member, property);
            }

            var lambda = Expression.Lambda(member, parameter);
            var descending = sort.Direction == SortDirection.Descending;

            var methodName = isFirst
                ? (descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy))
                : (descending ? nameof(Queryable.ThenByDescending) : nameof(Queryable.ThenBy));

            var method = typeof(Queryable).GetMethods()
                .Single(m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), member.Type);

            return (IOrderedQueryable<T>)method.Invoke(null, [query, lambda])!;
        }
    }
}
