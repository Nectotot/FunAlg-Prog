using System.Windows;

namespace FunAlg_Prog;

public partial class MainWindow : Window
{
    private CityProject project = new CityProject();
    private bool started = false;

    public MainWindow()
    {
        InitializeComponent();

        for (int i = 1; i <= 12; i++)
        {
            TeamBox.Items.Add(i);
        }
        TeamBox.SelectedIndex = 0;

        started = true;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateScene();
        project.SaveChartsPng(ChartCanvas, "charts.png");
    }

    private void SettingsChanged(object sender, RoutedEventArgs e)
    {
        if (!started)
        {
            return;
        }

        UpdateScene();
    }

    private void UpdateScene()
    {
        if (TeamBox.SelectedItem != null)
        {
            project.Team = (int)TeamBox.SelectedItem;
        }

        project.RandomLights = LightsCheck.IsChecked == true;
        project.ShowBranchTree = BranchCheck.IsChecked == true;
        project.ShowNumbers = NumbersCheck.IsChecked == true;

        string report = project.Run(CityCanvas, ChartCanvas);
        ReportBox.Text = report;
    }

    private void SaveChartsClick(object sender, RoutedEventArgs e)
    {
        project.SaveChartsPng(ChartCanvas, "charts.png");
        MessageBox.Show("Файл charts.png сохранён");
    }
}
