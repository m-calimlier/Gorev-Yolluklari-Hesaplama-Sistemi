using System.IO;
using GorevYolluklari.Core.Documents;
using GorevYolluklari.Core.Records;
using GorevYolluklari.Core.Rules;
using GorevYolluklari.Core.Tariffs;
using GorevYolluklari.Storage;
using GorevYolluklari.Storage.Records;

namespace GorevYolluklari.App;

public partial class MainWindow
{
    private void SaveDemoRecords()
    {
        var person = new PersonnelRecord { FullName = "ÖRNEK PERSONEL", Grade = 1, Indicator = 0,
            Group = PersonnelTariffGroup.GeneralCivilServant };
        var temporary = new DutyRecord
        {
            Kind = DraftKind.TemporaryDuty, PersonnelId = person.Id, DocumentNumber = "GEC-ORNEK01",
            QuickTemporaryEnabled = true, QuickOutboundFare = 250m, QuickReturnFare = 250m,
            QuickWorkDays = 3, QuickLodgingNights = 1, QuickLodgingDailyFare = 1500m,
            Origin = "GÜZERGÂH BELİRTİLMEDİ", Destination = "GÜZERGÂH BELİRTİLMEDİ",
            Departure = new DateTime(2026, 1, 1), Return = new DateTime(2026, 1, 1)
        };
        var permanent = new DutyRecord
        {
            Kind = DraftKind.PermanentDuty, PersonnelId = person.Id, DocumentNumber = "SUR-ORNEK01",
            Origin = "ALADAĞ / ADANA", Destination = "CEYHAN / ADANA",
            Departure = new DateTime(2026, 1, 1), Station = DutyStationAssessment.Outside,
            FamilyCount = 1, Kilometers = 84m, TravelFarePerPerson = 250m
        };
        var service = Service;
        var temporaryPreview = service.PreviewForCalculation(person, temporary);
        SyncQuickTemporaryExpenses(temporary, temporaryPreview);
        temporary.Snapshot = service.PreviewForCalculation(person, temporary);
        var permanentPreview = service.PreviewForCalculation(person, permanent);
        SyncCalculatedExpense(permanent, permanentPreview);
        SyncPermanentQuickExpenses(permanent, permanentPreview);
        permanent.Snapshot = service.PreviewForCalculation(person, permanent);
        _repository.Save(new WorkspaceRecords { Personnel = [person], Duties = [temporary, permanent] }, 0);
    }
}

internal static class DemoWorkspace
{
    public static string Create() => Path.Combine(Path.GetTempPath(), "GYH_Ornek_" + Guid.NewGuid().ToString("N"));
}
