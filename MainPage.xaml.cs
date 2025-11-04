namespace Counter;

public partial class MainPage : ContentPage
{
    private string filePath = Path.Combine(FileSystem.AppDataDirectory, "counters.txt");
    private List<CounterData> counters = new();

    public MainPage()
    {
        InitializeComponent();
        LoadCounters();
    }

    private void OnAddCounterClicked(object sender, EventArgs e)
    {
        AddCounter("New Counter", 0);
        SaveCounters();
    }

    private void AddCounter(string name, int value)
    {
        var counter = new CounterData { Name = name, Value = value };
        counters.Add(counter);

        var nameEntry = new Entry
        {
            Text = counter.Name,
            Placeholder = "Counter name",
            HorizontalOptions = LayoutOptions.FillAndExpand
        };
        nameEntry.TextChanged += (s, e) =>
        {
            counter.Name = e.NewTextValue;
            SaveCounters();
        };

        var valueLabel = new Label
        {
            Text = counter.Value.ToString(),
            FontSize = 22,
            HorizontalOptions = LayoutOptions.Center
        };

        var plusButton = new Button { Text = "+", BackgroundColor = Colors.Green, TextColor = Colors.White };
        plusButton.Clicked += (s, e) =>
        {
            counter.Value++;
            valueLabel.Text = counter.Value.ToString();
            SaveCounters();
        };

        var minusButton = new Button { Text = "-", BackgroundColor = Colors.Red, TextColor = Colors.White };
        minusButton.Clicked += (s, e) =>
        {
            counter.Value--;
            valueLabel.Text = counter.Value.ToString();
            SaveCounters();
        };

        var horizontalLayout = new HorizontalStackLayout
        {
            Spacing = 10,
            Children = { minusButton, valueLabel, plusButton }
        };

        var mainLayout = new VerticalStackLayout
        {
            Padding = 10,
            BackgroundColor = Color.FromArgb("#EAEAEA"),
            Children = { nameEntry, horizontalLayout }
        };

        CountersContainer.Children.Add(mainLayout);
    }

    private void SaveCounters()
    {
        try
        {
            using (var writer = new StreamWriter(filePath))
            {
                foreach (var c in counters)
                {
                    writer.WriteLine($"{c.Name};{c.Value}");
                }
            }
        }
        catch
        {
        }
    }

    private void LoadCounters()
    {
        if (!File.Exists(filePath)) return;

        try
        {
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split(';');
                if (parts.Length == 2 && int.TryParse(parts[1], out int val))
                {
                    AddCounter(parts[0], val);
                }
            }
        }
        catch
        {
        }
    }

    private class CounterData
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }
}
