using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Termsy.Core;
using Termsy.Desktop;
using Termsy.Infrastructure;
using Xunit;
namespace Termsy.Tests;
public class HostFormTests
{
    class PreferencesMemory : IPreferencesStore {public Preferences Load()=>new();public void Save(Preferences value){}}
    [AvaloniaFact] public async Task EmptyFirstStartAndFormSavePersistWithoutDemoHosts()
    {
        var dir=Path.Combine(Path.GetTempPath(),"TermsyTests",Guid.NewGuid().ToString("N"));MainWindow? window=null;
        try {
            var vm=new Workspace(new JsonHostRepository(dir));await vm.LoadAsync();Assert.Empty(vm.Hosts);
            window=new MainWindow(vm,new PreferencesMemory());window.Show();
            Assert.Contains(window.GetVisualDescendants().OfType<TextBlock>(),t=>t.Text=="Dodaj swoje pierwsze połączenie");
            vm.Navigate("Form");Dispatcher.UIThread.RunJobs();
            var fields=window.GetVisualDescendants().OfType<TextBox>().ToArray();
            fields.Single(t=>t.Watermark=="Nazwa").Text="Saved from form";
            fields.Single(t=>t.Watermark=="Host / adres IP").Text="localhost";
            fields.Single(t=>t.Watermark=="Użytkownik").Text="tester";
            Assert.False(fields.Single(t=>t.PasswordChar=='●').IsEnabled);
            var save=window.GetVisualDescendants().OfType<Button>().Single(b=>Equals(b.Content,"Zapisz"));
            save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            for(var i=0;i<100 && vm.Active.View=="Form";i++){await Task.Delay(10);Dispatcher.UIThread.RunJobs();}
            Assert.Equal("Home",vm.Active.View);Assert.Single(vm.Hosts);
            var reopened=new Workspace(new JsonHostRepository(dir));await reopened.LoadAsync();Assert.Equal("Saved from form",reopened.Hosts[0].Name);Assert.Null(reopened.Hosts[0].SecretId);
        } finally {window?.Close();if(Directory.Exists(dir))Directory.Delete(dir,true);}
    }
}
