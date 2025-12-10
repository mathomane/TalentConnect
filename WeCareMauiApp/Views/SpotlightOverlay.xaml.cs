using Microsoft.Maui.Controls;

namespace WeCareMauiApp.Views;

public partial class SpotlightOverlay : ContentView
{
    private bool _isAnimating = false;

    public SpotlightOverlay()
    {
        InitializeComponent();
    }

    public async Task HighlightElement(VisualElement element, string tooltipText = "")
    {
        if (element == null) return;

        try
        {
            // Get element position on screen
            var bounds = element.GetAbsolutePosition();
            
            if (bounds.HasValue)
            {
                // Position spotlight circle over the element
                var centerX = bounds.Value.X + (element.Width / 2) - 75; // 75 is half of spotlight size
                var centerY = bounds.Value.Y + (element.Height / 2) - 75;
                
                AbsoluteLayout.SetLayoutBounds(SpotlightCircle, new Rect(centerX, centerY, 150, 150));
                
                // Position arrow above the element
                AbsoluteLayout.SetLayoutBounds(SpotlightArrow, 
                    new Rect(bounds.Value.X + (element.Width / 2) - 20, bounds.Value.Y - 50, 40, 40));
                
                // Make spotlight visible
                SpotlightCircle.IsVisible = true;
                SpotlightArrow.IsVisible = true;
                
                // Start pulsing animation
                _ = PulseAnimation();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Spotlight error: {ex.Message}");
        }
    }

    private async Task PulseAnimation()
    {
        _isAnimating = true;
        
        while (_isAnimating && SpotlightCircle.IsVisible)
        {
            // Pulse the spotlight
            await SpotlightCircle.ScaleTo(1.1, 800, Easing.SinInOut);
            await SpotlightCircle.ScaleTo(1.0, 800, Easing.SinInOut);
            
            // Bounce the arrow
            await SpotlightArrow.TranslateTo(0, -10, 400, Easing.SinInOut);
            await SpotlightArrow.TranslateTo(0, 0, 400, Easing.SinInOut);
        }
    }

    public void HideSpotlight()
    {
        _isAnimating = false;
        SpotlightCircle.IsVisible = false;
        SpotlightArrow.IsVisible = false;
    }
}

public static class VisualElementExtensions
{
    public static Point? GetAbsolutePosition(this VisualElement element)
    {
        try
        {
            var x = element.X;
            var y = element.Y;
            
            var parent = element.Parent as VisualElement;
            while (parent != null)
            {
                x += parent.X;
                y += parent.Y;
                parent = parent.Parent as VisualElement;
            }
            
            return new Point(x, y);
        }
        catch
        {
            return null;
        }
    }
}
