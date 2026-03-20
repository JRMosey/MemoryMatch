using System.Collections.ObjectModel;
using System.Windows.Input;
using MemoryMatch2.Models;

namespace MemoryMatch2.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
        private int score;
        private int timeLeft;
        private int totalTime;
        private double progressValue;
        private string selectedTheme = string.Empty;
        private string selectedDifficulty = string.Empty;
        private string gameMessage = string.Empty;
        private bool isGameRunning;

        private CardModel? firstSelectedCard;
        private CardModel? secondSelectedCard;
        private bool isBusy;

        public ObservableCollection<CardModel> Cards { get; set; }

        public List<string> Themes { get; set; }
        public List<string> Difficulties { get; set; }

        public ICommand StartGameCommand { get; }
        public ICommand RestartGameCommand { get; }
        public ICommand CardTappedCommand { get; }

        public int Score
        {
            get => score;
            set
            {
                score = value;
                OnPropertyChanged();
            }
        }

        public int TimeLeft
        {
            get => timeLeft;
            set
            {
                timeLeft = value;
                OnPropertyChanged();
            }
        }

        public int TotalTime
        {
            get => totalTime;
            set
            {
                totalTime = value;
                OnPropertyChanged();
            }
        }

        public double ProgressValue
        {
            get => progressValue;
            set
            {
                progressValue = value;
                OnPropertyChanged();
            }
        }

        public string SelectedTheme
        {
            get => selectedTheme;
            set
            {
                selectedTheme = value;
                OnPropertyChanged();
            }
        }

        public string SelectedDifficulty
        {
            get => selectedDifficulty;
            set
            {
                selectedDifficulty = value;
                OnPropertyChanged();
            }
        }

        public string GameMessage
        {
            get => gameMessage;
            set
            {
                gameMessage = value;
                OnPropertyChanged();
            }
        }

        public bool IsGameRunning
        {
            get => isGameRunning;
            set
            {
                isGameRunning = value;
                OnPropertyChanged();
            }
        }

        public GameViewModel()
        {
            Cards = new ObservableCollection<CardModel>();

            Themes = new List<string>
            {
                "Football",
                "Alimentation",
                "Animaux"
            };

            Difficulties = new List<string>
            {
                "Facile",
                "Moyen",
                "Difficile"
            };

            SelectedTheme = "Football";
            SelectedDifficulty = "Facile";

            Score = 0;
            TimeLeft = 60;
            TotalTime = 60;
            ProgressValue = 1.0;
            GameMessage = "Choisis un mode et démarre la partie.";
            IsGameRunning = false;

            StartGameCommand = new Command(StartGame);
            RestartGameCommand = new Command(StartGame);
            CardTappedCommand = new Command<CardModel>(async (card) => await OnCardTapped(card));
        }

        private void StartGame()
        {
            Score = 0;
            TotalTime = GetTimeByDifficulty();
            TimeLeft = TotalTime;
            ProgressValue = 1.0;
            GameMessage = "Partie en cours...";
            IsGameRunning = true;

            firstSelectedCard = null;
            secondSelectedCard = null;
            isBusy = false;

            GenerateCards();
            StartTimer();
        }

        private int GetPairsCountByDifficulty()
        {
            return SelectedDifficulty switch
            {
                "Facile" => 4,
                "Moyen" => 6,
                "Difficile" => 8,
                _ => 4
            };
        }

        private int GetTimeByDifficulty()
        {
            return SelectedDifficulty switch
            {
                "Facile" => 40,
                "Moyen" => 55,
                "Difficile" => 70,
                _ => 40
            };
        }

        private void GenerateCards()
        {
            Cards.Clear();

            List<string> themeItems = GetThemeItems();
            int pairsCount = GetPairsCountByDifficulty();

            List<CardModel> generatedCards = new List<CardModel>();

            for (int i = 0; i < pairsCount; i++)
            {
                string content = themeItems[i];

                generatedCards.Add(new CardModel
                {
                    PairId = i,
                    Content = content,
                    IsFlipped = false,
                    IsMatched = false
                });

                generatedCards.Add(new CardModel
                {
                    PairId = i,
                    Content = content,
                    IsFlipped = false,
                    IsMatched = false
                });
            }

            Random random = new Random();
            generatedCards = generatedCards.OrderBy(c => random.Next()).ToList();

            foreach (var card in generatedCards)
            {
                Cards.Add(card);
            }
        }

        private List<string> GetThemeItems()
        {
            return SelectedTheme switch
            {
                "Football" => new List<string> { "⚽", "🏆", "🥅", "👟", "🟥", "🟨", "🎯", "📣" },
                "Alimentation" => new List<string> { "🍕", "🍔", "🍎", "🍌", "🍇", "🍩", "🍟", "🌮" },
                "Animaux" => new List<string> { "🐶", "🐱", "🦁", "🐼", "🐵", "🐸", "🐯", "🐰" },
                _ => new List<string> { "⭐", "🌙", "☀️", "❤️", "🔥", "❄️", "🍀", "🎵" }
            };
        }

        private async Task OnCardTapped(CardModel? card)
        {
            if (card == null || isBusy || !IsGameRunning)
                return;

            if (card.IsFlipped || card.IsMatched)
                return;

            card.IsFlipped = true;

            if (firstSelectedCard == null)
            {
                firstSelectedCard = card;
                return;
            }

            if (secondSelectedCard == null)
            {
                secondSelectedCard = card;
                isBusy = true;

                await CheckForMatch();
            }
        }

        private async Task CheckForMatch()
        {
            if (firstSelectedCard == null || secondSelectedCard == null)
                return;

            if (firstSelectedCard.PairId == secondSelectedCard.PairId)
            {
                firstSelectedCard.IsMatched = true;
                secondSelectedCard.IsMatched = true;

                Score += 10;
                GameMessage = "Bonne paire !";
            }
            else
            {
                GameMessage = "Mauvaise paire...";
                await Task.Delay(800);

                firstSelectedCard.IsFlipped = false;
                secondSelectedCard.IsFlipped = false;
            }

            firstSelectedCard = null;
            secondSelectedCard = null;
            isBusy = false;

            CheckIfGameWon();
        }

        private void CheckIfGameWon()
        {
            if (Cards.Count > 0 && Cards.All(c => c.IsMatched))
            {
                IsGameRunning = false;
                ProgressValue = 0;
                GameMessage = "Bravo ! Tu as trouvé toutes les paires !";
            }
        }

        private void StartTimer()
        {
            var dispatcher = Application.Current?.Dispatcher;

            if (dispatcher == null)
                return;

            dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
            {
                if (!IsGameRunning)
                    return false;

                if (TimeLeft > 0)
                {
                    TimeLeft--;
                    ProgressValue = (double)TimeLeft / TotalTime;
                    return true;
                }

                EndGameByTime();
                return false;
            });
        }

        private void EndGameByTime()
        {
            IsGameRunning = false;
            TimeLeft = 0;
            ProgressValue = 0;
            GameMessage = "Temps écoulé ! Partie terminée.";
        }
    }
}