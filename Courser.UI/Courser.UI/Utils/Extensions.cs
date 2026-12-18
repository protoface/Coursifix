using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Courser.Common.Models;
using Eto.Drawing;
using Eto.Forms;

namespace Courser.UI.Utils;

internal static class Extensions
{
    private static Dictionary<Type, Delegate> UpdateFunctions { get; } = [];

    extension<T>(T obj)
    {
        public T Apply(Action<T> action)
        {
            action(obj);
            return obj;
        }
    }


    extension<T>(T) where T : Command, new()
    {
        public static T NewTyped<TObj>(Action<TObj, EventArgs> handler)
        {
            var command = new T();
            command.Executed += (s, e) => handler((TObj)s!, e);
            return command;
        }
    }

    extension<T>(T widget) where T : BindableWidget
    {
#pragma warning disable IDE0060 // Remove unused parameter
        public T Bind<TBindable, TModel, TValue>(Form<TModel> parent, Func<T, BindableBinding<TBindable, TValue>> bind,
            Expression<Func<TModel, TValue>> expression, Func<IndirectBinding<TValue>, IndirectBinding<TValue>>? bindingMutations = null, DualBindingMode mode = DualBindingMode.TwoWay) where TModel : ViewModel<TModel>, new()
            where TBindable : IBindable
#pragma warning restore IDE0060 // Remove unused parameter
        {
            var dataContextBinding = Binding.Property(expression);
            if (bindingMutations != null) dataContextBinding = bindingMutations(dataContextBinding);
            bind(widget).BindDataContext(dataContextBinding, mode: mode);
            return widget;
        }

        public T Bind<TBindable, TModel, TValue, TSource>(Form<TModel> parent, Func<T, BindableBinding<TBindable, TValue>> bind,
            Expression<Func<TModel, TSource>> expression, Func<IndirectBinding<TSource>, IndirectBinding<TValue>> bindingMutations) where TModel : ViewModel<TModel>, new()
            where TBindable : IBindable
#pragma warning restore IDE0060 // Remove unused parameter
        {
            var dataContextBinding = Binding.Property(expression);
            bind(widget).BindDataContext(bindingMutations(dataContextBinding));
            return widget;
        }

        public T Bind<TProperty, TModel>(Form<TModel> parent, Expression<Func<T, TProperty?>> property, Expression<Func<TModel, TProperty?>> expression,
            Func<DirectBinding<TProperty?>, DirectBinding<TProperty?>>? bindingMutations = null, DualBindingMode mode = DualBindingMode.TwoWay) where TModel : ViewModel<TModel>, new()
        {
            var binding = widget.BindDataContext(controlProperty: property, sourceProperty: expression, mode: mode);
            bindingMutations?.Invoke(binding.Source);
            return widget;
        }
    }

    extension(StackLayout layout)
    {
        public static StackLayout Stretched(params StackLayoutItem[] items) => new(items) { VerticalContentAlignment = VerticalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch };

        public StackLayout Padding(Padding padding)
        {
            layout.Padding = padding;
            return layout;
        }
    }

    extension(Lecture lecture)
    {
        public Icon Icon => Icons.GetLectureIcon(lecture.Name);
        public string RoomsJoined => string.Join(", ", lecture.Rooms);
    }

    extension<T>(T viewModel) where T : ViewModel<T>, new()
    {
        public void Update(T updateModel)
        {
            var viewModelType = typeof(T);
            if (!UpdateFunctions.TryGetValue(viewModelType, out var updateFunc))
            {
                ParameterExpression src = Expression.Parameter(viewModelType, "src"), dst = Expression.Parameter(viewModelType, "dst");
                updateFunc = Expression.Lambda<Action<T, T>>(Expression.Block(viewModelType.GetProperties().Where(e => e.CanWrite).Select(prop => Expression.Assign(Expression.Property(dst, prop), Expression.Property(src, prop)))),
                    dst, src).Compile();
                UpdateFunctions.Add(viewModelType, updateFunc);
            }
            ((Action<T, T>)updateFunc)(viewModel, updateModel);
        }
    }
}

internal abstract class ViewModel<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TModel> : INotifyPropertyChanged where TModel : ViewModel<TModel>, new()
{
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

}
