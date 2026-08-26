namespace CalcularDistancia
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            float fX1 = Convert.ToSingle(txX1.Text);
            float fX2 = Convert.ToSingle(txX2.Text);
            float fY1 = Convert.ToSingle(txY1.Text);
            float fY2 = Convert.ToSingle(txY2.Text);

            float fDistancia = (float)Math.Sqrt(Math.Pow(fX2 - fX1, 2) + Math.Pow(fY2 - fY1, 2));

            txDistancia.Text = String.Format("{0:f2}", fDistancia);

        }
    }
}
