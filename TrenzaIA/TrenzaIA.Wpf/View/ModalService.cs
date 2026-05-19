using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace TrenzaIA.Wpf
{
    public static class ModalService
    {
        public static void AbrirCrearSimulacro(Window owner)
        {
            var dialog = new CrearSimulacroDialog { Owner = owner };
            dialog.ShowDialog();
        }

        public static void AbrirIniciarSimulacro(Window owner, int numeroSiguiente,
                                                  bool conTemporizador = true)
        {
            var dialog = new IniciarSimulacroDialog(numeroSiguiente, conTemporizador)
            { Owner = owner };
            dialog.ShowDialog();
        }
    }
}
