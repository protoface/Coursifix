using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Courser.UI.Common.Utils;

public abstract class ViewModel<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TModel> : INotifyPropertyChanged
    where TModel : ViewModel<TModel>, new()
{
    private static Action<TModel, TModel>? _updateFunction;
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void SetAndRaise<T>(ref T field, T value, string[]? additionalProperties = null, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;

        field = value;
        if (PropertyChanged == null) return;

        PropertyChanged(this, new(propertyName));
        if (additionalProperties == null) return;
        foreach (var additionalProperty in additionalProperties)
            PropertyChanged(this, new(additionalProperty));
    }

    public void Update(TModel updateModel)
    {
        if (_updateFunction == null)
        {
            var viewModelType = typeof(TModel);
            ParameterExpression src = Expression.Parameter(viewModelType, "src"), dst = Expression.Parameter(viewModelType, "dst");
            _updateFunction = Expression.Lambda<Action<TModel, TModel>>(
                Expression.Block(viewModelType.GetProperties().Where(e => e.CanWrite)
                    .Select(prop => Expression.Assign(Expression.Property(dst, prop), Expression.Property(src, prop)))),
                dst, src).Compile();
        }

        _updateFunction((TModel)this, updateModel);
    }
}