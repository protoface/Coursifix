using Courser.Common.Models;
using Eto.Drawing;

namespace Courser.UI.Common.Interfaces;

public interface IIconProvider
{
    // Used when there are no more lectures planned for the day
    public Icon NoMoreLecturesIcon { get; }
    
    // Used when an error occcures and is handled gracefully
    public Icon ErrorIcon { get; }
    
    public Icon GetLectureIcon(string lectureName);
    public Icon GetLectureIcon(Lecture lecture);
}