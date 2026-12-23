namespace WPFDemo.ViewModel;

public partial class LineViewModel : ObservableObject
{
    [ObservableProperty]
    public partial ShapeViewModel From { get; set; }

    [ObservableProperty]
    public partial ShapeViewModel To { get; set; }
}
