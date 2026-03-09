using System.Reflection;
using System.Windows;
using System.Windows.Controls;
namespace SampleViewerMini;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private List<SampleInfo> _sampleInfos;

    public MainWindow()
    {
        InitializeComponent();

        _sampleInfos = GetSampleInfo();
        SampleList.ItemsSource = _sampleInfos;

        SampleContentPresenter.Content = Activator.CreateInstance(_sampleInfos[0].Type);
    }

    private List<SampleInfo> GetSampleInfo()
    {
        var pageTypes = from t in Assembly.GetExecutingAssembly().ExportedTypes
                        where t.GetTypeInfo().IsSubclassOf(typeof(UserControl)) && t.FullName!.Contains(".Samples")
                        select t;

        var sampleInfos = new List<SampleInfo>();
        foreach (var pageType in pageTypes)
        {
            sampleInfos.Add(new SampleInfo(pageType));
        }

        return sampleInfos;
    }

    private void SampleList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SampleContentPresenter.Content = Activator.CreateInstance((SampleList.SelectedItem as SampleInfo)!.Type);
    }
}

public class SampleInfo {
    public SampleInfo(Type type)
    {
        Name = type.GetCustomAttribute<SampleNameAttribute>()!.Name;
        Type = type;
    }

    public string Name { get; set; } = string.Empty;
    public Type Type { get; set; } = typeof(object);
}