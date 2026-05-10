using System;
using System.Windows;
using System.Windows.Threading;

namespace VirtuellesMonster
{
    public partial class MainWindow : Window
    {
        private int hunger = 80;
        private int energy = 80;
        private int happiness = 80;

        private DispatcherTimer gameTimer;

        public MainWindow()
        {
            InitializeComponent();

            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromSeconds(2);
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            UpdateUI();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            hunger -= 10;
            energy -= 6;
            happiness -= 8;

            LimitValues();
            UpdateUI();
        }

        private void Feed_Click(object sender, RoutedEventArgs e)
        {
            hunger += 20;
            happiness += 1;
            energy -= 5;

            LimitValues();
            UpdateUI();
        }

        private void Play_Click(object sender, RoutedEventArgs e)
        {
            happiness += 20;
            energy -= 15;
            hunger -= 10;

            LimitValues();
            UpdateUI();
        }

        private void Sleep_Click(object sender, RoutedEventArgs e)
        {
            energy += 25;
            hunger -= 10;
            happiness -= 5;

            LimitValues();
            UpdateUI();
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            hunger = 80;
            energy = 80;
            happiness = 80;

            gameTimer.Start();
            UpdateUI();
        }

        private void LimitValues()
        {
            hunger = ClampValue(hunger, 0, 100);
            energy = ClampValue(energy, 0, 100);
            happiness = ClampValue(happiness, 0, 100);
        }

        private int ClampValue(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        private void UpdateUI()
        {
            HungerBar.Value = hunger;
            EnergyBar.Value = energy;
            HappinessBar.Value = happiness;

            if (hunger <= 0 || energy <= 0 || happiness <= 0)
            {
                PetEmoji.Text = "x_x\n/|_|\\\\";
                StatusText.Text = "Game Over! Versuche es nochmal!";
                gameTimer.Stop();
                return;
            }

            if (hunger < 30)
            {
                PetEmoji.Text = "/\\\\_/\\\\\n( •.• )";
                StatusText.Text = "Dein Monster ist hungrig.";
            }
            else if (energy < 30)
            {
                PetEmoji.Text = "/\\\\_-\\\\\n( -.- ) zZ";
                StatusText.Text = "Dein Monster ist müde.";
            }
            else if (happiness < 30)
            {
                PetEmoji.Text = "/\\\\_/\\\\\n( T_T )";
                StatusText.Text = "Dein Monster ist traurig.";
            }
            else
            {
                PetEmoji.Text = "/\\\\_/\\\\\n( •w• )";
                StatusText.Text = "Dein Monster ist glücklich!";
            }
        }
    }
}