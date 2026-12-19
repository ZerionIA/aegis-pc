using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;
namespace Aegis.Desktop;
public sealed class SensorWidget:Window
{
    private readonly MainViewModel model;
    private readonly Border panel;
    private readonly StackPanel container;
    public SensorWidget(MainViewModel model)
    {
        this.model=model;Title="Aegis HUD";SizeToContent=SizeToContent.WidthAndHeight;
        WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;
        Background=Brushes.Transparent;Topmost=true;ShowInTaskbar=false;ShowActivated=false;Focusable=false;DataContext=model;
        container=new StackPanel{Margin=new Thickness(12,7,12,7)};
        panel=new Border{CornerRadius=new CornerRadius(7),BorderThickness=new Thickness(1),Child=container};
        Content=panel;
        RebuildContent();
        SourceInitialized+=(_,_)=>{var hwnd=new WindowInteropHelper(this).Handle;int style=GetWindowLong(hwnd,-20);SetWindowLong(hwnd,-20,style|0x08000000|0x00000020|0x00000080);};
        Loaded+=(_,_)=>Apply();model.PropertyChanged+=OnChanged;Closed+=(_,_)=>model.PropertyChanged-=OnChanged;
    }
    private void OnChanged(object? sender,PropertyChangedEventArgs args)
    {
        if(args.PropertyName is null
            or nameof(MainViewModel.Theme)
            or nameof(MainViewModel.HudLayout)
            or nameof(MainViewModel.HudShowFps)
            or nameof(MainViewModel.ShowLiveFpsTile)
            or nameof(MainViewModel.HudShowCpu)
            or nameof(MainViewModel.HudShowGpu)
            or nameof(MainViewModel.HudShowRam)
            or nameof(MainViewModel.HudShowCpuTemp)
            or nameof(MainViewModel.HudShowGpuTemp)
            or nameof(MainViewModel.HudShowVram)
            or nameof(MainViewModel.HudShowPower)
            or nameof(MainViewModel.HudShowStorageTemp))
        {
            RebuildContent();
            Apply();
            return;
        }
        if(args.PropertyName is nameof(MainViewModel.HudCorner) or nameof(MainViewModel.HudOpacity) or nameof(MainViewModel.HudScale) or nameof(MainViewModel.DetectedGame))
            Apply();
    }
    private (Brush Bg,Brush Border,Brush Label,Brush Value,Brush Accent) Palette()=>model.Theme switch
    {
        "Light"=>(
            new SolidColorBrush(Color.FromRgb(245,248,243)),
            new SolidColorBrush(Color.FromRgb(205,215,200)),
            new SolidColorBrush(Color.FromRgb(82,100,84)),
            new SolidColorBrush(Color.FromRgb(20,34,24)),
            new SolidColorBrush(Color.FromRgb(58,107,40))),
        "Midnight"=>(
            new SolidColorBrush(Color.FromRgb(12,16,26)),
            new SolidColorBrush(Color.FromRgb(43,61,85)),
            new SolidColorBrush(Color.FromRgb(155,173,202)),
            new SolidColorBrush(Color.FromRgb(237,244,251)),
            new SolidColorBrush(Color.FromRgb(131,201,255))),
        _=>(
            new SolidColorBrush(Color.FromRgb(10,14,12)),
            new SolidColorBrush(Color.FromRgb(52,73,54)),
            new SolidColorBrush(Color.FromRgb(163,181,159)),
            Brushes.White,
            new SolidColorBrush(Color.FromRgb(193,246,139)))
    };
    private void RebuildContent()
    {
        var (bg,border,labelBrush,valueBrush,accentBrush)=Palette();
        panel.Background=bg;panel.BorderBrush=border;
        bool compact=model.HudLayout=="Compact";
        container.Children.Clear();
        container.Orientation=compact?Orientation.Vertical:Orientation.Horizontal;
        container.Margin=compact?new Thickness(12,9,12,9):new Thickness(12,7,12,7);

        var header=new DockPanel{Margin=compact?new Thickness(0,0,0,6):new Thickness(0,0,12,0)};
        var brand=new TextBlock{Text="AEGIS",FontSize=10,FontWeight=FontWeights.Bold,Foreground=accentBrush,VerticalAlignment=VerticalAlignment.Center};
        header.Children.Add(brand);
        if(compact)
        {
            var compactState=new TextBlock{FontSize=10,Foreground=accentBrush,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(12,0,0,0)};
            compactState.SetBinding(TextBlock.TextProperty,new Binding(nameof(MainViewModel.HudBarSession)));
            DockPanel.SetDock(compactState,Dock.Right);
            header.Children.Add(compactState);
        }
        container.Children.Add(header);

        var items=new List<(string Label,string Property,bool Highlight)>();
        if(model.ShowLiveFpsTile)items.Add(("FPS",nameof(MainViewModel.HudFpsDisplay),true));
        if(model.HudShowCpu)items.Add(("CPU",nameof(MainViewModel.Cpu),false));
        if(model.HudShowGpu)items.Add(("GPU",nameof(MainViewModel.Gpu),false));
        if(model.HudShowRam)items.Add(("RAM",nameof(MainViewModel.Memory),false));
        if(model.HudShowVram)items.Add(("VRAM",nameof(MainViewModel.Vram),false));
        if(model.HudShowCpuTemp)items.Add(("CPU °C",nameof(MainViewModel.CpuTemperature),false));
        if(model.HudShowGpuTemp)items.Add(("GPU °C",nameof(MainViewModel.GpuTemperature),false));
        if(model.HudShowStorageTemp)items.Add(("SSD °C",nameof(MainViewModel.StorageTemperature),false));
        if(model.HudShowPower)items.Add(("PWR",nameof(MainViewModel.HudPower),false));
        if(items.Count==0)items.Add(("CPU",nameof(MainViewModel.Cpu),false));

        foreach(var (label,property,highlight) in items)
        {
            var row=new DockPanel{Margin=compact?new Thickness(0,2,0,2):new Thickness(0,0,13,0),VerticalAlignment=VerticalAlignment.Center};
            var lbl=new TextBlock{Text=label,Foreground=highlight?accentBrush:labelBrush,FontSize=11,FontWeight=highlight?FontWeights.SemiBold:FontWeights.Normal,Margin=new Thickness(0,0,compact?12:6,0),VerticalAlignment=VerticalAlignment.Center};
            var val=new TextBlock{Foreground=highlight?accentBrush:valueBrush,FontSize=12,FontWeight=FontWeights.SemiBold,MinWidth=compact?54:44,TextAlignment=compact?TextAlignment.Right:TextAlignment.Left,VerticalAlignment=VerticalAlignment.Center};
            val.SetBinding(TextBlock.TextProperty,new Binding(property));
            if(compact)DockPanel.SetDock(val,Dock.Right);
            row.Children.Add(lbl);row.Children.Add(val);
            container.Children.Add(row);
        }

        if(!compact)
        {
            var state=new TextBlock{FontSize=11,Foreground=accentBrush,VerticalAlignment=VerticalAlignment.Center};
            state.SetBinding(TextBlock.TextProperty,new Binding(nameof(MainViewModel.HudBarSession)));
            container.Children.Add(state);
        }
    }
    private void Apply()
    {
        panel.Opacity=model.HudOpacity;panel.LayoutTransform=new ScaleTransform(model.HudScale,model.HudScale);UpdateLayout();
        var hwnd=new WindowInteropHelper(this).Handle;if(hwnd==IntPtr.Zero)return;
        var screen=System.Windows.Forms.Screen.FromHandle(model.GameWindow==IntPtr.Zero?new WindowInteropHelper(System.Windows.Application.Current.MainWindow).Handle:model.GameWindow);var bounds=screen.Bounds;var dpi=VisualTreeHelper.GetDpi(this);
        int x=model.HudCorner.EndsWith("Center",StringComparison.Ordinal)?bounds.Left+(bounds.Width-(int)(ActualWidth*dpi.DpiScaleX))/2:model.HudCorner.EndsWith("Right",StringComparison.Ordinal)?bounds.Right-(int)(ActualWidth*dpi.DpiScaleX)-16:bounds.Left+16;
        int y=model.HudCorner.StartsWith("Bottom",StringComparison.Ordinal)?bounds.Bottom-(int)(ActualHeight*dpi.DpiScaleY)-16:bounds.Top+16;
        SetWindowPos(hwnd,new IntPtr(-1),x,y,0,0,0x0010|0x0001);
    }
    internal bool IsPassive{get{int style=GetWindowLong(new WindowInteropHelper(this).Handle,-20);return (style&0x08000020)==0x08000020;}}
    [DllImport("user32.dll")]private static extern int GetWindowLong(IntPtr hwnd,int index);
    [DllImport("user32.dll")]private static extern int SetWindowLong(IntPtr hwnd,int index,int value);
    [DllImport("user32.dll")]private static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int width,int height,uint flags);
}
