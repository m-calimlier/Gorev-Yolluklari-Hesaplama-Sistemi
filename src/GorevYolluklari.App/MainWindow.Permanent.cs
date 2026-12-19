using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GorevYolluklari.Core.Documents;
using GorevYolluklari.Core.Records;
using GorevYolluklari.Core.Rules;
using GorevYolluklari.Core.Tariffs;

namespace GorevYolluklari.App;

public partial class MainWindow
{
    private CalculationSnapshot? _permanentPreview;
    private bool _permanentExpensesOpen;
    private FrameworkElement? _permanentCalculatedArea;
    private TextBlock? _permanentResultHint;

    private void ResetPermanentStep()
    {
        _permanentPreview = null;
        _permanentExpensesOpen = false;
        _permanentCalculatedArea = null;
        _permanentResultHint = null;
    }

    private (StackPanel Person, StackPanel Task, StackPanel Result) BuildThreeCardWorkspace(
        string taskTitle, string personTitle = "1 · Kişi", string thirdTitle = "3 · Sonuç")
    {
        var cards = BuildInputCards(personTitle, taskTitle, thirdTitle);
        return (cards[0], cards[1], cards[2]);
    }

    private (StackPanel Left, StackPanel Right) BuildTwoCardInputWorkspace(string leftTitle, string rightTitle)
    {
        var cards = BuildInputCards(leftTitle, rightTitle);
        return (cards[0], cards[1]);
    }

    private StackPanel[] BuildInputCards(params string[] titles)
    {
        var layout = new System.Windows.Controls.Primitives.UniformGrid();
        var style = new Style(typeof(System.Windows.Controls.Primitives.UniformGrid));
        style.Setters.Add(new Setter(System.Windows.Controls.Primitives.UniformGrid.ColumnsProperty, titles.Length));
        var narrow = new DataTrigger
        {
            Binding = new System.Windows.Data.Binding(nameof(CompactInputLayout)) { Source = this },
            Value = true
        };
        narrow.Setters.Add(new Setter(System.Windows.Controls.Primitives.UniformGrid.ColumnsProperty, 1));
        style.Triggers.Add(narrow);
        layout.Style = style;
        Page.Children.Add(layout);
        return titles.Select(title =>
        {
            var holder = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
            layout.Children.Add(holder);
            return Card(title, holder);
        }).ToArray();
    }

    private static int IndicatorGroup(int value) =>
        value >= 8000 ? 8000 : value >= 6400 ? 6400 : value >= 3600 ? 3600 : 0;

    // Yalnız arayüz düzeni sade: hesap makinesi için kimlik/atama günü uydurulmaz.
    // 2026 H-Cetveli genel memur/hizmetli ile hesaplanır.
    private void SetPermanentCalculationDefaults(DutyRecord duty)
    {
        var person = _formPerson!;
        if (string.IsNullOrWhiteSpace(person.FullName))
            person.FullName = "AD SOYAD BELİRTİLMEDİ";
        if (person.Group == PersonnelTariffGroup.Unknown)
            person.Group = PersonnelTariffGroup.GeneralCivilServant;
        if (duty.Departure == default)
            duty.Departure = new DateTime(2026, 1, 1);
        ApplyPermanentStationFromRoute(duty);
    }

    // Seçilen il/ilçe kombinasyonu bir ÖN HESAP varsayımıdır. Aynı il/ilçe
    // dışındaki mahalliyet istisnalarını ve hak sahipliğini memur değerlendirir.
    private static void ApplyPermanentStationFromRoute(DutyRecord duty)
    {
        duty.Station = string.IsNullOrWhiteSpace(duty.Origin) ||
                       string.IsNullOrWhiteSpace(duty.Destination)
            ? DutyStationAssessment.Unknown
            : string.Equals(duty.Origin, duty.Destination, StringComparison.OrdinalIgnoreCase)
                ? DutyStationAssessment.Inside : DutyStationAssessment.Outside;
    }

    private void BuildPermanentBoard(DutyRecord duty)
    {
        SetPermanentCalculationDefaults(duty);
        var person = _formPerson!;
        var (tariff, route) = BuildTwoCardInputWorkspace(
            "1 · Tarife ve Aile", "2 · Eski ve Yeni Görev Yeri");

        LegalChoice(tariff, "Aylık Kadro Derecesi", Enumerable.Range(1, 15),
            person, nameof(person.Grade), "H2026");

        var indicatorOptions = new[]
        {
            new Option(8000, "8000 ve üzeri"),
            new Option(6400, "6400 – 7999"),
            new Option(3600, "3600 – 6399"),
            new Option(0, "3600 altı")
        };
        var indicator = new ComboBox
        {
            ItemsSource = indicatorOptions,
            DisplayMemberPath = nameof(Option.Label),
            SelectedValuePath = nameof(Option.Value),
            Style = (Style)FindResource("HakedisFieldCombo")
        };
        System.Windows.Automation.AutomationProperties.SetName(indicator, "Ek Gösterge Grubu");
        if (person.Indicator is int previousIndicator)
            indicator.SelectedValue = IndicatorGroup(previousIndicator);
        indicator.SelectionChanged += (_, _) =>
        {
            if (indicator.SelectedValue is not int group || person.Indicator == group) return;
            person.Indicator = group;
            Invalidate(person, nameof(person.Indicator));
        };
        tariff.Children.Add(new Label
        {
            Content = "Ek Gösterge Grubu",
            Target = indicator,
            Style = (Style)FindResource("HakedisFieldLabel")
        });
        CiteLastLabel(tariff, "Ek Gösterge Grubu", "H2026");
        tariff.Children.Add(indicator);
        RegisterIssue(nameof(person.Indicator), indicator, tariff);
        LegalChoice(tariff, "Y.D.M. Değişken Unsuru", new[]
        {
            new Option(false, "Normal tayin / eş durumu (tam)"),
            new Option(true, "Aynı güzergâhta atanan ikinci memur eş (%50)")
        }, duty, nameof(duty.SpouseTransfer), "M45");
        LegalField(tariff, "Aile Ferdi Sayısı (kendiniz hariç)", duty, nameof(duty.FamilyCount), "M45");

        route.Children.Add(Text("Eski ve yeni görev yerini seçin. Aynı yer seçilirse yer değiştirme gideri hesaplanmaz.", 12));
        var origin = new StackPanel();
        var destination = new StackPanel();
        route.Children.Add(origin);
        route.Children.Add(destination);
        AddRoute(origin, destination, duty);
        LegalField(route, "Mesafe (km)", duty, nameof(duty.Kilometers), "M45");
        Button(route, "K.G.M. mesafesini getir", () => _ = FillDistanceAsync(duty));
        LegalField(route, "Taşıt Ücreti (1 kişi için TL, varsa)", duty,
            nameof(duty.TravelFarePerPerson), "M27", "M44");

    }

    private void MoveToPermanentAssignment()
    {
        if (!PersonIsReady) throw new InvalidOperationException("Önce kişiyi kaydedin.");
        _permanentPreview = null;
        ShowPage();
        Status.Text = "Kişi kaydedildi. Ortadaki Atama ve Güzergâh kartından devam edin.";
        _taskStart?.Focus();
    }

    // Sonuç yeniden hesaplanmadan eski rakamların ekranda kalmasını engeller.
    private void InvalidatePermanentResult()
    {
        if (_form?.Kind != DraftKind.PermanentDuty || _permanentPreview is null) return;
        _permanentPreview = null;
        if (_permanentCalculatedArea is not null)
            _permanentCalculatedArea.Visibility = Visibility.Collapsed;
        if (_permanentResultHint is not null)
        {
            _permanentResultHint.Text = "Bilgiler değişti. Güncel tutarlar için yeniden Sonucu hesapla düğmesine basın.";
            _permanentResultHint.Visibility = Visibility.Visible;
        }
    }

    private void PreviewPermanent() => CalculateToResults();

    private void BuildPermanentResult(DutyRecord duty, StackPanel result)
    {
        if (_permanentPreview is not { Amount: decimal relocation, DailyRate: decimal rate } preview)
        {
            result.Visibility = Visibility.Collapsed;
            return;
        }
        _permanentResultHint!.Visibility = Visibility.Collapsed;
        var selfTravelDay = rate; // 2026 hesaplama önizlemesi: 1 seyahat günü
        var familyTravelDay = rate * duty.FamilyCount;
        var ticket = duty.TravelFarePerPerson ?? 0m;
        var personTicket = ticket;
        var familyTicket = ticket * duty.FamilyCount;
        // PDF satırları kuruşa ayrı ayrı yuvarlandığı için ekrandaki toplam da
        // satır bazında aynı şekilde hesaplanır.
        var total = TransferAmount(relocation) + TransferAmount(selfTravelDay) +
            TransferAmount(familyTravelDay) + TransferAmount(personTicket) +
            TransferAmount(familyTicket);
        result.Children.Add(Metric("Yolluk Hesap Toplamı", Money(total)));
        result.Children.Add(Text("Yer değiştirme gideri · " + Money(relocation), 12));
        foreach (var component in preview.Components ?? [])
            result.Children.Add(Text("   " + component.Label + " · " + Money(component.Amount), 12));
        result.Children.Add(Text("Personel seyahat gündeliği (1 gün) · " + Money(selfTravelDay), 12));
        if (duty.FamilyCount > 0)
            result.Children.Add(Text($"Aile seyahat gündeliği ({duty.FamilyCount} kişi / 1 gün) · " +
                Money(familyTravelDay), 12));
        if (ticket > 0m)
            result.Children.Add(Text($"Taşıt gideri ({1 + duty.FamilyCount} kişi, eşit bilet varsayımı) · " +
                Money(personTicket + familyTicket), 12));
        result.Children.Add(Text(
            "Ön hesap: Seyahat gündeliği 1 gün, varsa taşıt ücreti kişi başına eşit kabul edilmiştir. " +
            "Farklı seyahat süreleri, indirimli aile biletleri ve memuriyet mahalli istisnaları kurumca incelenir.", 12));
    }

    private static string RelocationLineId(DutyRecord duty) => "OTO-YD-" + duty.Id.ToString("N");

    private static decimal TransferAmount(decimal amount) => decimal.Round(amount, 2, MidpointRounding.AwayFromZero);

    private void TransferRelocation(DutyRecord duty, CalculationSnapshot preview)
    {
        var current = Service.Preview(_formPerson!, duty);
        if (current.Amount != preview.Amount || current.RuleVersion != preview.RuleVersion)
        {
            PreviewPermanent();
            _dialog("Ön hesap güncellendi. Aktarmadan önce yeni tutarı inceleyin.",
                "Yer değiştirme gideri", MessageBoxButton.OK);
            return;
        }
        if (preview.Amount is not decimal raw || raw <= 0m) return;
        if (preview.RuleVersion.StartsWith("SIM-", StringComparison.Ordinal))
            throw new InvalidOperationException("Simülasyon tutarı belge giderlerine aktarılmaz.");
        var id = RelocationLineId(duty);
        var transferred = duty.Expenses.FirstOrDefault(row => row.LineId == id);
        if (duty.Expenses.Any(row => row.Kind == DraftLineKind.Relocation && !ReferenceEquals(row, transferred)))
        {
            _dialog("Bu kayıtta yer değiştirme gideri zaten var. Çifte gider oluşmaması için mevcut satırı kullanın.",
                "Yer değiştirme gideri", MessageBoxButton.OK);
            _permanentExpensesOpen = true;
            ShowPage();
            return;
        }

        var amount = TransferAmount(raw);
        if (amount <= 0m) throw new InvalidOperationException("Kuruşa çevrilen gider sıfır. Gider satırı oluşturulamadı.");
        if (transferred is not null && transferred.Amount == amount &&
            transferred.Kind == DraftLineKind.Relocation && transferred.Evidence == duty.AssignmentEvidence)
        {
            _permanentExpensesOpen = true;
            ShowPage();
            Status.Text = "Yer değiştirme gideri zaten aktarıldı.";
            return;
        }

        if ((raw != amount || transferred is not null) && _dialog(
            $"Yer değiştirme satırına {Money(amount)} yazılacak. Tutarı ve dayanağı kontrol edin. Devam edilsin mi?",
            "Aktarımı doğrula", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

        if (transferred is null)
        {
            transferred = new ExpenseEntry { LineId = id };
            duty.Expenses.Add(transferred);
        }
        transferred.Kind = DraftLineKind.Relocation;
        transferred.Description = "Yer değiştirme gideri";
        transferred.Amount = amount;
        transferred.Evidence = duty.AssignmentEvidence;
        transferred.LegalBasis = "6245 m.45";
        Invalidate(duty);
        _permanentExpensesOpen = true;
        ShowPage();
        Status.Text = $"{Money(amount)} giderlere aktarıldı. Dayanağı inceleyip kaydedin.";
    }

    private static IEnumerable<(string, string)> RelocationTransferIssues(DutyRecord duty, CalculationSnapshot preview)
    {
        if (duty.Kind != DraftKind.PermanentDuty) yield break;
        var transferred = duty.Expenses.FirstOrDefault(row => row.LineId == RelocationLineId(duty));
        if (transferred is null) yield break;
        if (preview.Amount is not decimal raw || transferred.Amount != TransferAmount(raw) ||
            transferred.Kind != DraftLineKind.Relocation || preview.RuleVersion.StartsWith("SIM-", StringComparison.Ordinal))
            yield return (ExpenseKey(transferred, nameof(transferred.Amount)), "Aktarılan tutar güncel hesapla eşleşmiyor. Yer değiştirmeyi yeniden aktarın veya eski satırı kaldırın.");
        if (duty.Expenses.Count(row => row.Kind == DraftLineKind.Relocation) > 1)
            yield return (ExpenseKey(transferred, nameof(transferred.Kind)), "Yer değiştirme gideri iki kez girilmiş. Fazla satırı kaldırın.");
    }
}
