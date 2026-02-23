namespace hicksmx_MauiContactList
{
    public partial class ContactDetailsPage : ContentPage
    {
        public ContactDetailsPage(Models.Contact contact)
        {
            InitializeComponent();

            NameLabel.Text = contact.Name;
            EmailLabel.Text = $"Email: {contact.Email}";
            PhoneLabel.Text = $"Phone: {contact.Phone}";
            DescLabel.Text = contact.Description;
            ContactImage.Source = contact.Image;
        }

        private async void OnBackClicked(object sender, System.EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}