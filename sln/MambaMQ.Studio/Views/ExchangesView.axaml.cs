namespace MambaMQ.Studio.Views;

public partial class ExchangesView : UserControl
{
    public ExchangesView()
    {
        InitializeComponent();

        Loaded += async (_, _) =>
        {
            if (DataContext is ExchangesViewModel viewModel)
                await viewModel.LoadCommand.ExecuteAsync(null);
        };
    }

    private async void CreateExchangeButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner ||
            DataContext is not ExchangesViewModel viewModel)
            return;

        CreateExchangeWindow window = new();
        ExchangeCreateOptions? options = await window.ShowDialog<ExchangeCreateOptions?>(owner);
        if (options is not null)
            await viewModel.CreateExchangeCommand.ExecuteAsync(options);
    }

    private void ExchangeRow_PointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is Border border)
            border.Background = new SolidColorBrush(Color.Parse("#1A2533"));
    }

    private void ExchangeRow_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsRightButtonPressed ||
            sender is not Border border ||
            border.DataContext is not ExchangeModel exchange ||
            DataContext is not ExchangesViewModel viewModel)
            return;

        string copyValue = GetExchangeCellValue(border, e, exchange);
        CopyContextMenuBehavior.ShowEntityMenu(border, copyValue, () => viewModel.OpenExchangeCommand.Execute(exchange));
        e.Handled = true;
    }

    private static string GetExchangeCellValue(Border border, PointerPressedEventArgs e, ExchangeModel exchange)
    {
        if (border.Child is not Grid grid)
            return exchange.Name;

        double x = e.GetPosition(grid).X;
        for (int index = 0; index < grid.ColumnDefinitions.Count; index++)
        {
            x -= grid.ColumnDefinitions[index].ActualWidth;
            if (x < 0)
                return index switch
                {
                    0 => exchange.Name,
                    1 => exchange.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    2 => exchange.BoundQueueCount.ToString(CultureInfo.InvariantCulture),
                    _ => exchange.Name
                };
        }

        return exchange.Name;
    }

    private void ExchangeRow_PointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is Border border)
            border.Background = Brushes.Transparent;
    }

    private void ExchangeRow_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (DataContext is not ExchangesViewModel viewModel ||
            sender is not Control control ||
            control.DataContext is not ExchangeModel exchange)
            return;

        viewModel.OpenExchangeCommand.Execute(exchange);
    }
}
