using System.Collections.ObjectModel;
using System.Linq;
using ModelContact = hicksmx_MauiContactList.Models.Contact;

namespace hicksmx_MauiContactList.ViewModels
{
    public class ContactGroup : ObservableCollection<ModelContact>
    {
        public string Key { get; private set; }
        public ContactGroup(string key)
        {
            Key = key;
        }
    }

    public class MainViewModel
    {
        public ObservableCollection<ContactGroup> Groups { get; } = new ObservableCollection<ContactGroup>();

        public MainViewModel()
        {
            var names = new[]
            {
                "Alice Anderson","Aaron Aalto","Amber Adams","Ava Archer","Alan Avery",
                "Evan Evans","Eleanor East","Ethan Edwards",
                "Bob Brown","Brenda Blake","Billy Bowers","Bella Brooks",
                "Charlie Clark","Cindy Carter","Chris Collins",
                "David Dawson","Diana Dorsey","Derek Daniels"
            };

            var images = new[] { "avatar1.png", "avatar2.png", "avatar3.png", "avatar4.png" };

            var random = new System.Random(42);

            var contacts = names.Select((n, i) => new ModelContact
            {
                Name = n,
                Email = n.Replace(" ", ".").ToLower() + "@example.com",
                Phone = $"555-01{(i+10):D2}",
                Description = "Some description about " + n + "",
                Image = images[random.Next(images.Length)]
            }).ToList();

            var grouped = contacts.GroupBy(c => c.Name[0].ToString()).OrderBy(g => g.Key);

            foreach (var g in grouped)
            {
                var group = new ContactGroup(g.Key);
                foreach (var c in g)
                    group.Add(c);
                Groups.Add(group);
            }
        }
    }
}