namespace _03_Login;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
		try
		{
			List<DadosUsuario> listaUsuarios = new List<DadosUsuario>
			{
				new DadosUsuario { Usuario = "jose", Senha = "123" },
				new DadosUsuario { Usuario = "maria", Senha = "321" }
			};

			DadosUsuario dadoDigitado = new DadosUsuario()
			{
				Usuario = txtUsuario.Text,
				Senha = txtSenha.Text
			};

            //Varredura na lista de usuários
			if(listaUsuarios.Any(u => u.Usuario == dadoDigitado.Usuario && 
									  u.Senha == dadoDigitado.Senha))
			{
				await SecureStorage.Default.SetAsync("usuario_logado", dadoDigitado.Usuario);
				App.Current.MainPage = new NavigationPage(new Protegida());
				
            }
			else
			{
				throw new Exception("Usuário ou senha inválidos.");
            }           
        }
        catch (Exception ex)
		{
			await DisplayAlert("Ops", ex.Message, "Fechar");
        }
    }
}