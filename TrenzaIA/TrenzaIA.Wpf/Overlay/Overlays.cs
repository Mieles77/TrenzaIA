using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using TrenzaIA.Wpf.Views;
using TrenzaIA.Wpf.Models.Entities;

namespace TrenzaIA.Wpf.Overlay
{
    /// <summary>
    /// Adorner que envuelve cualquier UserControl y lo dibuja
    /// encima de todo el contenido visual, incluyendo Frame.
    /// </summary>
    public class OverlayAdorner : Adorner
    {
        private readonly UIElement _overlay;

        public OverlayAdorner(UIElement adornedElement, UIElement overlay)
            : base(adornedElement)
        {
            _overlay = overlay;
            AddVisualChild(_overlay);
            AddLogicalChild(_overlay);
        }

        protected override int VisualChildrenCount => 1;

        protected override Visual GetVisualChild(int index) => _overlay;

        protected override Size MeasureOverride(Size constraint)
        {
            _overlay.Measure(constraint);
            return constraint;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            _overlay.Arrange(new Rect(finalSize));
            return finalSize;
        }
    }

    /// <summary>
    /// Servicio estático para abrir y cerrar overlays desde cualquier lugar
    /// (BarraLateral o cualquier Page) usando AdornerLayer.
    /// </summary>
    public static class OverlayService
    {
        
        private static OverlayAdorner _adornerActual;
        private static AdornerLayer _layer;

        // ── Abrir CrearCuestionario ────────────────────────────────────
        public static void AbrirCrearCuestionario(Window ventana)
        {
            _layer = ObtenerLayer(ventana);
            if (_layer == null) return;

            var dialog = new CrearCuestionario();

            // Al cancelar: cierra este overlay
            dialog.OnCerrar += () => Cerrar();

            // Al confirmar: cierra este y abre el siguiente
            dialog.OnCrearYRevisar += (conTemporizador, tipoSeleccionado) =>
            {
                Cerrar();
                AbrirIniciarCuestionario(ventana, conTemporizador: conTemporizador, tipoSeleccionado: tipoSeleccionado);
            };

            MostrarOverlay(ventana, dialog);
        }

        // ── Abrir IniciarCuestionario ──────────────────────────────────
        public static void AbrirIniciarCuestionario(Window ventana, bool conTemporizador, string tipoSeleccionado)
        {
            _layer = ObtenerLayer(ventana);
            if (_layer == null) return;

            var dialog = new IniciarCuestionario(conTemporizador);

            dialog.OnCerrar += () => Cerrar();

            dialog.OnComenzar += (conTimer) =>
            {
                Cerrar();
                // TODO: navegar a la pantalla del simulacro activo
                // var barraLateral = ventana as BarraLateral;
                // barraLateral?.MainFrame.Navigate(new SimulacroActivoPage(numero, conTimer));
                var simulacroWindow = new SimulacroWindow(TokenStorage.UsuarioId, tipoSeleccionado, conTemporizador);
                simulacroWindow.ShowDialog();
            };

            MostrarOverlay(ventana, dialog);
        }

        // ── Cerrar overlay actual ─────────────────────────────────────────
        public static void Cerrar()
        {
            if (_adornerActual == null || _layer == null) return;
            _layer.Remove(_adornerActual);
            _adornerActual = null;
        }

        // ── Helpers privados ──────────────────────────────────────────────
        private static void MostrarOverlay(Window ventana, UIElement contenido)
        {
            // Si ya hay un overlay abierto, lo reemplaza
            if (_adornerActual != null)
                _layer?.Remove(_adornerActual);

            var rootElement = ventana.Content as UIElement;
            if (rootElement == null) return;

            _adornerActual = new OverlayAdorner(rootElement, contenido);
            _layer.Add(_adornerActual);
        }

        private static AdornerLayer ObtenerLayer(Window ventana)
        {
            var rootElement = ventana.Content as UIElement;
            return rootElement != null ? AdornerLayer.GetAdornerLayer(rootElement) : null;
        }
    }
}
