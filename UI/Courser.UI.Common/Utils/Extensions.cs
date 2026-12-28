using System.Linq.Expressions;
using Courser.Common.Models;
using Courser.UI.Common.Interfaces;
using Eto.Drawing;
using Eto.Forms;

namespace Courser.UI.Common.Utils;

public static class Extensions
{
    extension<T>(T widget) where T : BindableWidget
    {
        public T Bind<TBindable, TModel, TValue>(Form<TModel> parent, Func<T, BindableBinding<TBindable, TValue>> bind,
            Expression<Func<TModel, TValue>> expression, Func<IndirectBinding<TValue>, IndirectBinding<TValue>>? bindingMutations = null,
            DualBindingMode mode = DualBindingMode.TwoWay) where TModel : ViewModel<TModel>, new()
            where TBindable : IBindable
        {
            var dataContextBinding = Binding.Property(expression);
            if (bindingMutations != null) dataContextBinding = bindingMutations(dataContextBinding);
            bind(widget).BindDataContext(dataContextBinding, mode: mode);
            return widget;
        }

        public T Bind<TBindable, TModel, TValue, TSource>(Form<TModel> parent, Func<T, BindableBinding<TBindable, TValue>> bind,
            Expression<Func<TModel, TSource>> expression, Func<IndirectBinding<TSource>, IndirectBinding<TValue>> bindingMutations)
            where TModel : ViewModel<TModel>, new()
            where TBindable : IBindable
        {
            var dataContextBinding = Binding.Property(expression);
            bind(widget).BindDataContext(bindingMutations(dataContextBinding));
            return widget;
        }

        public T Bind<TProperty, TModel>(Form<TModel> parent, Expression<Func<T, TProperty?>> property, Expression<Func<TModel, TProperty?>> expression,
            Func<DirectBinding<TProperty?>, DirectBinding<TProperty?>>? bindingMutations = null, DualBindingMode mode = DualBindingMode.TwoWay)
            where TModel : ViewModel<TModel>, new()
        {
            var binding = widget.BindDataContext(controlProperty: property, sourceProperty: expression, mode: mode);
            bindingMutations?.Invoke(binding.Source);
            return widget;
        }

        public T BindDirect<TProperty, TObject>(Expression<Func<T, TProperty?>> property, TObject sourceObject,
            Expression<Func<TObject, TProperty?>> expression,
            DualBindingMode mode = DualBindingMode.TwoWay)
        {
            var binding = Binding.Property(sourceObject, expression);
            return widget.BindDirect(property, binding, mode);
        }

        public T BindDirect<TProperty>(Expression<Func<T, TProperty?>> property, DirectBinding<TProperty?> binding,
            DualBindingMode mode = DualBindingMode.TwoWay)
        {
            widget.Bind(controlProperty: property, sourceBinding: binding, mode: mode);
            return widget;
        }
    }

    extension(StackLayout layout)
    {
        public static StackLayout Stretched(params StackLayoutItem[] items) => new(items)
        {
            VerticalContentAlignment = VerticalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch
        };
    }

    extension(Lecture lecture)
    {
        public Icon Icon => Application.Instance.Services.GetRequiredService<IIconProvider>().GetLectureIcon(lecture.Name);
        public string RoomsJoined => string.Join(", ", lecture.Rooms);
    }
}