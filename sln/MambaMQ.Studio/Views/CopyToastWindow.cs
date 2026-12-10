namespace MambaMQ.Studio.Views;

public sealed class CopyToastWindow : Window
{
    private static CopyToastWindow? _activeToast;
    private readonly Window _owner;
    private readonly TextBlock _messageText;
    private readonly DispatcherTimer _dismissTimer;

    private CopyToastWindow(Window owner)
    {
        _owner = owner;
        Width = 390;
        Height = 58;
        CanResize = false;
        ShowInTaskbar = false;
        ShowActivated = false;
        WindowDecorations = Avalonia.Controls.WindowDecorations.None;
        WindowStartupLocation = WindowStartupLocation.Manual;
        Background = Brushes.Transparent;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];

        _messageText = new TextBlock
        {
            FontSize = 14,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis,
            TextWrapping = TextWrapping.NoWrap
        };

        Content = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#E0111720")),
            BorderBrush = new SolidColorBrush(Color.Parse("#603D526B")),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(16, 10),
            BoxShadow = new BoxShadows(new BoxShadow
            {
                Blur = 18,
                OffsetY = 4,
                Color = Color.Parse("#80000000")
            }),
            Child = _messageText
        };

        _dismissTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.5) };
        _dismissTimer.Tick += OnDismissTimerTick;
        Closed += OnClosed;
    }

    public static void ShowCopied(Window owner, string value)
    {
        if (_activeToast is { IsVisible: true } currentToast)
        {
            if (ReferenceEquals(currentToast._owner, owner))
            {
                currentToast.SetMessage(value);
                currentToast.PlaceAtBottomRight();
                currentToast.RestartDismissTimer();
                return;
            }

            currentToast.Close();
        }

        CopyToastWindow toast = new(owner);
        _activeToast = toast;
        toast.SetMessage(value);
        toast.Show(owner);
        toast.PlaceAtBottomRight();
        toast.RestartDismissTimer();
    }

    private void SetMessage(string value)
    {
        string preview = string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (preview.Length > 48)
            preview = preview[..45] + "…";

        _messageText.Text = string.IsNullOrEmpty(preview)
            ? "Copied to clipboard"
            : $"Copied: “{preview}”";
    }

    private void PlaceAtBottomRight()
    {
        double left = Math.Max(0, _owner.ClientSize.Width - Width - 20);
        double top = Math.Max(0, _owner.ClientSize.Height - Height - 20);
        Position = _owner.PointToScreen(new Point(left, top));
    }

    private void RestartDismissTimer()
    {
        _dismissTimer.Stop();
        _dismissTimer.Start();
    }

    private void OnDismissTimerTick(object? sender, EventArgs e)
    {
        _dismissTimer.Stop();
        Close();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _dismissTimer.Stop();
        _dismissTimer.Tick -= OnDismissTimerTick;
        Closed -= OnClosed;

        if (ReferenceEquals(_activeToast, this))
            _activeToast = null;
    }
}
