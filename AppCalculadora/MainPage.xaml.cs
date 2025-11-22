namespace AppCalculadora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalcularSumaClicked(object? sender, EventArgs e)
        {
            //Obtener los números ingresados por el usuario
            if (int.TryParse(Numero1Entry.Text, out int numero1) && int.TryParse(Numero2Entry.Text, out int numero2))
            {
                //Calcular la suma
                int resultado = numero1 + numero2;
                //Mostrar el resultado
                ResultadoLabel.Text = $"La suma es: {resultado}";
            }
            else
            {
                //Mostrar mensaje de error si la entrada no es válida
                ResultadoLabel.Text = "Por favor, ingrese números válidos.";
            }
        }

        private void OnCalcularRestaClicked(object? sender, EventArgs e)
        {
            //Obtener los números ingresados por el usuario
            if (int.TryParse(Numero1Entry.Text, out int numero1) && int.TryParse(Numero2Entry.Text, out int numero2))
            {
                //Calcular la Resta
                int resultado = numero1 - numero2;
                //Mostrar el resultado
                ResultadoLabel.Text = $"La resta es: {resultado}";
            }
            else
            {
                //Mostrar mensaje de error si la entrada no es válida
                ResultadoLabel.Text = "Por favor, ingrese números válidos.";
            }
        }

        private void OnCalcularMulplicacionClicked(object? sender, EventArgs e)
        {
            //Obtener los números ingresados por el usuario
            if (int.TryParse(Numero1Entry.Text, out int numero1) && int.TryParse(Numero2Entry.Text, out int numero2))
            {
                //Calcular la Multiplicacion
                int resultado = numero1 * numero2;
                //Mostrar el resultado
                ResultadoLabel.Text = $"La multiplicación es: {resultado}";
            }
            else
            {
                //Mostrar mensaje de error si la entrada no es válida
                ResultadoLabel.Text = "Por favor, ingrese números válidos.";
            }
        }

        private void OnCalcularDivisionClicked(object? sender, EventArgs e)
        {
            //Obtener los números ingresados por el usuario
            if (int.TryParse(Numero1Entry.Text, out int numero1) && int.TryParse(Numero2Entry.Text, out int numero2))
            {
                //Calcular la División
                int resultado = numero1 / numero2;
                //Mostrar el resultado
                ResultadoLabel.Text = $"La división es: {resultado}";
            }
            else
            {
                //Mostrar mensaje de error si la entrada no es válida
                ResultadoLabel.Text = "Por favor, ingrese números válidos.";
            }
        }
    }
}
