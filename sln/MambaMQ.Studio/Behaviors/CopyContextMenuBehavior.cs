namespace MambaMQ.Studio.Behaviors;

public sealed class CopyContextMenuBehavior
{
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<CopyContextMenuBehavior, TextBlock, bool>("IsEnabled");

    static CopyContextMenuBehavior()
    {
        IsEnabledProperty.Changed.AddClassHandler<TextBlock>((textBlock, args) =>
        {
            if ((bool?)args.NewValue == true)
                textBlock.PointerPressed += OnTextBlockPointerPressed;
            else
                textBlock.PointerPressed -= OnTextBlockPointerPressed;
        });
    }

    public static bool GetIsEnabled(TextBlock textBlock)
        => textBlock.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(TextBlock textBlock, bool value)
        => textBlock.SetValue(IsEnabledProperty, value);

    public static void ShowEntityMenu(Control target, string copyValue, Action open)
    {
        MenuItem openItem = new() { Header = "Open" };
        openItem.Click += (_, _) => open();

        ContextMenu menu = CreateMenu(target, copyValue, openItem);
        menu.Open(target);
    }

    private static void OnTextBlockPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not TextBlock textBlock || !e.GetCurrentPoint(textBlock).Properties.IsRightButtonPressed)
            return;

        Control? ancestor = textBlock;
        while (ancestor is not null)
        {
            if (ancestor is CopyToastWindow)
                return;

            if (ancestor.ContextMenu is not null)
                return;

            ancestor = ancestor.GetVisualParent() as Control;
        }

        string copyValue = textBlock.Tag is bool booleanValue
            ? booleanValue.ToString().ToLowerInvariant()
            : textBlock.Text ?? string.Empty;

        if (textBlock.DataContext is QueueModel queue)
        {
            if (TopLevel.GetTopLevel(textBlock)?.DataContext is MainViewModel { ActiveDashboard.CurrentViewModel: QueuesViewModel viewModel })
            {
                ShowEntityMenu(textBlock, copyValue, () => viewModel.OpenQueueCommand.Execute(queue));
                e.Handled = true;
            }

            return;
        }

        if (textBlock.DataContext is ExchangeModel exchange)
        {
            if (TopLevel.GetTopLevel(textBlock)?.DataContext is MainViewModel { ActiveDashboard.CurrentViewModel: ExchangesViewModel viewModel })
            {
                ShowEntityMenu(textBlock, copyValue, () => viewModel.OpenExchangeCommand.Execute(exchange));
                e.Handled = true;
            }

            return;
        }

        ContextMenu copyMenu = CreateMenu(textBlock, copyValue);
        copyMenu.Open(textBlock);
        e.Handled = true;
    }

    private static ContextMenu CreateMenu(Control target, string copyValue, params MenuItem[] additionalItems)
    {
        ContextMenu menu = new();
        foreach (MenuItem item in additionalItems)
            menu.Items.Add(item);

        MenuItem copyItem = new() { Header = "Copy" };
        copyItem.Click += async (_, _) =>
        {
            TopLevel? topLevel = TopLevel.GetTopLevel(target);
            IClipboard? clipboard = topLevel?.Clipboard;
            if (clipboard is null)
                return;

            await clipboard.SetTextAsync(copyValue);
            if (topLevel is Window owner)
                CopyToastWindow.ShowCopied(owner, copyValue);
        };

        menu.Items.Add(copyItem);
        return menu;
    }
}
