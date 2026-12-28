using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;
using Courser.Common.Models;

namespace Courser.Common;

public static class ConfigExtensions
{
    extension<TConfig>(TConfig config) where TConfig : ConfigBase
    {
        public void OnChange<TProperty>(Expression<Func<TConfig, TProperty>> propertyExpression, Action<TProperty> onChange)
        {
            if (propertyExpression.Body is not MemberExpression memberExpression || memberExpression.Member is not PropertyInfo propertyInfo)
                throw new ArgumentException("Expression must be a property expression", nameof(propertyExpression));
            var propertyName = propertyInfo.Name;

            var senderExpression = Expression.Parameter(typeof(object), "sender");
            var eventArgsExpression = Expression.Parameter(typeof(PropertyChangedEventArgs), "e");
            var checkPropertyExpresion =
                Expression.IfThen(
                    Expression.Equal(
                        Expression.Property(eventArgsExpression, nameof(PropertyChangedEventArgs.PropertyName)),
                        Expression.Constant(propertyName)
                    ),
                    Expression.Invoke(Expression.Constant(onChange), Expression.Property(Expression.Constant(config, typeof(TConfig)), propertyInfo)));

            config.OnChange(Expression.Lambda<PropertyChangedEventHandler>(checkPropertyExpresion, senderExpression, eventArgsExpression).Compile());
        }
    }
}