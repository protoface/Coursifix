using Courser.UI.Common.Interfaces;
using Eto.Forms;

namespace Courser.UI.Common;

public static class EtoApplicationExtensions
{
    internal static readonly object ServiceProviderKey = new();
    extension(Application application)
    {
        public IHybridServiceProvider Services => (IHybridServiceProvider)application.Properties[ServiceProviderKey];
    }
}