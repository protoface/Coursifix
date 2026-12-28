using Courser.UI.Common;
using Courser.UI.Common.Interfaces;
using Courser.UI.Extensions.DefaultBehavior.Interfaces;
using Courser.UI.Extensions.DefaultBehavior.MainToolbarItems;
using Courser.UI.Extensions.DefaultBehavior.Services;
using Courser.UI.Extensions.DefaultBehavior.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Courser.UI.Extensions.DefaultBehavior;

public class ExtensionDefinition : IExtensionDefinition
{
    public void ConfigureServices(IServiceCollection serviceCollection)
    {
        serviceCollection.AddTransient<CalendarForm>()
            .AddTransient<CourseLectures>()
            .AddTransient<CourseSeries>()
            .AddTransient<RoomLectures>()
            .AddSingleton<ICalendarFormItemContextMenuProvider, DefaultCalendarFormItemContextMenuProvider>()
            .AddMainToolbarItem<OpenCalendarToolbarItem>();

        serviceCollection.TryAddTransient<ICalendarDataProvider, CourseLectures>(); // default case. can be overriden
    }
}