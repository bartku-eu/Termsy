namespace Termsy.Core;

/// <summary>Shared colors for chrome, forms and terminal defaults.</summary>
public sealed record ThemePalette(bool IsLight,string Surface,string Panel,string Chrome,string Text,string Muted,string Border,string Accent,string Field)
{
    public static readonly string[] Choices=["System","Light","Dark","Midnight","Forest","Rose"];
    public static bool Supports(string name)=>Choices.Contains(name,StringComparer.Ordinal);
    public static ThemePalette Resolve(string name,bool systemLight=false) => name switch
    {
        "Light"=>new(true,"#F5F6FC","#FFFFFF","#E4E1F0","#222238","#63647C","#D5D4E5","#7040C6","#FCFCFF"),
        "Rose"=>new(true,"#FCF5F5","#FFFBFB","#F0DEE7","#382634","#7C6274","#E2C9D8","#8A3EB0","#FFFBFD"),
        "Midnight"=>new(false,"#0D1829","#15243B","#0A1220","#DCE8FA","#A4B8D4","#2A3D58","#B294FF","#122036"),
        "Forest"=>new(false,"#13221F","#1A3029","#0F1B19","#E0EDE7","#A0BCAF","#304C40","#B99AEC","#172A24"),
        "System"=>Resolve(systemLight?"Light":"Dark"),
        _=>new(false,"#101220","#181B2D","#211A30","#ECECF7","#A7ABC5","#30334B","#AB8AFF","#16192A")
    };
}
