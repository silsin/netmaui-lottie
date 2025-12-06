using SkiaSharp.Extended.UI.Maui;

namespace LottieAnimation
{
    public partial class MainPage : ContentPage
    {
        private LottieViewModel _viewModel;

        public MainPage()
        {
            InitializeComponent();
            _viewModel = new LottieViewModel();
            BindingContext = _viewModel;
        }

        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            // Only seek if we are interacting (or basic logic: update progress)
            // Note: Duration might be zero if not loaded yet.
            if (LottieView.Duration.TotalMilliseconds > 0)
            {
               var newTime = TimeSpan.FromMilliseconds(LottieView.Duration.TotalMilliseconds * e.NewValue);
               LottieView.Progress = newTime;
            }
        }
    }
}
