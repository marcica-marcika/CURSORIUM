using System.Windows;
using System.Windows.Controls;

namespace Frost.App.Glass;

// One row, first child flush left, last child flush right, equal gaps between.
public sealed class SpreadPanel:Panel
{
    protected override Size MeasureOverride(Size available)
    {
        double height=0;foreach(UIElement child in InternalChildren){child.Measure(new Size(double.PositiveInfinity,available.Height));height=Math.Max(height,child.DesiredSize.Height);}
        return new(double.IsFinite(available.Width)?available.Width:0,height);
    }
    protected override Size ArrangeOverride(Size final)
    {
        double used=0;foreach(UIElement child in InternalChildren)used+=child.DesiredSize.Width;double gap=InternalChildren.Count>1?(final.Width-used)/(InternalChildren.Count-1):0,x=0;
        foreach(UIElement child in InternalChildren){child.Arrange(new Rect(Math.Round(x),0,child.DesiredSize.Width,final.Height));x+=child.DesiredSize.Width+gap;}
        return final;
    }
}
