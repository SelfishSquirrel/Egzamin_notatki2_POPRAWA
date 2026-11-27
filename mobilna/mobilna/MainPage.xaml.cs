using System.Collections.ObjectModel;

namespace mobilna
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Note> Collection { get; set; }
        public MainPage()
        {
            InitializeComponent();

            Collection = new ObservableCollection<Note>()
            {
                new Note("Spacer z psem", "Jutro na spacerek")
            };

            BindingContext = this;
        }

        private void Dodaj_Clicked(object sender, EventArgs e)
        {
            Note not = new Note(TitleEntry.Text, DescEntry.Text);
            Collection.Add(not);
            TitleEntry.Text = "";
            DescEntry.Text = "";
        }
    }

    public class Note
    {
        public string Title { get; set; }
        public string Desc { get; set; }

        public Note(string NewTitle, string NewDesc)
        {
            Title = NewTitle;
            Desc = NewDesc;
        }
    }
}
