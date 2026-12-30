using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using Termsy.Core;
using Termsy.Desktop;
using Termsy.Infrastructure;
using Xunit;
namespace Termsy.Tests;
public class AppearanceTests
{
    sealed class Prefs(string theme,string language="pl"):IPreferencesStore {public Preferences Load()=>new(Theme:theme,Language:language);public void Save(Preferences p){}}
    [AvaloniaTheory][InlineData("Light")][InlineData("Dark")][InlineData("Midnight")][InlineData("Forest")][InlineData("Rose")]
    public void ThemesMatchTerminalAndTabAndModernFieldsStayCentered(string theme)
    {
        var vm=TestWorkspace.Create();vm.Add();var w=new MainWindow(vm,new Prefs(theme));w.Show();var terminal=new SshTerminalView();
        try{
            var palette=ThemePalette.Resolve(theme);var surfaces=w.GetVisualDescendants().OfType<TabSurface>().ToArray();
            Assert.Equal(0,((ISolidColorBrush)surfaces.Single(t=>!t.IsActive).Background!).Color.A);
            terminal.Apply(new(Theme:theme));Assert.Equal(((ISolidColorBrush)surfaces.Single(t=>t.IsActive).Background!).Color,((ISolidColorBrush)terminal.TerminalBackground).Color);
            var color=((ISolidColorBrush)terminal.TerminalBackground).Color;Assert.Equal(palette.IsLight,color.R>200&&color.G>200&&color.B>200);
            terminal.Feed(Encoding.UTF8.GetBytes("keep this output"));terminal.Apply(new(Theme:theme=="Light"?"Forest":"Light"));Assert.Contains("keep this output",terminal.Emulator.GetLine(0));
            vm.Navigate("Form");Avalonia.Threading.Dispatcher.UIThread.RunJobs();var field=w.GetVisualDescendants().OfType<TextBox>().First();var combo=w.GetVisualDescendants().OfType<ComboBox>().First();
            Assert.Equal(UiTokens.ControlRadius,field.CornerRadius.TopLeft);Assert.Equal(UiTokens.ControlRadius,combo.CornerRadius.TopLeft);Assert.Equal(VerticalAlignment.Center,field.VerticalContentAlignment);Assert.Equal(VerticalAlignment.Center,combo.VerticalContentAlignment);
            Assert.DoesNotContain(w.GetVisualDescendants().OfType<TextBlock>(),t=>t.Text?.StartsWith("Agent SSH:")==true);
        }finally{terminal.Dispose();w.Close();}
    }
    [AvaloniaFact] public void SettingsExposeKeepTabsToggleAndSaveIt()
    {
        var vm=TestWorkspace.Create();var prefs=new CapturingPrefs();var w=new MainWindow(vm,prefs);w.Show();
        try{
            vm.Navigate("Settings");Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            var keep=w.GetVisualDescendants().OfType<CheckBox>().Single(c=>c.Name=="KeepTabsSetting");
            Assert.False(keep.IsChecked==true);Assert.Equal("Utrzymywanie kart",keep.Content?.ToString());
            keep.IsChecked=true;
            Assert.True(SpinWait.SpinUntil(()=>prefs.Saved?.KeepTabs==true,TimeSpan.FromSeconds(3)));
        }finally{w.Close();}
    }
    [Theory][InlineData("RC Build 261230007","RC","261230007")][InlineData("Beta Build 261229012","Beta","261229012")][InlineData("Version 1.0.0 Build 270101001","1.0.0","270101001")]
    public void BuildIdentitySplitsVersionAndBuild(string raw,string version,string build)
    {
        var parsed=BuildIdentity.Parse(raw);Assert.Equal(version,parsed.Version);Assert.Equal(build,parsed.Build);
    }
    [AvaloniaFact] public void AboutPanelShowsTwoPanesMetadataLinksAndInactiveSlots()
    {
        var vm=TestWorkspace.Create();var w=new MainWindow(vm,new Prefs("Dark"));w.Show();
        try {
            vm.Navigate("Settings");Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            var identity=BuildIdentity.FromAssembly(typeof(App).Assembly);
            var version=w.GetVisualDescendants().OfType<TextBlock>().Single(t=>t.Name=="AboutVersionValue");
            var build=w.GetVisualDescendants().OfType<TextBlock>().Single(t=>t.Name=="AboutBuildValue");
            Assert.Equal(identity.Version,version.Text);Assert.Equal(identity.Build,build.Text);
            Assert.NotEqual(version.Text,build.Text);
            var panel=w.GetVisualDescendants().OfType<AboutPanel>().Single();Assert.False(panel.IsStacked);
            var texts=w.GetVisualDescendants().OfType<TextBlock>().Select(t=>t.Text).ToArray();
            Assert.DoesNotContain("Developer: BARTKU.EU",texts);
            Assert.DoesNotContain(texts,t=>t?.Contains("BARTKU DEV STUDIO",StringComparison.OrdinalIgnoreCase)==true);
            Assert.DoesNotContain(texts,t=>t?.Contains("github.com/bartku-eu/Termsy")==true);
            Assert.Contains("BARTKU.EU",texts);
            Assert.Equal("TWÓRCA",w.GetVisualDescendants().OfType<TextBlock>().Single(t=>t.Name=="AboutCreatorLabel").Text);
            Assert.Contains($"© {DateTime.Now.Year} BARTKU.EU",texts);
            var web=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="AboutWebsiteLink");
            var github=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="AboutGithubLink");
            Assert.Equal("https://bartku.eu",web.Tag);Assert.Equal("https://github.bartku.eu",github.Tag);
            Assert.Equal("https://bartku.eu",ToolTip.GetTip(web));Assert.Equal("https://github.bartku.eu",ToolTip.GetTip(github));
            Assert.False(string.IsNullOrWhiteSpace(Avalonia.Automation.AutomationProperties.GetName(web)));
            Assert.False(string.IsNullOrWhiteSpace(Avalonia.Automation.AutomationProperties.GetName(github)));
            var facebook=w.GetVisualDescendants().OfType<Border>().Single(b=>b.Name=="AboutFacebookSlot");
            var x=w.GetVisualDescendants().OfType<Border>().Single(b=>b.Name=="AboutXSlot");
            Assert.Contains(facebook.GetVisualDescendants().OfType<TextBlock>(),t=>t.Text=="wkrótce");
            Assert.Contains(x.GetVisualDescendants().OfType<TextBlock>(),t=>t.Text=="wkrótce");
            Assert.DoesNotContain(w.GetVisualDescendants().OfType<Button>(),b=>b.Tag is string tag&&(tag.Contains("facebook",StringComparison.OrdinalIgnoreCase)||tag.Contains("x.com",StringComparison.OrdinalIgnoreCase)));
        } finally {w.Close();}
    }
    [AvaloniaFact] public void AboutPanelUsesEnglishLabelsAndStacksWhenNarrow()
    {
        var vm=TestWorkspace.Create();var w=new MainWindow(vm,new Prefs("Dark","en"));w.Show();
        try {
            vm.Navigate("Settings");Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            var texts=w.GetVisualDescendants().OfType<TextBlock>().ToList();
            Assert.Equal("CREATOR",texts.Single(t=>t.Name=="AboutCreatorLabel").Text);
            Assert.Contains(texts,t=>t.Text=="Coming soon");
            var slot=w.GetVisualDescendants().OfType<Border>().Single(b=>b.Name=="AboutFacebookSlot");
            Assert.Contains(slot.GetVisualDescendants().OfType<TextBlock>(),t=>t.Text=="Coming soon");
        } finally {w.Close();}
        var panel=new AboutPanel(BuildIdentity.Parse("RC Build 261230007"),ThemePalette.Resolve("Dark"),key=>key,_=>{ });
        panel.Measure(new Size(500,double.PositiveInfinity));panel.Arrange(new Rect(0,0,500,panel.DesiredSize.Height));
        Assert.True(panel.IsStacked);
        panel.Measure(new Size(720,double.PositiveInfinity));panel.Arrange(new Rect(0,0,720,panel.DesiredSize.Height));
        Assert.False(panel.IsStacked);
    }
    [Fact] public void TitlebarAndTabColorsFollowCourierPalette()
    {
        var dark=ThemePalette.Resolve("Dark");var light=ThemePalette.Resolve("Light");
        Assert.Equal("#162131",dark.TitleSurface);Assert.Equal("#101824",dark.Surface);
        Assert.Equal("#EEF4FC",light.TitleSurface);Assert.Equal("#F5F9FF",light.Surface);
    }
    [AvaloniaFact] public void CursorColorsShowLargeTerminalSamplesAndSaveSelection()
    {
        var vm=TestWorkspace.Create();var prefs=new CapturingPrefs();var w=new MainWindow(vm,prefs);w.Show();
        try{
            vm.Navigate("Settings");Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            var choices=w.GetVisualDescendants().OfType<Button>().Where(b=>b.Name=="CursorColorChoice").ToArray();Assert.Equal(5,choices.Length);
            foreach(var choice in choices){
                Assert.True(choice.Bounds.Width>=170&&choice.Bounds.Height>=75);
                var cursor=choice.GetVisualDescendants().OfType<TextBlock>().Single(t=>t.Name=="CursorColorPreview");
                Assert.Equal(Color.Parse((string)choice.Tag!),((ISolidColorBrush)cursor.Foreground!).Color);
            }
            choices[1].RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            Assert.True(SpinWait.SpinUntil(()=>prefs.Saved is not null,TimeSpan.FromSeconds(3)));
            Assert.Equal("#159AFF",prefs.Saved!.Color);
        }finally{w.Close();}
    }
    sealed class CapturingPrefs:IPreferencesStore{public Preferences? Saved;public Preferences Load()=>new();public void Save(Preferences p)=>Saved=p;}
    [Theory][InlineData("Midnight")][InlineData("Forest")][InlineData("Rose")]
    public void AlternativeThemesSurviveRestart(string theme)
    {
        var root=Path.Combine(Path.GetTempPath(),"TermsyThemeTests",Guid.NewGuid().ToString("N"));
        try{var store=new PreferencesStore(root);store.Load();store.Save(new(Theme:theme));Assert.Equal(theme,new PreferencesStore(root).Load().Theme);}
        finally{if(Directory.Exists(root))Directory.Delete(root,true);}
    }
}
