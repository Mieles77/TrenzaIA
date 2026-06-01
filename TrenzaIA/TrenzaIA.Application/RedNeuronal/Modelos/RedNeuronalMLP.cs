namespace TrenzaIA.Application.RedNeuronal.Modelos;

public class Neurona
{
    public double[] Pesos { get; set; }
    public double Sesgo { get; set; }
    public double Salida { get; set; }
    public double Delta { get; set; }

    public Neurona(int cantidadEntradas, Random rng)
    {
        Pesos = new double[cantidadEntradas];
        for (int i = 0; i < cantidadEntradas; i++)
            Pesos[i] = (rng.NextDouble() * 2 - 1) * 0.5;
        Sesgo = (rng.NextDouble() * 2 - 1) * 0.5;
    }
}

public class CapaRed
{
    public Neurona[] Neuronas { get; set; }

    public CapaRed(int cantidadNeuronas, int cantidadEntradas, Random rng)
    {
        Neuronas = new Neurona[cantidadNeuronas];
        for (int i = 0; i < cantidadNeuronas; i++)
            Neuronas[i] = new Neurona(cantidadEntradas, rng);
    }
}

public class RedNeuronalMLP
{
    private readonly CapaRed[] _capas;
    private readonly double _tasaAprendizaje;

    public RedNeuronalMLP(int[] arquitectura, double tasaAprendizaje = 0.1, int? semilla = null)
    {
        _tasaAprendizaje = tasaAprendizaje;
        var rng = semilla.HasValue ? new Random(semilla.Value) : new Random();

        // Crear capas (la primera "capa" de la arquitectura es la cantidad de entradas, no una capa real)
        _capas = new CapaRed[arquitectura.Length - 1];
        for (int i = 0; i < _capas.Length; i++)
        {
            int entradasCapa = arquitectura[i];
            int neuronasCapa = arquitectura[i + 1];
            _capas[i] = new CapaRed(neuronasCapa, entradasCapa, rng);
        }
    }

    private static double Sigmoide(double x) => 1.0 / (1.0 + Math.Exp(-Math.Clamp(x, -500, 500)));

    /// Derivada de la función Sigmoide.
    private static double DerivadaSigmoide(double salida) => salida * (1.0 - salida);

    /// Propagación hacia adelante: calcula la salida de la red para las entradas dadas.
    public double[] PropagacionAdelante(double[] entradas)
    {
        var entradasActuales = entradas;

        foreach (var capa in _capas)
        {
            var salidas = new double[capa.Neuronas.Length];
            for (int j = 0; j < capa.Neuronas.Length; j++)
            {
                var neurona = capa.Neuronas[j];
                double suma = neurona.Sesgo;
                for (int k = 0; k < entradasActuales.Length; k++)
                    suma += entradasActuales[k] * neurona.Pesos[k];

                neurona.Salida = Sigmoide(suma);
                salidas[j] = neurona.Salida;
            }
            entradasActuales = salidas;
        }

        return entradasActuales;
    }

    /// Retropropagación: ajusta los pesos usando el error entre la salida esperada y la obtenida.
    public void Retropropagacion(double[] entradas, double[] salidaEsperada)
    {
        // 1. Propagación adelante
        PropagacionAdelante(entradas);

        // 2. Calcular delta de la capa de salida
        var capaFinal = _capas[^1];
        for (int j = 0; j < capaFinal.Neuronas.Length; j++)
        {
            var neurona = capaFinal.Neuronas[j];
            double error = salidaEsperada[j] - neurona.Salida;
            neurona.Delta = error * DerivadaSigmoide(neurona.Salida);
        }

        // 3. Calcular deltas de capas ocultas (de atrás hacia adelante)
        for (int i = _capas.Length - 2; i >= 0; i--)
        {
            var capa = _capas[i];
            var capaSiguiente = _capas[i + 1];

            for (int j = 0; j < capa.Neuronas.Length; j++)
            {
                double error = 0;
                foreach (var neuronaSig in capaSiguiente.Neuronas)
                    error += neuronaSig.Pesos[j] * neuronaSig.Delta;

                capa.Neuronas[j].Delta = error * DerivadaSigmoide(capa.Neuronas[j].Salida);
            }
        }

        // 4. Actualizar pesos y sesgos
        for (int i = 0; i < _capas.Length; i++)
        {
            var entradasCapa = i == 0 ? entradas : _capas[i - 1].Neuronas.Select(n => n.Salida).ToArray();

            foreach (var neurona in _capas[i].Neuronas)
            {
                for (int k = 0; k < neurona.Pesos.Length; k++)
                    neurona.Pesos[k] += _tasaAprendizaje * neurona.Delta * entradasCapa[k];

                neurona.Sesgo += _tasaAprendizaje * neurona.Delta;
            }
        }
    }
    
    public double Entrenar(List<(double[] Entradas, double[] SalidaEsperada)> datosEntrenamiento, int epocas = 1000)
    {
        double errorFinal = 0;

        for (int epoca = 0; epoca < epocas; epoca++)
        {
            double errorTotal = 0;

            foreach (var (entradas, salidaEsperada) in datosEntrenamiento)
            {
                Retropropagacion(entradas, salidaEsperada);

                // Calcular MSE
                var salida = PropagacionAdelante(entradas);
                for (int j = 0; j < salidaEsperada.Length; j++)
                    errorTotal += Math.Pow(salidaEsperada[j] - salida[j], 2);
            }

            errorFinal = errorTotal / datosEntrenamiento.Count;
        }

        return errorFinal;
    }

    /// Predice la salida para entradas dadas (wrapper de PropagacionAdelante).    
    public double[] Predecir(double[] entradas) => PropagacionAdelante(entradas);
}
