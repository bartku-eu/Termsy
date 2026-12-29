namespace Termsy.Core;

/// <summary>Cohesive, low-contrast surfaces for the squared flat interface.</summary>
public sealed record ThemePalette(
    bool IsLight,
    string Surface,
    string Panel,
    string Chrome,
    string Text,
    string Muted,
    string Border,
    string Accent,
    string Field,
    string TitleSurface,
    string TabStrip,
    string Hairline,
    string SoftHover,
    string IconInk)
{
    public static readonly string[] Choices=["System","Light","Dark","Midnight","Forest","Rose"];
    public static bool Supports(string name)=>Choices.Contains(name,StringComparer.Ordinal);
    public static ThemePalette Resolve(string name,bool systemLight=false) => name switch
    {
        "Light"=>new(true,"#F4F5F9","#FAFBFD","#EEF0F6","#202434","#646C7E","#D4D9E4","#6C4ED6","#FAFBFD","#EEF0F6","#E9ECF4","#DCE0EA","#E7EAF3","#5F6B80"),
        "Rose"=>new(true,"#FBF4F5","#FFF9FA","#F6E9ED","#34232E","#7A6270","#E2CBD5","#8A4AAE","#FFF9FA","#F6E9ED","#F1E3E9","#E6CFD8","#F2E0E7","#8A6A80"),
        "Midnight"=>new(false,"#0E1A2A","#132238","#101E30","#D9E4F4","#95A9C3","#263D58","#9DB4FF","#132238","#101E30","#0B1625","#22354D","#1A2D46","#92A8C5"),
        "Forest"=>new(false,"#13221F","#182D28","#152823","#DCEAE4","#9BB5A9","#2A493E","#B09ADF","#182D28","#152823","#0F1D1A","#274239","#1F3832","#9AB3A7"),
        "System"=>Resolve(systemLight?"Light":"Dark"),
        _=>new(false,"#121421","#181B2A","#151927","#E8EAF4","#9FA6BC","#2A2E42","#9A7BFF","#181B2A","#151927","#0F121D","#282C3E","#22263A","#9EA8C0")
    };
}
