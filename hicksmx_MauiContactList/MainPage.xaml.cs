using hicksmx_MauiContactList.ViewModels;
using ModelContact = hicksmx_MauiContactList.Models.Contact;

namespace hicksmx_MauiContactList
{
    public partial class MainPage : ContentPage
    {
        MainViewModel vm;

        public MainPage()
        {
            InitializeComponent();
            vm = new MainViewModel();
            BindingContext = vm;
        }

        private async void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection != null && e.CurrentSelection.Count > 0 && e.CurrentSelection[0] is ModelContact contact)
            {
                // navigate to details page
                await Navigation.PushAsync(new ContactDetailsPage(contact));

                // clear selection
                ((CollectionView)sender).SelectedItem = null;
            }
        }

        // keep existing counter just in case (guarded)
        int count = 0;

        private void OnCounterClicked(object? sender, System.EventArgs e)
        {
            count++;

            if (this.FindByName("CounterBtn") is Button btn)
            {
                if (count == 1)
                    btn.Text = $"Clicked {count} time";
                else
                    btn.Text = $"Clicked {count} times";

                SemanticScreenReader.Announce(btn.Text);
            }
        }
    }
}
