using System;
using System.Linq;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SmoothScroll.Avalonia.Controls;
using SmoothScroll.Avalonia.Sample.ViewModels;

namespace SmoothScroll.Avalonia.Sample.Views.Pages;

public partial class ListPage : ContentPage
{
    private ScrollPresenter? _scrollPresenter;

    public ListPage()
    {
        InitializeComponent();
        DataContext = new ListViewModel();
    }

    public void BringRandomItemIntoView()
    {
        if (MyListBox.ItemCount == 0)
            return;

        var index = Random.Shared.Next(MyListBox.ItemCount);
        MyListBox.SelectedIndex = index;
        MyListBox.ScrollIntoView(index);
    }

    private void BringIntoViewButton_Click(object? sender, RoutedEventArgs e)
    {
        BringRandomItemIntoView();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _scrollPresenter = MyListBox.GetVisualDescendants().OfType<ScrollPresenter>().FirstOrDefault();
        _scrollPresenter?.ScrollAnimationStarting += OnScrollAnimationStarting;
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        _scrollPresenter?.ScrollAnimationStarting -= OnScrollAnimationStarting;
        _scrollPresenter = null;
        base.OnUnloaded(e);
    }

    private void OnScrollAnimationStarting(object? sender, ScrollAnimationStartingEventArgs e)
    {
        if (DataContext is not ListViewModel { AnimationType: ScrollAnimationType.Teleportation })
            return;

        var animation = e.Animation.Compositor.CreateVector3DKeyFrameAnimation();
        animation.Duration = TimeSpan.FromMilliseconds(1500);

        // Animate the first and last 10% of the distance, jumping over the middle at halfway.
        var start = e.StartingPosition;
        var end = e.EndPosition;
        var edge = (end.Y - start.Y) * 0.1;
        animation.InsertKeyFrame(0.499999f, new Vector3D(start.X, start.Y + edge, 0), new TeleportationEasing(easeOut: false));
        animation.InsertKeyFrame(0.5f, new Vector3D(start.X, end.Y - edge, 0), new StepEasing());
        animation.InsertKeyFrame(1, new Vector3D(end.X, end.Y, 0), new TeleportationEasing(easeOut: true));
        e.Animation = animation;
    }

    private sealed class TeleportationEasing(bool easeOut) : Easing
    {
        public override double Ease(double progress)
        {
            // With both Bezier controls at (1, 0), x = 1 - (1 - t)^3 and y = t^3.
            // The curve with both controls at (0, 1) is its time reversal.
            progress = Math.Clamp(progress, 0, 1);
            var t = 1 - Math.Cbrt(easeOut ? progress : 1 - progress);
            var y = t * t * t;
            return easeOut ? 1 - y : y;
        }
    }

    private sealed class StepEasing : Easing
    {
        public override double Ease(double progress) => progress < 0.5 ? 0 : 1;
    }
}
