using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TrenzaIA.Wpf.Models;

namespace TrenzaIA.Wpf.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private DashboardData _data = new();

        public DashboardData Data
        {
            get => _data;
            set
            {
                if (SetField(ref _data, value))
                {
                    OnPropertyChanged(nameof(WelcomeText));
                    OnPropertyChanged(nameof(GlobalScoreText));
                    OnPropertyChanged(nameof(MaxScoreText));
                    OnPropertyChanged(nameof(PercentileText));
                    OnPropertyChanged(nameof(PercentileDesc));
                    OnPropertyChanged(nameof(SimulacrosText));
                    OnPropertyChanged(nameof(SimulacrosDesc));
                    OnPropertyChanged(nameof(StreakText));
                    OnPropertyChanged(nameof(GlobalPercentage));
                    OnPropertyChanged(nameof(GlobalPercentageLabel));
                    OnPropertyChanged(nameof(AreaPerformances));
                    OnPropertyChanged(nameof(ProgressHistory));
                    OnPropertyChanged(nameof(NextSimulacroDate));
                    OnPropertyChanged(nameof(UserName));
                    OnPropertyChanged(nameof(UserRole));
                    OnPropertyChanged(nameof(UserInitials));
                }
            }
        }

        public string WelcomeText => $"¡Hola, {Data.UserName}!";
        public string GlobalScoreText => Data.GlobalScore.ToString();
        public string MaxScoreText => $"de {Data.MaxGlobalScore}";
        public string PercentileText => Data.Percentile.ToString();
        public string PercentileDesc => $"Estás por encima del\n{Data.Percentile}% de los estudiantes";
        public string SimulacrosText => Data.SimulacrosCompleted.ToString();
        public string SimulacrosDesc => $"de {Data.SimulacrosRecommended} recomendados";
        public string StreakText => Data.PracticeStreak.ToString();
        public double GlobalPercentage => Data.GlobalPercentage;
        public string GlobalPercentageLabel => $"{(int)Data.GlobalPercentage}%";
        public List<AreaPerformance> AreaPerformances => Data.AreaPerformances;
        public List<SimulacroScore> ProgressHistory => Data.ProgressHistory;
        public string NextSimulacroDate => Data.NextSimulacroDate;
        public string UserName => Data.UserName + " López";
        public string UserRole => Data.UserRole;
        public string UserInitials => Data.UserInitials;
    }
}
