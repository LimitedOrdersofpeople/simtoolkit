using Windows.UI.Xaml.Controls;

using Windows.UI.Xaml;

namespace simtoolkit
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a <see cref="Frame">.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void ToggleSplitViewButton_Click(object sender, RoutedEventArgs e)
        {
            MainSplitMenu.IsPaneOpen = !MainSplitMenu.IsPaneOpen;
        }
    }
}
