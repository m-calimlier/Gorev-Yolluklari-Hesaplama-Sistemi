using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using GorevYolluklari.Core.Documents;
using GorevYolluklari.Core.Records;
using GorevYolluklari.Core.Rules;
using GorevYolluklari.Documents;
using GorevYolluklari.Storage;

namespace GorevYolluklari.App;

public partial class MainWindow
{
    private DraftKind _outputKind = DraftKind.TemporaryDuty;

    private sealed record OutputRow(DutyRecord Duty, string Code, string Route, string Net, string SavedAt);

    private void ResultsPage()
    {
        Page.Children.Add(Text("Çıktı", 25));
        var card = Card("Kayıtlı Yolluklar");
        var toolbar = new WrapPanel();
        card.Children.Add(toolbar);
        Button(toolbar, "Listeyi yenile", ShowPage);
        Button(toolbar, "Çıktı klasörünü aç", () => _openFolder(PortablePaths.Outputs));
        var module = new ComboBox
        {
            Style = (Style)FindResource("HakedisFieldCombo"),
            ItemsSource = new[] { "Geçici Görev", "Sürekli Görev" },
            SelectedIndex = _outputKind == DraftKind.TemporaryDuty ? 0 : 1,
            MaxWidth = 340, HorizontalAlignment = HorizontalAlignment.Left, MinWidth = 200
        };
        AutomationProperties.SetName(module, "Çıktı görev türü");
        card.Children.Add(new Label { Content = "Görev Modülü", Target = module,
            Style = (Style)FindResource("HakedisFieldLabel") });
        card.Children.Add(module);

        var table = new DataGrid
        {
            Style = (Style)FindResource("OutputArchiveGrid"),
            AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false,
            CanUserResizeRows = false, CanUserReorderColumns = false, CanUserResizeColumns = false,
            SelectionMode = DataGridSelectionMode.Single, SelectionUnit = DataGridSelectionUnit.FullRow,
            RowHeight = 48, Height = 280, Margin = new Thickness(0, 12, 0, 0)
        };
        ScrollViewer.SetHorizontalScrollBarVisibility(table, ScrollBarVisibility.Disabled);
        AutomationProperties.SetName(table, "Kayıtlı yolluklar");
        void Column(string label, string property, double weight) => table.Columns.Add(new DataGridTextColumn
        {
            Header = label, Binding = new Binding(property),
            ElementStyle = (Style)FindResource("OutputHybridText"),
            Width = new DataGridLength(weight, DataGridLengthUnitType.Star)
        });
        Column("KAYIT NO", nameof(OutputRow.Code), 1);
        Column("GÜZERGÂH", nameof(OutputRow.Route), 1.5);
        Column("NET ÖDEME", nameof(OutputRow.Net), 1);
        Column("KAYIT TARİHİ", nameof(OutputRow.SavedAt), 1);
        table.Columns.Add(BuildOutputActions());
        card.Children.Add(table);
        var status = Text("", 12);
        card.Children.Add(status);

        void Filter()
        {
            var rows = _vm.Duties.Where(duty => duty.Kind == _outputKind)
                .OrderByDescending(duty => duty.Snapshot?.CreatedAt)
                .Select(duty => new OutputRow(duty, duty.DocumentNumber,
                    duty.Origin + " → " + duty.Destination, OutputNet(duty),
                    duty.Snapshot?.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm", Tr) ?? "—"))
                .ToArray();
            table.ItemsSource = rows;
            table.SelectedItem = rows.FirstOrDefault(row => row.Duty.Id == _vm.SelectedDuty?.Id);
            status.Text = rows.Length == 0 ? "Bu görev türünde kayıt yok." : $"{rows.Length} kayıt";
        }
        module.SelectionChanged += (_, _) =>
        {
            _outputKind = module.SelectedIndex == 0 ? DraftKind.TemporaryDuty : DraftKind.PermanentDuty;
            Filter();
        };
        Filter();
    }

    private DataGridTemplateColumn BuildOutputActions()
    {
        var buttons = new FrameworkElementFactory(typeof(WrapPanel));
        buttons.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        buttons.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        void Add(string name, Action<DutyRecord> action)
        {
            var button = new FrameworkElementFactory(typeof(Button));
            button.SetValue(ContentControl.ContentProperty, name);
            button.SetValue(FrameworkElement.StyleProperty,
                FindResource(name == "Sil" ? "OutputArchiveDeleteAction" : "OutputArchiveAction"));
            button.AddHandler(System.Windows.Controls.Button.ClickEvent, new RoutedEventHandler((sender, _) =>
            {
                if (sender is Button { DataContext: OutputRow row }) Safe(() => action(row.Duty));
            }));
            buttons.AppendChild(button);
        }
        Add("PDF", MakePdf);
        Add("Yazdır", PrintOutput);
        Add("Düzenle", OpenEntry);
        Add("Sil", DeleteDuty);
        Add("Detay", ShowOutputDetail);
        return new DataGridTemplateColumn
        {
            Header = "İŞLEMLER",
            Width = new DataGridLength(360),
            CellTemplate = new DataTemplate { VisualTree = buttons }
        };
    }

    private static string OutputNet(DutyRecord duty)
    {
        if (duty.Expenses.Count == 0) return "—";
        try { return Money(YollukOdemeOzeti2026.Hesapla(duty.Expenses, duty.Advance).Net); }
        catch (Exception ex) when (ex is ArgumentException or OverflowException) { return "—"; }
    }

    private void ShowOutputDetail(DutyRecord duty)
    {
        var content = new StackPanel { Margin = new Thickness(18) };
        content.Children.Add(Text(duty.Origin + " → " + duty.Destination));
        content.Children.Add(Text("Net ödeme · " + OutputNet(duty)));
        if (duty.Snapshot is { } snapshot)
            content.Children.Add(Text(snapshot.Explanation, 12));
        foreach (var expense in duty.Expenses)
            content.Children.Add(Text($"{expense.Description} · {Money(expense.Amount)}"));
        var detail = new Window
        {
            Owner = this, Title = "Yolluk Detayı · " + duty.DocumentNumber,
            Width = 650, Height = 490, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = (Brush)FindResource("Navy"), Foreground = Foreground,
            Content = new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        };
        detail.ShowDialog();
    }

    private void PrintOutput(DutyRecord duty)
    {
        var document = Prepare(duty);
        var path = OutputPath("YOLLUK_YAZDIR");
        TravelDraftPdfWriter.SaveDraft(document, path);
        try
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true, Verb = "print" });
            Status.Text = "PDF yazdırma isteği gönderildi.";
        }
        catch (System.ComponentModel.Win32Exception)
        {
            _openFolder(Path.GetDirectoryName(path)!);
            throw new InvalidOperationException("Windows PDF yazdırma işlemini başlatamadı. Oluşturulan PDF açılan klasörde.");
        }
    }
}
