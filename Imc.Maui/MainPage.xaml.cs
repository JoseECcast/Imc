namespace Imc.Maui
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {
            decimal peso =  Convert.ToDecimal(PesoEntry.Text);
            decimal estatura = Convert.ToDecimal(EstaturaEntry.Text);
            decimal imc = peso / (estatura * estatura);
            ImcLabel.Text = imc.ToString("G6");

            string SituacionNutricional = string.Empty;
            if (imc < 18.5m)
            {
                SituacionNutricional = "Peso Bajo";
            }
            else if (imc < 25.0m)
            {
                SituacionNutricional = "Peso Normal";
            }
            else if (imc < 30.0m)
            {
                SituacionNutricional = "Sobreepeso";
            }
            else if (imc < 40.0m)
            {
                SituacionNutricional = "Obesidad";
            }
            else
            {
                SituacionNutricional = "Obesidad Extrema";
            }
            SituacionNutricionalLabel.Text = SituacionNutricional;
        }

        private void OnLimpiarButtonClicked(object sender, EventArgs e)
        {
            PesoEntry.Text = String.Empty;
            EstaturaEntry.Text = String.Empty;
            ImcLabel.Text = String.Empty;
            SituacionNutricionalLabel.Text = String.Empty; 
        }
    }
}
