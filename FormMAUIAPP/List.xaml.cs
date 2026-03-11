using FormMAUIAPP.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;
namespace FormMAUIAPP;

public partial class List : ContentPage
{
    public ObservableCollection<ListModel> ListModel { get; set; }
  
    public List()
	{
		InitializeComponent();
		LoadData();
        BindingContext = this;
    }
    void LoadData()
    {
        ListModel = new ObservableCollection<ListModel> 
    {
        new ListModel { Name = "Apple",
            Image="laptop.jpg",   
            Brand="Apple",
            Price="₹1,20,000",
            Description="High performance Apple laptop with M-series chip"},
        new ListModel { Name = "OnePlus", 
            Image="oneplus.jpg" , 
            Brand="OnePlus",
            Price="₹40,000",
            Description="Fast and smooth smartphone with OxygenOS"},
        new ListModel { Name = "HeadPhone", 
            Image="headphone.jpg",
            Brand="Sony",
            Price="₹5000",
            Description="Noise cancelling wireless headphones"},
        new ListModel { Name = "EarBuds", 
            Image="earbuds.jpg", 
            Brand = "Boat",
            Price = "₹2500",
            Description = "True wireless earbuds with Bluetooth connectivity, clear sound quality and up to 20 hours battery backup."},
        new ListModel{Name="Speaker", 
            Image="speaker.jpg",
            Brand = "JBL",
            Price = "₹3500",
            Description = "Portable Bluetooth speaker with powerful bass, waterproof design and long battery life."}
    };
        
    }
    private async void ViewDetails_Clicked(object sender, EventArgs e)
    {
        Button btn = sender as Button;

        ListModel product = btn.BindingContext as ListModel;

        await Navigation.PushAsync(new DetailPage(product));
    }
}