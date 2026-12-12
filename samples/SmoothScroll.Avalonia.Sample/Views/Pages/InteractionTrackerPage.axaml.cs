using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Rendering.Composition;
using SmoothScroll.Avalonia.Interaction;

namespace SmoothScroll.Avalonia.Sample.Views.Pages;

public partial class InteractionTrackerPage : ContentPage
{
    private InteractionTracker? _tracker;
    private InputElementInteractionSource? _interactionSource;

    public InteractionTrackerPage()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        // The compositor is available only after the page joins the visual tree.
        var compositor = ElementComposition.GetElementVisual(SourceBorder)!.Compositor;
        _tracker = compositor.CreateInteractionTracker(null);
        _tracker.MinPosition = default;
        _tracker.MaxPosition = new Vector3D(
            interactionCanvas.DesiredSize.Width - border2.DesiredSize.Width,
            interactionCanvas.DesiredSize.Height - border2.DesiredSize.Height, 0);
        _interactionSource = new InputElementInteractionSource(SourceBorder, _tracker);

        var animation = compositor.CreateExpressionAnimation("Vector3(tracker.Position.X, tracker.Position.Y, tracker.Position.Z)");
        var animation2 = compositor.CreateExpressionAnimation("Vector3(tracker.Position.Y, tracker.Position.X, tracker.Position.Z)");
        animation.SetReferenceParameter("tracker", _tracker);
        animation2.SetReferenceParameter("tracker", _tracker);
        ElementComposition.GetElementVisual(border2)!.StartAnimation("Translation", animation);
        ElementComposition.GetElementVisual(border3)!.StartAnimation("Translation", animation2);
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        _interactionSource?.Dispose();
        _interactionSource = null;
        ElementComposition.GetElementVisual(border2)?.StopAnimation("Translation");
        ElementComposition.GetElementVisual(border3)?.StopAnimation("Translation");
        _tracker?.Dispose();
        _tracker = null;
        base.OnUnloaded(e);
    }
}
