namespace _02_JogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        public MainPage()
        {
            InitializeComponent();
        }

        #region Button_Clicked
        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.IsEnabled = false;

            if (vez == "X")
            {
                btn.Text = "X";
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                vez = "X";
            }


            //Verificar vencedor
            if(btn10.Text =="X" && btn11.Text == "X" && btn12.Text == "X")
            {
                DisplayAlert("Vencedor", "Jogador X venceu!", "OK");
                Zerar();
            }

            //resetar o jogo
        }
        #endregion

        #region Zerar
        void Zerar()
        {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";

            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;

            vez = "X";
        }
        #endregion
    }
}
