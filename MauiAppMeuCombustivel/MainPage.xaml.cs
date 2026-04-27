namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double etanol = Convert.ToDouble(txt_etanl.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);

                string marca = txt_marca.Text;
                string modelo = txt_modelo.Text;

                string msg= "";

                if (etanol <= (gasolina * 0.7) )
                {
                    msg = $"O etanol está compensando para o seu {marca} {modelo}.";
                }
                else
                {
                    msg = $"A gasolina está compensando para o seu {marca} {modelo}.";
                }

                DisplayAlert("Resultado", msg, "Ok");

            } catch (Exception ex)
            {
                DisplayAlert("Ops", "Preencha todos os campos corretamente!", "Fechar");
            }

        }// Fecha método
    }// Fecha Class
}// fecha namespace
