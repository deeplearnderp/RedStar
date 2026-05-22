using System.Windows.Controls;
using RedStar.Services;
using RedStar.ViewModels;

namespace RedStar.Controls;

public partial class ConsolePanelControl : UserControl
{
    private ILoggingService? _logging;

    public ConsolePanelControl()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
    {
        if (_logging is not null)
            _logging.EntriesChanged -= OnEntriesChanged;

        if (e.NewValue is ConsoleViewModel vm)
        {
            _logging = vm.Logging;
            _logging.EntriesChanged += OnEntriesChanged;
            vm.UpdateCount();
        }
    }

    private void OnEntriesChanged(object? sender, EventArgs e)
    {
        if (DataContext is not ConsoleViewModel vm) return;
        vm.UpdateCount();

        if (!vm.AutoScroll) return;

        Dispatcher.BeginInvoke(() =>
        {
            if (LogList.Items.Count > 0)
                LogList.ScrollIntoView(LogList.Items[^1]);
        });
    }
}
