using MauiAppEventos.Models;

namespace MauiAppEventos;

public partial class CadastroEvento : ContentPage
{
    private Evento evento;

    public CadastroEvento()
    {
        InitializeComponent();

        evento = new Evento()
        {
            DataInicio = DateTime.Today,
            DataFim = DateTime.Today
        };

        BindingContext = evento;

        data_inicio.MinimumDate = DateTime.Now;
        data_inicio.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);
        data_fim.MinimumDate = data_inicio.Date.AddDays(1);
        data_fim.MaximumDate = data_inicio.Date.AddMonths(6);
    }

    private async void Cadastrar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ResumoEvento(evento));
    }

    private void data_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionado_inicio = elemento.Date;

        data_fim.MinimumDate = data_selecionado_inicio.AddDays(0);
        data_fim.MaximumDate = data_selecionado_inicio.AddMonths(6);

   
    }
}