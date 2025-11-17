using System;
using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Proekt
{
    public partial class MainWindow : Window
    {
        private Stopwatch timer = new Stopwatch();
        private string currentExercise = "";
        private int totalChars = 0;
        private int mistakes = 0;
        private bool isRussian = true;
        private string currentLevel = "easy";

       
        private Dictionary<string, string[]> russianExercises = new Dictionary<string, string[]>
        {
            ["easy"] = new string[] {
                "мама мыла раму",
                "кот сидит на окне",
                "дом стоит у реки",
                "солнце светит ярко",
                "дети играют в парке"
            },
            ["medium"] = new string[] {
                "быстро печатать текст без ошибок",
                "программирование это интересно",
                "сегодня хорошая погода для прогулки",
                "компьютер помогает в учебе",
                "техника слепой печати полезна"
            },
            ["hard"] = new string[] {
                "Съешь же ещё этих мягких французских булок, да выпей чаю",
                "Любя, съешь щипцы, — вздохнёт мэр, — кайф жгуч",
                "Эх, чужак! Общий съём цен шляп (юфть) — вдрызг!",
                "В чащах юга жил бы цитрус? Да, но фальшивый экземпляр!"
            }
        };

        private Dictionary<string, string[]> englishExercises = new Dictionary<string, string[]>
        {
            ["easy"] = new string[] {
                "hello world",
                "cat sits on mat",
                "sun is shining",
                "I like programming",
                "good morning all"
            },
            ["medium"] = new string[] {
                "the quick brown fox jumps over the lazy dog",
                "practice makes perfect in typing skills",
                "computer programming is very interesting",
                "learning to type without looking is useful",
                "this is a simple typing trainer application"
            },
            ["hard"] = new string[] {
                "The jovial wizard quickly conjured up five dozen magical potions",
                "Pack my box with five dozen liquor jugs and enjoy the challenge",
                "How vexingly quick daft zebras jump over the lazy brown fox",
                "Amazingly few discotheques provide jukeboxes for quality entertainment"
            }
        };

        
        private Dictionary<string, (int speed, int accuracy)> levelRequirements = new Dictionary<string, (int, int)>
        {
            ["easy"] = (30, 85),    
            ["medium"] = (60, 90),  
            ["hard"] = (100, 95)    
        };

        
        private Dictionary<string, string> levelNames = new Dictionary<string, string>
        {
            ["easy"] = "Новичок",
            ["medium"] = "Средний",
            ["hard"] = "Продвинутый"
        };

        public MainWindow()
        {
            InitializeComponent();
            LanguageComboBox.SelectedIndex = 0; 
            LevelComboBox.SelectedIndex = 0; 
            UpdateLevelDisplay();
        }

        private void LanguageChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LanguageComboBox.SelectedItem is ComboBoxItem item)
            {
                isRussian = item.Tag.ToString() == "ru";
                ResetGame();
            }
        }

        private void LevelChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LevelComboBox.SelectedItem is ComboBoxItem item)
            {
                currentLevel = item.Tag.ToString();
                UpdateLevelDisplay();
                ResetGame();
            }
        }

        private void UpdateLevelDisplay()
        {
            string levelName = levelNames[currentLevel];
            var requirements = levelRequirements[currentLevel];
            LevelTextBlock.Text = $"Уровень: {levelName}";
            StatusTextBlock.Text = $"Требуется: {requirements.speed} зн/мин, {requirements.accuracy}% точность";
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartGame();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ResetGame();
        }

        private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentExercise)) return;

            string userText = InputTextBox.Text;
            totalChars = userText.Length;

            
            mistakes = 0;
            for (int i = 0; i < userText.Length; i++)
            {
                if (i >= currentExercise.Length || userText[i] != currentExercise[i])
                {
                    mistakes++;
                }
            }

            
            UpdateStatistics();

            
            if (userText == currentExercise)
            {
                FinishExercise();
            }
        }

        private void StartGame()
        {
            
            var exercises = isRussian ? russianExercises[currentLevel] : englishExercises[currentLevel];
            Random random = new Random();
            currentExercise = exercises[random.Next(exercises.Length)];

            ExerciseTextBlock.Text = currentExercise;
            InputTextBox.Text = "";
            InputTextBox.IsEnabled = true;
            InputTextBox.Focus();

          
            timer.Restart();
            StartButton.IsEnabled = false;

            
            _ = UpdateTimerAsync();

            StatusTextBlock.Text = "Печатайте!";
        }

        private async Task UpdateTimerAsync()
        {
            while (InputTextBox.IsEnabled)
            {
                TimerTextBlock.Text = $"Время: {timer.Elapsed.Seconds}с";
                await Task.Delay(1000);
            }
        }

        private void UpdateStatistics()
        {
            
            double minutes = timer.Elapsed.TotalMinutes;
            int speed = minutes > 0 ? (int)(totalChars / minutes) : 0;

           
            double accuracy = totalChars > 0 ? (1.0 - (double)mistakes / totalChars) * 100 : 100;

            SpeedTextBlock.Text = $"Скорость: {speed} зн/мин";
            AccuracyTextBlock.Text = $"Точность: {accuracy:F1}%";
        }

        private void FinishExercise()
        {
            timer.Stop();
            InputTextBox.IsEnabled = false;
            StartButton.IsEnabled = true;

            double minutes = timer.Elapsed.TotalMinutes;
            int speed = minutes > 0 ? (int)(totalChars / minutes) : 0;
            double accuracy = totalChars > 0 ? (1.0 - (double)mistakes / totalChars) * 100 : 100;

            
            ShowResultsPopup(speed, accuracy);

            
            var requirements = levelRequirements[currentLevel];
            bool levelPassed = speed >= requirements.speed && accuracy >= requirements.accuracy;

            string message = levelPassed ?
                $"Уровень пройден! " :
                "Упражнение завершено! ";

            message += $"Скорость: {speed} зн/мин, Точность: {accuracy:F1}%";

            if (levelPassed)
            {
                message += "\nПоздравляем! Вы можете перейти на следующий уровень!";
            }
            else
            {
                message += $"\nДля перехода нужно: {requirements.speed} зн/мин и {requirements.accuracy}% точность";
            }

            StatusTextBlock.Text = message;
        }

        private void ShowResultsPopup(int speed, double accuracy)
        {
            
            ResultSpeed.Text = $"{speed} зн/мин";
            ResultAccuracy.Text = $"{accuracy:F1}%";
            ResultTime.Text = $"{timer.Elapsed.Seconds} сек";
            ResultMistakes.Text = $"{mistakes}";
            ResultLevel.Text = levelNames[currentLevel];

            
            ResultsPopup.IsOpen = true;
        }

        private void CloseResults_Click(object sender, RoutedEventArgs e)
        {
           
            ResultsPopup.IsOpen = false;
        }

        private void ResetGame()
        {
            timer.Stop();
            currentExercise = "";
            totalChars = 0;
            mistakes = 0;

            ExerciseTextBlock.Text = "Нажмите Старт чтобы начать";
            InputTextBox.Text = "";
            InputTextBox.IsEnabled = false;

            TimerTextBlock.Text = "Время: 0с";
            SpeedTextBlock.Text = "Скорость: 0 зн/мин";
            AccuracyTextBlock.Text = "Точность: 100%";
            UpdateLevelDisplay();

            StartButton.IsEnabled = true;

            
            ResultsPopup.IsOpen = false;
        }
    }
}