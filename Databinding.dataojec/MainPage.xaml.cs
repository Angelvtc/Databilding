namespace Databinding.dataojec
{
    public partial class MainPage : ContentPage
    {

        // Conteo lleva el conteo a la aplicacion
        private Contador contador;

        public MainPage()
        {
            InitializeComponent();
            contador = new Contador();
            ConteoLabel.Text = contador.Conteo.ToString();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            contador.Reiniciar();
            ConteoLabel.Text = contador.Conteo.ToString();
        }

        private void Button_Cliked_1(object sender, EventArgs e)
        {
            contador.Contar();
            ConteoLabel.Text = contador.Conteo.ToString();
        }


    }

}
