using System.Globalization;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Termsy.Core;
using XT=XTerm;
namespace Termsy.Desktop;
public sealed record TerminalMatch(int Line,int Column,int Length);

/// <summary>Avalonia renderer/input adapter for the XTerm.NET VT engine. No local process.</summary>
public sealed class SshTerminalView : Control, IDisposable
{
    public XT.Terminal Emulator { get; } = new(new XT.Options.TerminalOptions {Cols=80,Rows=24,Scrollback=2000,ConvertEol=false});
    readonly Decoder decoder=Encoding.UTF8.GetDecoder();
    public event Action<string>? Input;
    public event Action<TerminalSize>? GridChanged;
    public event Action? ViewportChanged;
    public event Action<string>? UiWarning;
    public event Action? SearchRequested;
    bool touchPanning,touchSelecting; double touchStartY; int panStartViewport; Point touchStart; DispatcherTimer? longPress;
    Typeface typeface=new("Cascadia Code, Consolas, DejaVu Sans Mono");
    double fontSize=14,cellWidth=9,cellHeight=18;bool selecting,disposed;
    IBrush foreground=Brushes.White;IBrush background=Brush.Parse("#101220"),cursor=Brushes.White,selection=Brush.Parse("#605B42A8");bool light;
    public IBrush TerminalBackground=>background;
    public IBrush TerminalForeground=>foreground;
    public SshTerminalView()
    {
        Focusable=true;ClipToBounds=true;Cursor=new Cursor(StandardCursorType.Ibeam);
        Emulator.DataReceived+=(_,e)=>Input?.Invoke(e.Data);
        Emulator.Selection.SelectionChanged+=()=>InvalidateVisual();
        GotFocus+=(_,_)=>InvalidateVisual();LostFocus+=(_,_)=>InvalidateVisual();
    }
    public void Apply(Preferences p,bool? systemLight=null)
    {
        var palette=ThemePalette.Resolve(p.Theme,systemLight??ActualThemeVariant==ThemeVariant.Light);light=palette.IsLight;
        typeface=new Typeface(p.Font+", Consolas, DejaVu Sans Mono");fontSize=p.FontSize;foreground=Brush.Parse(palette.Text);background=Brush.Parse(palette.Surface);cursor=Brush.Parse(p.Color);selection=new SolidColorBrush(Color.Parse(palette.Accent),palette.IsLight ? .22 : .32);
        var measure=Format("M",foreground);cellWidth=Math.Max(1,measure.Width);cellHeight=Math.Max(1,Math.Ceiling(measure.Height));
        InvalidateMeasure();InvalidateArrange();InvalidateVisual();
    }
    public void Feed(ReadOnlyMemory<byte> bytes)
    {
        if(disposed)return;
        var chars=new char[Encoding.UTF8.GetMaxCharCount(bytes.Length)];var count=decoder.GetChars(bytes.Span,chars,false);
        var atBottom=Emulator.Buffer.IsAtBottom;Emulator.Write(new string(chars,0,count));if(atBottom)Emulator.ScrollToBottom();
        ViewportChanged?.Invoke();InvalidateVisual();
    }
    protected override Size ArrangeOverride(Size size)
    {
        if(!disposed&&size.Width>=cellWidth*2&&size.Height>=cellHeight*2){var cols=Math.Clamp((int)(size.Width/cellWidth),2,300);var rows=Math.Clamp((int)(size.Height/cellHeight),2,150);
            if(cols!=Emulator.Cols||rows!=Emulator.Rows){Emulator.Resize(cols,rows);GridChanged?.Invoke(new(cols,rows));ViewportChanged?.Invoke();}}
        return size;
    }
    FormattedText Format(string text,IBrush ink,bool bold=false,bool italic=false) => new(text,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface(typeface.FontFamily,italic?FontStyle.Italic:FontStyle.Normal,bold?FontWeight.Bold:FontWeight.Normal),fontSize,ink);
    public override void Render(DrawingContext context)
    {
        context.FillRectangle(background,new Rect(Bounds.Size));if(disposed)return;
        var buffer=Emulator.Buffer;
        for(var row=0;row<Emulator.Rows;row++){
            var line=buffer.GetLine(buffer.ViewportY+row);if(line is null)continue;
            for(var col=0;col<Math.Min(line.Length,Emulator.Cols);){
                var cell=line[col];if(cell.Width==0){col++;continue;}
                var attrs=cell.Attributes;var selected=Emulator.Selection.IsCellSelected(col,row);var start=col;var text=new StringBuilder();
                do{var current=line[col];if(current.Width==0){col++;continue;}text.Append(string.IsNullOrEmpty(current.Content)?" ":current.Content);col+=Math.Max(1,current.Width);}
                while(col<Math.Min(line.Length,Emulator.Cols)&&line[col].Width==1&&line[col].Attributes==attrs&&Emulator.Selection.IsCellSelected(col,row)==selected&&cell.Width==1);
                var fg=ColorBrush(attrs.GetFgColor(),attrs.GetFgColorMode(),foreground);var bg=ColorBrush(attrs.GetBgColor(),attrs.GetBgColorMode(),background);
                if(attrs.IsInverse()^Emulator.ReverseVideo)(fg,bg)=(bg,fg);
                if(selected)bg=selection;
                var rect=new Rect(start*cellWidth,row*cellHeight,(col-start)*cellWidth,cellHeight);
                context.FillRectangle(bg,rect);
                if(!attrs.IsInvisible()){
                    var formatted=Format(text.ToString(),fg,attrs.IsBold(),attrs.IsItalic());
                    using(context.PushClip(rect))context.DrawText(formatted,new Point(rect.X,rect.Y));
                    if(attrs.IsUnderline())context.DrawLine(new Pen(fg),new Point(rect.Left,rect.Bottom-2),new Point(rect.Right,rect.Bottom-2));
                    if(attrs.IsStrikethrough())context.DrawLine(new Pen(fg),new Point(rect.Left,rect.Y+cellHeight*.55),new Point(rect.Right,rect.Y+cellHeight*.55));
                }
            }
        }
        var cursorRow=buffer.YBase+buffer.Y-buffer.ViewportY;
        if(Emulator.CursorVisible&&cursorRow>=0&&cursorRow<Emulator.Rows){var rect=new Rect(buffer.X*cellWidth,cursorRow*cellHeight,cellWidth,cellHeight);context.DrawRectangle(null,new Pen(cursor,IsFocused?2:1),rect);}
    }
    static readonly string[] Basic=["#171421","#E06C75","#98C379","#E5C07B","#61AFEF","#C678DD","#56B6C2","#DCDCE4","#626478","#FF8994","#B3E493","#FFDD95","#8AC9FF","#E5A0FF","#7EDDE4","#FFFFFF"];
    static readonly string[] LightBasic=["#222238","#AB2940","#28613A","#805200","#2855AC","#853397","#13636D","#666679","#58586D","#B82D47","#2C7044","#8B5700","#315FC1","#993AAB","#087380","#FFFFFF"];
    IBrush ColorBrush(int value,int mode,IBrush fallback)
    {
        if(mode==1)return new SolidColorBrush(Color.FromRgb((byte)(value>>16),(byte)(value>>8),(byte)value));
        if(value is <0 or >255)return fallback;
        if(value<16)return Brush.Parse((light?LightBasic:Basic)[value]);
        if(value>=232){var c=(byte)(8+(value-232)*10);return new SolidColorBrush(Color.FromRgb(c,c,c));}
        var index=value-16;static byte Cube(int c)=>(byte)(c==0?0:55+c*40);
        return new SolidColorBrush(Color.FromRgb(Cube(index/36),Cube(index/6%6),Cube(index%6)));
    }
    static XT.Input.KeyModifiers Modifiers(KeyModifiers mods)
    {
        var result=XT.Input.KeyModifiers.None;if(mods.HasFlag(KeyModifiers.Control))result|=XT.Input.KeyModifiers.Control;if(mods.HasFlag(KeyModifiers.Alt))result|=XT.Input.KeyModifiers.Alt;if(mods.HasFlag(KeyModifiers.Shift))result|=XT.Input.KeyModifiers.Shift;return result;
    }
    protected override async void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);if(e.Handled||disposed)return;
        if(e.Key==Key.F&&e.KeyModifiers==KeyModifiers.Control){e.Handled=true;SearchRequested?.Invoke();return;}
        if((e.Key==Key.C&&e.KeyModifiers.HasFlag(KeyModifiers.Control)&&(Emulator.Selection.HasSelection||e.KeyModifiers.HasFlag(KeyModifiers.Shift)))){e.Handled=true;await TryClipboardAsync(CopyAsync);return;}
        if((e.Key==Key.V&&e.KeyModifiers.HasFlag(KeyModifiers.Control))||(e.Key==Key.Insert&&e.KeyModifiers==KeyModifiers.Shift)){e.Handled=true;await TryClipboardAsync(PasteAsync);return;}
        var name=e.Key switch{Key.Enter=>"Enter",Key.Back=>"Backspace",Key.Up=>"UpArrow",Key.Down=>"DownArrow",Key.Left=>"LeftArrow",Key.Right=>"RightArrow",_=>e.Key.ToString()};
        if(Enum.TryParse<XT.Input.Key>(name,out var special)&&e.Key is not (>=Key.A and <=Key.Z) && e.Key is not (>=Key.D0 and <=Key.D9)){
            Input?.Invoke(Emulator.GenerateKeyInput(special,Modifiers(e.KeyModifiers)));e.Handled=true;return;}
        if(e.KeyModifiers.HasFlag(KeyModifiers.Control)||e.KeyModifiers.HasFlag(KeyModifiers.Alt)){
            char? c=e.Key is >=Key.A and <=Key.Z?(char)('a'+e.Key-Key.A):e.Key is >=Key.D0 and <=Key.D9?(char)('0'+e.Key-Key.D0):e.Key switch{Key.Space=>' ',Key.OemOpenBrackets=>'[',Key.OemCloseBrackets=>']',Key.OemBackslash=>'\\',_=>null};
            if(c is {} character){Input?.Invoke(Emulator.GenerateCharInput(character,Modifiers(e.KeyModifiers)));e.Handled=true;}
        }
    }
    protected override void OnTextInput(TextInputEventArgs e){base.OnTextInput(e);if(!disposed&&!e.Handled&&!string.IsNullOrEmpty(e.Text)){Input?.Invoke(e.Text);Emulator.Selection.ClearSelection();Emulator.ScrollToBottom();InvalidateVisual();e.Handled=true;}}
    public async Task CopyAsync(){var clipboard=TopLevel.GetTopLevel(this)?.Clipboard;if(clipboard is not null&&Emulator.Selection.HasSelection)await clipboard.SetTextAsync(Emulator.Selection.GetSelectionText());}
    public async Task PasteAsync(){var clipboard=TopLevel.GetTopLevel(this)?.Clipboard;if(clipboard is null)return;var text=await clipboard.TryGetTextAsync();if(string.IsNullOrEmpty(text))return;if(Encoding.UTF8.GetByteCount(text)>65500){UiWarning?.Invoke("PasteTooLarge");return;}Input?.Invoke(Emulator.BracketedPasteMode?"\u001b[200~"+text+"\u001b[201~":text);}
    async Task TryClipboardAsync(Func<Task> operation){try{await operation();}catch(Exception e) when(e is IOException or InvalidOperationException or NotSupportedException or System.Runtime.InteropServices.ExternalException){UiWarning?.Invoke("ClipboardError");}}
    string LineText(int row)
    {
        var line=Emulator.Buffer.GetLine(row);if(line is null)return "";
        var text=new StringBuilder();
        for(var col=0;col<Math.Min(line.Length,Emulator.Cols);col++){var cell=line[col];if(cell.Width==0)continue;text.Append(string.IsNullOrEmpty(cell.Content)?" ":cell.Content);}
        return text.ToString().TrimEnd();
    }
    public string GetBufferText()
    {
        var lines=new List<string>();var total=Emulator.Buffer.YBase+Emulator.Rows;
        for(var row=0;row<total;row++)lines.Add(LineText(row));
        while(lines.Count>0&&lines[^1].Length==0)lines.RemoveAt(lines.Count-1);
        return string.Join("\n",lines);
    }
    public IReadOnlyList<TerminalMatch> FindMatches(string query,bool caseSensitive=false)
    {
        var result=new List<TerminalMatch>();if(string.IsNullOrEmpty(query))return result;
        var comparison=caseSensitive?StringComparison.Ordinal:StringComparison.OrdinalIgnoreCase;var total=Emulator.Buffer.YBase+Emulator.Rows;
        for(var row=0;row<total;row++)
        {
            var line=Emulator.Buffer.GetLine(row);if(line is null)continue;
            var text=new StringBuilder();var cells=new List<int>();
            for(var col=0;col<Math.Min(line.Length,Emulator.Cols);col++){var cell=line[col];if(cell.Width==0)continue;var value=string.IsNullOrEmpty(cell.Content)?" ":cell.Content;for(var k=0;k<value.Length;k++){text.Append(value[k]);cells.Add(col);}}
            var valueText=text.ToString();var index=0;
            while((index=valueText.IndexOf(query,index,comparison))>=0){result.Add(new TerminalMatch(row,cells.Count>index?cells[index]:index,query.Length));index+=Math.Max(1,query.Length);}
        }
        return result;
    }
    public void SelectMatch(TerminalMatch match)
    {
        ScrollTo(Math.Clamp(match.Line,0,Math.Max(0,Emulator.Buffer.YBase)));
        var row=Math.Clamp(match.Line-Emulator.Buffer.ViewportY,0,Emulator.Rows-1);
        var col=Math.Clamp(match.Column,0,Emulator.Cols-1);var end=Math.Clamp(col+Math.Max(1,match.Length)-1,col,Emulator.Cols-1);
        Emulator.Selection.StartSelection(col,row);Emulator.Selection.UpdateSelection(end,row);Emulator.Selection.EndSelection();InvalidateVisual();
    }
    public void ClearSelection(){Emulator.Selection.ClearSelection();InvalidateVisual();}
    (int Col,int Row) Cell(Point p)=>(Math.Clamp((int)(p.X/cellWidth),0,Emulator.Cols-1),Math.Clamp((int)(p.Y/cellHeight),0,Emulator.Rows-1));
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);if(disposed)return;Focus();var p=e.GetPosition(this);var cell=Cell(p);
        if(e.Pointer.Type is PointerType.Touch or PointerType.Pen)
        {
            selecting=false;touchSelecting=false;
            if(e.Pointer.Type==PointerType.Pen){selecting=true;Emulator.Selection.StartSelection(cell.Col,cell.Row);e.Pointer.Capture(this);e.Handled=true;return;}
            touchPanning=true;touchStart=p;touchStartY=p.Y;panStartViewport=Emulator.Buffer.ViewportY;longPress?.Stop();
            longPress=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(450)};
            longPress.Tick+=(_,_)=>{longPress?.Stop();if(!touchPanning)return;touchPanning=false;touchSelecting=true;Emulator.Selection.StartSelection(cell.Col,cell.Row);InvalidateVisual();};
            longPress.Start();e.Pointer.Capture(this);e.Handled=true;return;
        }
        if(e.GetCurrentPoint(this).Properties.IsLeftButtonPressed&&(Emulator.MouseTrackingMode==XT.Input.MouseTrackingMode.None||e.KeyModifiers.HasFlag(KeyModifiers.Shift))){selecting=true;Emulator.Selection.StartSelection(cell.Col,cell.Row);e.Pointer.Capture(this);}else SendMouse(e,XT.Input.MouseEventType.Down);e.Handled=true;
    }
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);if(disposed)return;var p=e.GetPosition(this);
        if(touchPanning&&!touchSelecting){if(Math.Abs(p.Y-touchStart.Y)>6||Math.Abs(p.X-touchStart.X)>6){longPress?.Stop();var lines=(int)((touchStartY-p.Y)/Math.Max(1,cellHeight));ScrollTo(Math.Clamp(panStartViewport-lines,0,Math.Max(0,Emulator.Buffer.YBase)));}return;}
        if(touchSelecting){var c=Cell(p);Emulator.Selection.UpdateSelection(c.Col,c.Row);InvalidateVisual();return;}
        if(selecting){var c=Cell(p);Emulator.Selection.UpdateSelection(c.Col,c.Row);InvalidateVisual();}
        else if(Emulator.MouseTrackingMode!=XT.Input.MouseTrackingMode.None&&e.Pointer.Type==PointerType.Mouse)SendMouse(e,e.GetCurrentPoint(this).Properties.IsLeftButtonPressed?XT.Input.MouseEventType.Drag:XT.Input.MouseEventType.Move);
    }
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);if(disposed)return;longPress?.Stop();
        if(touchSelecting){Emulator.Selection.EndSelection();touchSelecting=false;e.Pointer.Capture(null);e.Handled=true;return;}
        if(touchPanning){touchPanning=false;e.Pointer.Capture(null);e.Handled=true;return;}
        if(selecting){Emulator.Selection.EndSelection();selecting=false;e.Pointer.Capture(null);}else if(e.Pointer.Type==PointerType.Mouse)SendMouse(e,XT.Input.MouseEventType.Up);e.Handled=true;
    }
    void SendMouse(PointerEventArgs e,XT.Input.MouseEventType kind){var p=e.GetCurrentPoint(this).Properties;var b=p.IsRightButtonPressed?XT.Input.MouseButton.Right:p.IsMiddleButtonPressed?XT.Input.MouseButton.Middle:XT.Input.MouseButton.Left;var c=Cell(e.GetPosition(this));var sequence=Emulator.GenerateMouseEvent(b,c.Col,c.Row,kind,Modifiers(e.KeyModifiers));if(!string.IsNullOrEmpty(sequence))Input?.Invoke(sequence);}
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e){base.OnPointerWheelChanged(e);if(disposed)return;if(Emulator.MouseTrackingMode!=XT.Input.MouseTrackingMode.None&&!e.KeyModifiers.HasFlag(KeyModifiers.Shift)){var c=Cell(e.GetPosition(this));var up=e.Delta.Y>0;Input?.Invoke(Emulator.GenerateMouseEvent(up?XT.Input.MouseButton.WheelUp:XT.Input.MouseButton.WheelDown,c.Col,c.Row,up?XT.Input.MouseEventType.WheelUp:XT.Input.MouseEventType.WheelDown,Modifiers(e.KeyModifiers)));}else{Emulator.ScrollLines((int)(-e.Delta.Y*3));ViewportChanged?.Invoke();InvalidateVisual();}e.Handled=true;}
    public void ScrollTo(int line){Emulator.Buffer.ScrollToLine(line);ViewportChanged?.Invoke();InvalidateVisual();}
    public void Dispose(){disposed=true;longPress?.Stop();Input=null;GridChanged=null;ViewportChanged=null;UiWarning=null;SearchRequested=null;Emulator.Dispose();}
}
