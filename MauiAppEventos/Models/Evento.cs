using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiAppEventos.Models
{
    public class Evento : INotifyPropertyChanged
    {

        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        
        public string Local { get; set; }
        public decimal CustoPorParticipante { get; set; }

        // faz com que o valor do stepper atualize o valor do entry
        private int _numeroParticipantes;

        public int NumeroParticipantes
        {
            get => _numeroParticipantes;
            set
            {
                if (_numeroParticipantes != value)
                {
                    _numeroParticipantes = value;
                    OnPropertyChanged(nameof(NumeroParticipantes));
                    OnPropertyChanged(nameof(CustoTotal));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string nome)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));
        }

        // Duração em dias
        public int DuracaoDias
        {
            get
            {
                TimeSpan diferenca = DataFim - DataInicio;
                return diferenca.Days;
            }
        }

        // Cálculo financeiro seguro
        public decimal CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoPorParticipante;
            }
        }
    }
}
