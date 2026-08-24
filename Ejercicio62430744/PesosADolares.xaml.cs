namespace Ejercicio62430744;

public partial class PesosADolares : ContentPage
{
	public PesosADolares()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtPesos.Text))
        {
            await DisplayAlert("Error",
                "Ingrese una cantidad de dinero",
                "OK");

            return;
        }

        
        if (double.TryParse(txtPesos.Text, out double pesos))
        {
            
            double tipoCambio = 18.00;

            double dolares = pesos / tipoCambio;

            
            lblResultado.Text =
                $"${pesos:F2} MXN equivalen a ${dolares:F2} USD";
        }
        else
        {
            await DisplayAlert("Error",
                "Ingrese una cantidad válida",
                "OK");
        }
    }
}