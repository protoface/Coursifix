using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Courser.Common.Models;
using Courser.UI.Models;
using Eto;
using Eto.Drawing;
using Eto.Forms;

namespace Courser.UI.Controls;

[Handler(typeof(IStatefulBoxHandler))]
public abstract class StatefulBoxBase : Panel
{
    protected new IStatefulBoxHandler Handler => (IStatefulBoxHandler)base.Handler;
    public IEnumerable<string> CurrentValidationErrors => Handler.CurrentValidationErrors;

    internal StatefulBoxBase() { }

    public abstract bool HasValidationErrors();
}

public class StatefulBox<T> : StatefulBoxBase where T : Control
{
    public T Item => (T)Handler.Item;

    public List<Validator<T>> ValidationHandlers { get; set; } = [];
    
    public Label? ErrorText { get; set; }


    protected override void OnLostFocus(EventArgs e)
    {
        RunValidation();
        base.OnLostFocus(e);
    }

    public StatefulBox(T item)
    {
        Handler.Item = item;
        Content = new TableLayout(new TableRow(
                new TableCell(Item, true),
                new TableCell(Handler.IconPanel)
            ),
            // new TableRow(new Label { TextColor = Colors.Red }.Apply(e => e.Bind(f => f.Text, Binding.Property(Handler, g => g.CurrentValidationErrors).Convert(f => string.Join(Environment.NewLine, f)))))
            ErrorDisplayRow()
        );
    }

    private TableRow ErrorDisplayRow()
    {
        ErrorText = new() { TextColor = Colors.Red };
        ErrorText.Bind(e => e.Text, Binding.Property(Handler, g => g.CurrentValidationErrors).Convert(e => string.Join(Environment.NewLine, e)));
        return new(ErrorText);
    }

    protected override void OnLoadComplete(EventArgs e)
    {
        RunValidation();
        base.OnLoadComplete(e);
    }

    public void RunValidation()
    {
        var errors = ValidationHandlers.Where(handler => !handler.Assert(Item)).Select(handler => handler.ErrorMessage);
        Handler.CurrentValidationErrors.Clear();
        foreach (var error in errors)
        {
            Handler.CurrentValidationErrors.Add(error ?? string.Empty);
        }
    }

    public override bool HasValidationErrors()
    {
        RunValidation();
        return CurrentValidationErrors.Any();
    }
}

public interface IStatefulBoxHandler : Panel.IHandler
{
    public Control Item { get; set; }
    public Panel IconPanel { get; }
    public ObservableCollection<string> CurrentValidationErrors { get; }
}
