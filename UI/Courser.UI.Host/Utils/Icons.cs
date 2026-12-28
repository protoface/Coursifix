using Courser.Common.Models;
using Courser.UI.Common.Interfaces;
using Courser.UI.Common.Utils;
using Eto.Drawing;

namespace Courser.UI.Host.Utils;

public class Icons : IIconProvider
{
    private const string IconsResourceNamePrefix = "Courser.UI.Host.Icons.";
    private const string LectureIconsResourceNamePrefix = IconsResourceNamePrefix + "Lectures.";
    
    private static readonly Lazy<Icon>[] LectureIcons;
    private static readonly Icon CachedNoMoreLecturesIcon, CachedErrorIcon;
    private static readonly Dictionary<string, int> CachedLectureIcons = [];

    public Icon NoMoreLecturesIcon => CachedNoMoreLecturesIcon;
    public Icon ErrorIcon => CachedErrorIcon;

    static Icons()
    {
        var assembly = typeof(Icons).Assembly;
        LectureIcons =
        [
            .. assembly.GetManifestResourceNames()
                .Where(e => e.StartsWith(LectureIconsResourceNamePrefix))
                .Order()
                .Select(e => new Lazy<Icon>(() => UIThread.Get(() => Icon.FromResource(e, assembly))))
        ];

        CachedNoMoreLecturesIcon = Icon.FromResource(IconsResourceNamePrefix + "icon-dia.ico", assembly);
        CachedErrorIcon = Icon.FromResource(IconsResourceNamePrefix + "icon-barrier.ico", assembly);
    }

    public Icon GetLectureIcon(string lectureName)
    {
        if (!CachedLectureIcons.TryGetValue(lectureName, out var iconIndex))
        {
            var nameHash = lectureName.Aggregate(0, (current, c) => current + c);
            do
            {
                iconIndex = nameHash++ % LectureIcons.Length;
            } while (CachedLectureIcons.Count < LectureIcons.Length && CachedLectureIcons.ContainsValue(iconIndex));

            CachedLectureIcons.Add(lectureName, iconIndex);
        }
        return LectureIcons[iconIndex].Value;
    }

    public Icon GetLectureIcon(Lecture lecture) => GetLectureIcon(lecture.Name);
}
