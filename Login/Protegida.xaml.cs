namespace _03_Login;

public partial class Protegida : ContentPage
{
	public Protegida()
	{
		InitializeComponent();

		string? usuarioLogado = null;

		Task.Run(async () =>
		{
            usuarioLogado = await SecureStorage.Default.GetAsync("usuario_logado");
			lblMensagem.Text = $"Bem-vindo(a), {usuarioLogado}!";
        });
    }

	private async void Button_Clicked(object sender, EventArgs e)
	{
		bool confirmacao = await DisplayAlert("Sair", "Deseja realmente sair?", "Sim", "Não");

		if (confirmacao)
		{
			SecureStorage.Default.Remove("usuario_logado");
			App.Current.MainPage = new NavigationPage(new Login());
		}
	}
}