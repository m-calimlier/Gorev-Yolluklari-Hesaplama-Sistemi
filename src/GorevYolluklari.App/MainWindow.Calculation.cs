using System.IO;
using GorevYolluklari.Core.Documents;
using GorevYolluklari.Core.Records;

namespace GorevYolluklari.App;

public partial class MainWindow
{
    private System.Windows.Controls.StackPanel? _liveCards;
    private DutyRecord? _pendingDuty;
    private PersonnelRecord? _pendingPerson;

    private void CalculateToResults() => RefreshLiveCalculation(showErrors: true);

    private void RefreshLiveCalculation(bool showErrors = false)
    {
        if (_liveCards is null || _form is null || _formPerson is null) return;
        _pendingDuty = null;
        _pendingPerson = null;
        _liveCards.Children.Clear();
        if (!showErrors && _editors.OfType<System.Windows.Controls.TextBox>()
                .Any(System.Windows.Controls.Validation.GetHasError))
        {
            _liveCards.Children.Add(Text("Hatalı girişleri düzeltin."));
            return;
        }
        try
        {
            CalculatePreview(showErrors);
            RenderCalculationCards(_pendingDuty!, _pendingPerson!, _liveCards);
        }
        catch (Exception ex) when (!showErrors && ex is InvalidOperationException or ArgumentException or IOException or OverflowException)
        {
            _pendingDuty = null;
            _pendingPerson = null;
            _liveCards.Children.Add(Text(ex.Message, 12));
        }
    }

    private void CalculatePreview(bool showErrors)
    {
        var duty = Duty();
        if (_formPerson is null)
            throw new InvalidOperationException("Önce hesaplama tarifesini seçin.");

        if (duty.Kind == DraftKind.PermanentDuty)
            SetPermanentCalculationDefaults(duty);
        else if (duty.QuickTemporaryEnabled)
            SetQuickTemporaryDefaults(duty);

        var person = Copy(_formPerson);
        var candidate = Copy(duty);
        void Validate(IEnumerable<(string Key, string Message)> issues)
        {
            if (showErrors) CheckFormIssues(issues);
            else if (issues.FirstOrDefault() is { Message: { } message })
                throw new InvalidOperationException(message);
        }
        Validate(DutyIssues(candidate, person, includeExpenses: false));
        var service = Service;
        var preview = service.PreviewForCalculation(person, candidate);
        if (preview.Amount is null)
        {
            var field = candidate.Kind == DraftKind.PermanentDuty ? "Destination"
                : candidate.QuickTemporaryEnabled ? "QuickWorkDays" : "ReviewedDays";
            Validate([(field, preview.Explanation)]);
        }

        // Önizleme ile daha sonra kaydedilecek giderler birebir aynı olur.
        if (candidate.Kind == DraftKind.TemporaryDuty && candidate.QuickTemporaryEnabled)
            SyncQuickTemporaryExpenses(candidate, preview);
        else
            SyncCalculatedExpense(candidate, preview);
        if (candidate.Kind == DraftKind.PermanentDuty)
            SyncPermanentQuickExpenses(candidate, preview);

        candidate.Snapshot = service.PreviewForCalculation(person, candidate);
        if (!candidate.QuickTemporaryEnabled)
            Validate(CalculatedExpenseIssues(candidate, candidate.Snapshot));
        Validate(ExpenseIssues(candidate));
        if (candidate.Advance < 0 ||
            candidate.Advance > candidate.Expenses.Sum(x => x.Amount))
            Validate([("Advance", "Avans, hesaplanan gider toplamını aşamaz.")]);

        _pendingDuty = candidate;
        _pendingPerson = person;
    }

    private void DiscardPendingCalculation()
    {
        if (_dialog("Kaydedilmemiş hesaplama silinsin mi?", "Hesaplamayı temizle",
            System.Windows.MessageBoxButton.YesNo) != System.Windows.MessageBoxResult.Yes)
            return;
        _pendingDuty = null;
        _pendingPerson = null;
        ClearEntry();
        ShowPage();
        Status.Text = "Kaydedilmemiş hesap temizlendi.";
    }

    private void SavePendingAndMakePdf()
    {
        if (_pendingDuty is null || _pendingPerson is null || _form is null)
            throw new InvalidOperationException("Kaydedilecek güncel hesap yok.");
        SaveEntryCore(notify: false);
        var saved = _vm.SelectedDuty ??
            throw new InvalidOperationException("Kayıt tamamlandı fakat görev seçilemedi.");
        MakePdf(saved);
    }
}
