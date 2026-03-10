namespace FormMAUIAPP;

public partial class SignIn : ContentPage
{
	public SignIn()
	{
		InitializeComponent();
	}

	private void Login_Btn(object sender, EventArgs e)
	{
		Navigation.PushAsync(new CalculatorPage());
    }
}