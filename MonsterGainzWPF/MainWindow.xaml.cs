using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace MonsterGainzWPF
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Goal> Goals = new ObservableCollection<Goal>();
        private ObservableCollection<Plan> Plans = new ObservableCollection<Plan>();
        private UserData currentUser = new UserData();

        private string dataFolder;
        private string goalsFile;
        private string plansFile;
        private string userFile;

        private DispatcherTimer quoteTimer;
        private string[] quotes = new[]
        {
            "'They can crack jokes...But I'm living my life, I'm doing it.What are you doing?' - Jay Cutler",
            "'Forget failure.Forget mistakes.Forget everything, except what you're going to do now. And do it.' - Lou Ferrigno"
            
        };
        private int quoteIndex = 0;

        public MainWindow()
        {
            InitializeComponent();

            
            dataFolder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MonsterGainzWPF");
            Directory.CreateDirectory(dataFolder);
            goalsFile = System.IO.Path.Combine(dataFolder, "goals.json");
            plansFile = System.IO.Path.Combine(dataFolder, "plans.json");
            userFile = System.IO.Path.Combine(dataFolder, "userdata.json");

            GoalsList.ItemsSource = Goals;
            PlansList.ItemsSource = Plans;

            LoadAll();

            
            QuoteText.Text = quotes[0];
            quoteTimer = new DispatcherTimer();
            quoteTimer.Interval = TimeSpan.FromSeconds(3);
            quoteTimer.Tick += QuoteTimer_Tick;
            quoteTimer.Start();
        }

        private void QuoteTimer_Tick(object? sender, EventArgs e)
        {
            quoteIndex = (quoteIndex + 1) % quotes.Length;
            QuoteText.Text = quotes[quoteIndex];
        }

      
        private void AddGoal_Click(object sender, RoutedEventArgs e)
        {
            var text = GoalInput.Text?.Trim();
            if (string.IsNullOrEmpty(text)) return;
            var g = new Goal { Id = Guid.NewGuid(), Text = text, IsDone = false };
            Goals.Add(g);
            GoalInput.Clear();
            SaveGoals();
        }

        private void DeleteGoal_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag != null)
            {
                if (Guid.TryParse(b.Tag.ToString(), out var id))
                {
                    var item = FindGoal(id);
                    if (item != null) { Goals.Remove(item); SaveGoals(); }
                }
            }
        }

        private Goal? FindGoal(Guid id) => System.Linq.Enumerable.FirstOrDefault(Goals, g => g.Id == id);

        private void GoalToggled_Checked(object sender, RoutedEventArgs e)
        {
            SaveGoals();
        }

       
        private void AddPlan_Click(object sender, RoutedEventArgs e)
        {
            var text = PlanInput.Text?.Trim();
            if (string.IsNullOrEmpty(text)) return;
            DateTime date = PlanDate.SelectedDate ?? DateTime.Today;
            var timeText = PlanTime.Text?.Trim() ?? string.Empty;
            
            var p = new Plan { Id = Guid.NewGuid(), Text = text, Date = date, Time = timeText, IsDone = false };
            Plans.Add(p);
            PlanInput.Clear();
            PlanTime.Clear();
            PlanDate.SelectedDate = null;
            SavePlans();
        }

        private void DeletePlan_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag != null)
            {
                if (Guid.TryParse(b.Tag.ToString(), out var id))
                {
                    var item = FindPlan(id);
                    if (item != null) { Plans.Remove(item); SavePlans(); }
                }
            }
        }

        private Plan? FindPlan(Guid id) => System.Linq.Enumerable.FirstOrDefault(Plans, p => p.Id == id);

        private void PlanToggled_Checked(object sender, RoutedEventArgs e)
        {
            SavePlans();
        }

        
        private void SaveUserData_Click(object sender, RoutedEventArgs e)
        {
            currentUser.Name = NameInput.Text?.Trim() ?? string.Empty;
            currentUser.Gender = (GenderInput.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;
            if (int.TryParse(AgeInput.Text, out var age)) currentUser.Age = age;
            if (double.TryParse(HeightInput.Text, out var h)) currentUser.Height = h;
            if (double.TryParse(WeightInput.Text, out var w)) currentUser.Weight = w;

            SaveUser();
            RefreshUserInfo();
        }

        private void CalcBmi_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(HeightInput.Text, out var hCm) && double.TryParse(WeightInput.Text, out var kg))
            {
                var h = hCm / 100.0;
                if (h > 0)
                {
                    var bmi = kg / (h * h);
                    BmiResult.Text = $"BMI: {bmi:F2}";
                }
                else BmiResult.Text = "Nieprawidłowy wzrost";
            }
            else
            {
                BmiResult.Text = "Podaj poprawne wartości wagi i wzrostu";
            }
        }

        
        private void LoadAll()
        {
            LoadGoals();
            LoadPlans();
            LoadUser();
            RefreshUserInfo();
        }

        private void LoadGoals()
        {
            try
            {
                if (File.Exists(goalsFile))
                {
                    var text = File.ReadAllText(goalsFile);
                    var arr = JsonSerializer.Deserialize<Goal[]>(text);
                    Goals.Clear();
                    if (arr != null)
                    {
                        foreach (var g in arr) { Goals.Add(g); }
                    }
                }
            }
            catch { }
        }

        private void SaveGoals()
        {
            try
            {
                var opts = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(goalsFile, JsonSerializer.Serialize(Goals, opts));
            }
            catch { }
        }

        private void LoadPlans()
        {
            try
            {
                if (File.Exists(plansFile))
                {
                    var text = File.ReadAllText(plansFile);
                    var arr = JsonSerializer.Deserialize<Plan[]>(text);
                    Plans.Clear();
                    if (arr != null) foreach (var p in arr) Plans.Add(p);
                }
            }
            catch { }
        }

        private void SavePlans()
        {
            try
            {
                var opts = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(plansFile, JsonSerializer.Serialize(Plans, opts));
            }
            catch { }
        }

        private void LoadUser()
        {
            try
            {
                if (File.Exists(userFile))
                {
                    var text = File.ReadAllText(userFile);
                    var ud = JsonSerializer.Deserialize<UserData>(text);
                    if (ud != null) currentUser = ud;

                   
                    NameInput.Text = currentUser.Name;
                   
                    foreach (ComboBoxItem item in GenderInput.Items)
                    {
                        if ((item.Content?.ToString() ?? string.Empty) == currentUser.Gender) { GenderInput.SelectedItem = item; break; }
                    }
                    AgeInput.Text = currentUser.Age > 0 ? currentUser.Age.ToString() : string.Empty;
                    HeightInput.Text = currentUser.Height > 0 ? currentUser.Height.ToString() : string.Empty;
                    WeightInput.Text = currentUser.Weight > 0 ? currentUser.Weight.ToString() : string.Empty;
                }
            }
            catch { }
        }

        private void SaveUser()
        {
            try
            {
                var opts = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(userFile, JsonSerializer.Serialize(currentUser, opts));
            }
            catch { }
        }

        private void RefreshUserInfo()
        {
            UserInfo.Text = currentUser.ToDisplay();
        }
    }

    public class Goal : INotifyPropertyChanged
    {
        public Guid Id { get; set; }
        private string text = string.Empty;
        public string Text { get => text; set { text = value; OnPropertyChanged(nameof(Text)); } }
        private bool isDone;
        public bool IsDone { get => isDone; set { isDone = value; OnPropertyChanged(nameof(IsDone)); } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class Plan : INotifyPropertyChanged
    {
        public Guid Id { get; set; }
        private string text = string.Empty;
        public string Text { get => text; set { text = value; OnPropertyChanged(nameof(Text)); } }
        private DateTime date = DateTime.Today;
        public DateTime Date { get => date; set { date = value; OnPropertyChanged(nameof(Date)); } }
        private string time = string.Empty;
        public string Time { get => time; set { time = value; OnPropertyChanged(nameof(Time)); } }
        private bool isDone;
        public bool IsDone { get => isDone; set { isDone = value; OnPropertyChanged(nameof(IsDone)); } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class UserData
    {
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int Age { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }

        public string ToDisplay()
        {
            if (string.IsNullOrEmpty(Name)) return "Brak danych";
            return $"Imię: {Name}\nPłeć: {Gender}\nWiek: {Age}\nWzrost: {Height} cm\nWaga: {Weight} kg";
        }
    }
}