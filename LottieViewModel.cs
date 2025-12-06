using System.ComponentModel;
using System.Windows.Input;

namespace LottieAnimation
{
    public class LottieViewModel : INotifyPropertyChanged
    {
        private bool _isPlaying = true;
        private TimeSpan _progress;
        private TimeSpan _duration = TimeSpan.FromSeconds(5); // Default, will update

        public event PropertyChangedEventHandler? PropertyChanged;

        public LottieViewModel()
        {
            PlayPauseCommand = new Command(() => IsPlaying = !IsPlaying);
        }

        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                if (_isPlaying != value)
                {
                    _isPlaying = value;
                    OnPropertyChanged(nameof(IsPlaying));
                    OnPropertyChanged(nameof(PlayPauseText));
                }
            }
        }

        public string PlayPauseText => IsPlaying ? "Pause" : "Play";

        public TimeSpan Progress
        {
            get => _progress;
            set
            {
                if (_progress != value)
                {
                    _progress = value;
                    OnPropertyChanged(nameof(Progress));
                    // If user scrubs, we might want to pause? Or just let it update.
                }
            }
        }

        public TimeSpan Duration
        {
            get => _duration;
            set
            {
                if (_duration != value)
                {
                    _duration = value;
                    OnPropertyChanged(nameof(Duration));
                }
            }
        }

        public ICommand PlayPauseCommand { get; }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
