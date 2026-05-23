using System.Collections.Generic;

namespace TrenzaIA.Wpf.Models
{
    public class AreaPerformance
    {
        public string AreaName { get; set; } = "";
        public string Icon { get; set; } = "";
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public double Percentage => (double)Score / MaxScore * 100;
        public string PercentageText => $"{(int)Percentage}%";
        public string ScoreText => $"{Score} / {MaxScore}";
    }

    public class SimulacroScore
    {
        public string Label { get; set; } = "";
        public int Score { get; set; }
    }

    public class DashboardData
    {
        public string UserName { get; set; } = "María";
        public string UserRole { get; set; } = "Estudiante";
        public string UserInitials { get; set; } = "ML";
        public int GlobalScore { get; set; } = 312;
        public int MaxGlobalScore { get; set; } = 500;
        public double GlobalPercentage => (double)GlobalScore / MaxGlobalScore * 100;
        public int Percentile { get; set; } = 68;
        public int SimulacrosCompleted { get; set; } = 6;
        public int SimulacrosRecommended { get; set; } = 10;
        public int PracticeStreak { get; set; } = 7;
        public string NextSimulacroDate { get; set; } = "24 de mayo de 2025";

        public List<AreaPerformance> AreaPerformances { get; set; } = new()
        {
            new() { AreaName = "Lectura Crítica", Icon = "📖", Score = 360, MaxScore = 500 },
            new() { AreaName = "Matemáticas",     Icon = "∑",  Score = 290, MaxScore = 500 },
            new() { AreaName = "Sociales y Ciudadanas", Icon = "👥", Score = 315, MaxScore = 500 },
            new() { AreaName = "Ciencias Naturales",   Icon = "🌿", Score = 270, MaxScore = 500 },
            new() { AreaName = "Inglés",               Icon = "🌐", Score = 335, MaxScore = 500 },
        };

        public List<SimulacroScore> ProgressHistory { get; set; } = new()
        {
            new() { Label = "Simulacro 1", Score = 400 },
            new() { Label = "Simulacro 2", Score = 245 },
            new() { Label = "Simulacro 3", Score = 278 },
            new() { Label = "Simulacro 4", Score = 289 },
            new() { Label = "Simulacro 5", Score = 305 },
            new() { Label = "Simulacro 6", Score = 312 },
        };
    }
}
