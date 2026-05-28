using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrenzaIA.Wpf.Models;
using TrenzaIA.Wpf.Models.Entities;
using TrenzaIA.Wpf.ViewModels.Services;

namespace TrenzaIA.Wpf.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly DashboardService _dashboardService = new();

        // ── Datos del dashboard ───────────────────────────────────────────────
        private DashboardData _data = new();
        public DashboardData Data
        {
            get => _data;
            private set
            {
                if (SetField(ref _data, value))
                    NotificarTodas();
            }
        }

        // ── Estado de carga ───────────────────────────────────────────────────
        private bool _isCargando = true;
        public bool IsCargando
        {
            get => _isCargando;
            private set => SetField(ref _isCargando, value);
        }

        private string _mensajeCarga = "Cargando datos...";
        public string MensajeCarga
        {
            get => _mensajeCarga;
            private set => SetField(ref _mensajeCarga, value);
        }

        // ── Propiedades derivadas (expuestas al XAML) ─────────────────────────
        public string WelcomeText          => $"¡Hola, {Data.UserName}!";
        public string GlobalScoreText      => Data.GlobalScore.ToString();
        public string MaxScoreText         => $"de {Data.MaxGlobalScore}";
        public string PercentileText       => Data.Percentile.ToString();
        public string PercentileDesc       => $"Estás por encima del\n{Data.Percentile}% de los estudiantes";
        public string SimulacrosText       => Data.SimulacrosCompleted.ToString();
        public string SimulacrosDesc       => $"de {Data.SimulacrosRecommended} recomendados";
        public string StreakText           => Data.PracticeStreak.ToString();
        public double GlobalPercentage     => Data.GlobalPercentage;
        public string GlobalPercentageLabel => $"{(int)Data.GlobalPercentage}%";
        public List<AreaPerformance>  AreaPerformances => Data.AreaPerformances;
        public List<SimulacroScore>   ProgressHistory  => Data.ProgressHistory;
        public string NextSimulacroDate    => Data.NextSimulacroDate;
        public string UserName             => Data.UserName;
        public string UserRole             => Data.UserRole;
        public string UserInitials         => Data.UserInitials;

        // ── Constructor ───────────────────────────────────────────────────────
        public MainViewModel()
        {
            _ = CargarDatosAsync();
        }

        // ── Carga asíncrona ───────────────────────────────────────────────────
        public async Task CargarDatosAsync()
        {
            try
            {
                IsCargando = true;
                MensajeCarga = "Cargando datos del dashboard...";

                int usuarioId = TokenStorage.UsuarioId;

                if (usuarioId <= 0)
                {
                    // No hay sesión activa; los valores por defecto de DashboardData se muestran
                    MensajeCarga = "Sin sesión activa.";
                    return;
                }

                var datos = await _dashboardService.CargarAsync(usuarioId);
                Data = datos;
            }
            catch (Exception ex)
            {
                MensajeCarga = $"Error al cargar datos: {ex.Message}";
                Console.WriteLine($"[MainViewModel] {ex}");
            }
            finally
            {
                IsCargando = false;
            }
        }

        // ── Notifica todas las propiedades derivadas ──────────────────────────
        private void NotificarTodas()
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

