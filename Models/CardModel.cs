using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MemoryMatch2.Models
{
    public class CardModel : INotifyPropertyChanged
    {
        private int pairId;
        private string content = string.Empty;
        private bool isFlipped;
        private bool isMatched;

        public event PropertyChangedEventHandler? PropertyChanged;

        public int PairId
        {
            get => pairId;
            set
            {
                pairId = value;
                OnPropertyChanged();
            }
        }

        public string Content
        {
            get => content;
            set
            {
                content = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayText));
            }
        }

        public bool IsFlipped
        {
            get => isFlipped;
            set
            {
                isFlipped = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayText));
            }
        }

        public bool IsMatched
        {
            get => isMatched;
            set
            {
                isMatched = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayText));
            }
        }

        public string DisplayText => (IsFlipped || IsMatched) ? Content : "?";

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}