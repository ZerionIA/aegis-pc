using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Threading;
using Aegis.Domain;
namespace Aegis.Desktop;

public sealed record Choice(string Id,string Label);
public sealed class SensorGroup(string title)
{
    public string Title{get;}=title;
    public ObservableCollection<MetricRow> Items{get;}=[];
}
public sealed partial class MainViewModel
{
    private readonly GameSessionPlanner gamePlanner=new(missingObservations:12);
    private readonly DispatcherTimer gameTimer=new(){Interval=TimeSpan.FromSeconds(1)};
    private bool leagueClientDetected,gameProcessDetected,hudSuppressed,showHudOnStartup=true;
    public bool ShowHudOnStartup{get=>showHudOnStartup;set{showHudOnStartup=value;Changed();}}
    public bool IsHudVisible=>widget is not null;
    public string GameDetectionHint=>L.Current[leagueClientDetected&&!gameProcessDetected?"gaming.client.hint":"gaming.hint"];
    private bool closingRequested,hudAutoOpened,gameScanBusy,automaticSession,autoRecordGames=true,showGameHud=true,autoGameFrames;
    private DateTimeOffset recordingSince;
    private string customGameExecutables="",detectedGame="Aucun jeu détecté",hudCorner="TopCenter",hudLayout="Horizontal";
    private double hudOpacity=.82,hudScale=1;
    private bool hudShowFps=true,hudShowCpu=true,hudShowGpu=true,hudShowRam=true,hudShowCpuTemp=true,hudShowGpuTemp=true,hudShowVram,hudShowPower,hudShowStorageTemp;
    private ProcessRow? processToAdd;
    public ProcessRow? ProcessToAdd{get=>processToAdd;set{processToAdd=value;Changed();}}
    internal IntPtr GameWindow{get;private set;}
    internal string? SmokeGameOnly{get;set;}
    internal string GamingDebug=>$"detected={DetectedGame}; latest={latest is not null}; command={RecordCommand.CanExecute(null)}; active={recorder.Active}; planner={gamePlanner.Active?.Title}; status={Status}";
    public ObservableCollection<SensorGroup> SensorGroups{get;}=[];
    private string sensorFilter="all",sensorQuery="";
    private bool includeMissingSensors=true;
    public Choice[] SensorFilters{get;}=[new("all","Tous les composants"),new("Processeur · CPU","Processeur · CPU"),new("Carte graphique · GPU","Carte graphique · GPU"),new("Mémoire · RAM","Mémoire · RAM"),new("Réseau","Réseau"),new("Stockage","Stockage"),new("Système","Système")];
    public string SensorFilter{get=>sensorFilter;set{sensorFilter=value;Changed();if(latest is not null)RefreshSensorGroups(latest);}}
    public string SensorQuery{get=>sensorQuery;set{sensorQuery=value;Changed();if(latest is not null)RefreshSensorGroups(latest);}}
    public bool IncludeMissingSensors{get=>includeMissingSensors;set{includeMissingSensors=value;Changed();if(latest is not null)RefreshSensorGroups(latest);}}
    public bool AutoRecordGames{get=>autoRecordGames;set{autoRecordGames=value;Changed();}}
    public bool AutoGameFrames{get=>autoGameFrames;set{autoGameFrames=value;Changed();}}
    public bool ShowGameHud{get=>showGameHud;set{showGameHud=value;if(!value&&hudAutoOpened)widget?.Close();Changed();}}
    public string CustomGameExecutables{get=>customGameExecutables;set{customGameExecutables=value;Changed();}}
    public string DetectedGame{get=>detectedGame;private set{detectedGame=value;Changed();}}
    public string HudCorner{get=>hudCorner;set{hudCorner=Corners.Any(c=>c.Id==value)?value:"TopCenter";Changed();}}
    public string HudLayout{get=>hudLayout;set{hudLayout=HudLayouts.Any(l=>l.Id==value)?value:"Horizontal";Changed();}}
    public bool HudShowFps{get=>hudShowFps;set{hudShowFps=value;Changed();Changed(nameof(ShowLiveFpsTile));}}
    public bool HudShowCpu{get=>hudShowCpu;set{hudShowCpu=value;Changed();}}
    public bool HudShowGpu{get=>hudShowGpu;set{hudShowGpu=value;Changed();}}
    public bool HudShowRam{get=>hudShowRam;set{hudShowRam=value;Changed();}}
    public bool HudShowCpuTemp{get=>hudShowCpuTemp;set{hudShowCpuTemp=value;Changed();}}
    public bool HudShowGpuTemp{get=>hudShowGpuTemp;set{hudShowGpuTemp=value;Changed();}}
    public bool HudShowVram{get=>hudShowVram;set{hudShowVram=value;Changed();}}
    public bool HudShowPower{get=>hudShowPower;set{hudShowPower=value;Changed();}}
    public bool HudShowStorageTemp{get=>hudShowStorageTemp;set{hudShowStorageTemp=value;Changed();}}
    public double HudOpacity{get=>hudOpacity;set{if(double.IsFinite(value)){hudOpacity=Math.Clamp(value,.25,1);Changed();}}}
    public double HudScale{get=>hudScale;set{if(double.IsFinite(value)){hudScale=Math.Clamp(value,.75,1.5);Changed();}}}
    public Choice[] Corners{get;}=[new("TopCenter","En haut au centre"),new("BottomCenter","En bas au centre"),new("TopLeft","En haut à gauche"),new("TopRight","En haut à droite"),new("BottomLeft","En bas à gauche"),new("BottomRight","En bas à droite")];
    public Choice[] HudLayouts{get;}=[new("Horizontal","Barre horizontale"),new("Compact","Bloc vertical compact")];
    public Choice[] Languages{get;}=[new("fr","Français"),new("en","English")];
    public string Language{get=>L.Current.Language;set{L.Current.SetLanguage(value);Changed(null);}}
    public string CpuTemperature=>ComponentTemperature("cpu");
    public string GpuTemperature=>ComponentTemperature("gpu");
    public string StorageTemperature=>StorageTempReading();
    public string Vram=>VramReading();
    public string HudPower=>PowerReading();
    public string HudBarSession=>latest is null?L.Current["hud.starting"]:recorder.Active?"● "+(DateTimeOffset.UtcNow-recordingSince).ToString(@"hh:mm:ss"):"● LIVE";
    public string HudSession=>recorder.Active?L.Current.Translate("● Session en cours")+" · "+(DateTimeOffset.UtcNow-recordingSince).ToString(@"hh\:mm\:ss"):L.Current.Translate("Mesures en direct");
    private string ComponentTemperature(string component)
    {
        var values=latest?.Metrics.Where(m=>m.Id.Contains(component,StringComparison.OrdinalIgnoreCase)&&Metrics.IsTemperatureReading(m)&&m.State==MetricState.Available&&m.Value.HasValue).Select(m=>m.Value!.Value).ToArray();
        return values is {Length:>0}?Format(values.Max(),"°C"):"—";
    }
    private string StorageTempReading()
    {
        var values=latest?.Metrics.Where(m=>(m.Id.Contains("nvme",StringComparison.OrdinalIgnoreCase)||m.Id.Contains("hdd",StringComparison.OrdinalIgnoreCase)||m.Id.Contains("ssd",StringComparison.OrdinalIgnoreCase)||m.Id.Contains("storage",StringComparison.OrdinalIgnoreCase))&&Metrics.IsTemperatureReading(m)&&m.State==MetricState.Available&&m.Value.HasValue).Select(m=>m.Value!.Value).ToArray();
        return values is {Length:>0}?Format(values.Max(),"°C"):"—";
    }
    private string VramReading()
    {
        var used=latest?.Metrics.FirstOrDefault(m=>m.Id.Contains("gpu",StringComparison.OrdinalIgnoreCase)&&m.Name.Contains("Memory Used",StringComparison.OrdinalIgnoreCase)&&m.State==MetricState.Available&&m.Value.HasValue);
        if(used?.Value is double v)return used.Unit=="Mo"&&v>=1024?$"{v/1024:F1} Go":$"{v:F0} {used.Unit}";
        var load=latest?.Metrics.FirstOrDefault(m=>m.Id.Contains("gpu",StringComparison.OrdinalIgnoreCase)&&m.Name.Contains("Memory",StringComparison.OrdinalIgnoreCase)&&m.Unit=="%"&&m.State==MetricState.Available&&m.Value.HasValue);
        return load?.Value is double pct?Format(pct,"%"):"—";
    }
    private string PowerReading()
    {
        var gpuW=latest?.Metrics.Where(m=>m.Id.Contains("gpu",StringComparison.OrdinalIgnoreCase)&&m.Unit=="W"&&m.State==MetricState.Available&&m.Value.HasValue).Select(m=>m.Value!.Value).DefaultIfEmpty(-1).Max()??-1;
        var cpuW=latest?.Metrics.Where(m=>m.Id.Contains("cpu",StringComparison.OrdinalIgnoreCase)&&m.Name.Contains("Package",StringComparison.OrdinalIgnoreCase)&&m.Unit=="W"&&m.State==MetricState.Available&&m.Value.HasValue).Select(m=>m.Value!.Value).DefaultIfEmpty(-1).Max()??-1;
        if(cpuW>=0&&gpuW>=0)return $"{cpuW:F0}/{gpuW:F0} W";
        if(gpuW>=0)return $"{gpuW:F0} W";
        if(cpuW>=0)return $"{cpuW:F0} W";
        return "—";
    }
    private void AddSelectedProcessToCustomGames()
    {
        if(ProcessToAdd is not {Id:>0} row)return;
        string updated=GameCatalog.AppendCustom(CustomGameExecutables,row.Name);
        if(updated==CustomGameExecutables){Status=L.Current["games.picker.exists"];return;}
        CustomGameExecutables=updated;
        SaveSettings(false);
        Status=L.Current["games.picker.added"]+": "+row.Name+".exe";
    }
    private void InitializeGaming(){L.Current.Changed+=OnLanguageChanged;gameTimer.Tick+=async(_,_)=>await ScanGamesAsync();gameTimer.Start();_ = ScanGamesAsync();}
    private void OnLanguageChanged(){if(selected is not null)ShowSummary(selected);SensorGroups.Clear();if(latest is not null)RefreshSensorGroups(latest);Changed(null);}
    internal void ShowStartupHud(){if(ShowHudOnStartup)EnsureHud();}
    private void EnsureHud()
    {
        if(widget is not null)return;
        widget=new(this);widget.Closed+=(_,_)=>{widget=null;Changed(nameof(IsHudVisible));};widget.Show();Changed(nameof(IsHudVisible));
    }
    private void OpenHud(){hudAutoOpened=false;if(widget is not null){hudSuppressed=true;widget.Close();return;}hudSuppressed=false;EnsureHud();}
    private async Task ScanGamesAsync()
    {
        if(gameScanBusy||shuttingDown||closingRequested)return;gameScanBusy=true;
        try
        {
            string custom=CustomGameExecutables;
            var scan=await Task.Run(()=>
            {
                var list=new List<(GameProcess Game,IntPtr Window)>();bool client=false;
                foreach(var process in Process.GetProcesses())using(process)
                {
                    try{if(SmokeGameOnly is not null&&!string.Equals(process.ProcessName,SmokeGameOnly,StringComparison.OrdinalIgnoreCase))continue;string executable=process.ProcessName;if(GameCatalog.LauncherTitle(executable)=="League of Legends")client=true;string? name=GameCatalog.Title(executable,custom);if(name is not null)list.Add((new(process.Id,process.StartTime.ToUniversalTime().Ticks,process.ProcessName,name),process.MainWindowHandle));}
                    catch(Exception e)when(e is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException){}
                }
                return (Games:list.OrderByDescending(g=>g.Window!=IntPtr.Zero).ThenBy(g=>g.Game.Id).ToArray(),Client:client);
            });
            if(shuttingDown||closingRequested)return;
            var found=scan.Games;leagueClientDetected=scan.Client;gameProcessDetected=found.Length>0;
            GameWindow=found.FirstOrDefault().Window;
            DetectedGame=found.FirstOrDefault().Game?.Title??(scan.Client?"Client LoL ouvert — en attente d’une partie":"Aucun jeu détecté");
            Changed(nameof(GameDetectionHint));
            if(!AutoRecordGames&&automaticSession)
            {gamePlanner.SuppressActive();automaticSession=false;if(recorder.Active)await ToggleRecord();}
            var change=gamePlanner.Observe(found.Select(g=>g.Game).ToArray(),AutoRecordGames&&!recorder.Active&&pendingSave is null&&latest is not null&&RecordCommand.CanExecute(null));
            if(change is {Started:true})
            {
                automaticSession=true;SessionName=change.Game.Title;
                // Sensor capture by default. ETW/PresentMon remains an explicit optional choice.
                SelectedProcess=AutoGameFrames?new(change.Game.Id,change.Game.Executable):new(0,"Capteurs uniquement");
                await ToggleRecord();
            }
            else if(change is {Started:false}&&automaticSession)
            {automaticSession=false;if(recorder.Active)await ToggleRecord();}
            if(found.Length==0){if(hudAutoOpened){widget?.Close();hudAutoOpened=false;}hudSuppressed=false;}
            if(ShowGameHud&&!hudSuppressed&&found.Length>0&&widget is null){hudAutoOpened=true;EnsureHud();}
        }
        catch(Exception e){Error(e);if(!recorder.Active){automaticSession=false;gamePlanner.SuppressActive();}}
        finally{gameScanBusy=false;}
    }
    private void ManualSessionIntent(){if(automaticSession||gamePlanner.Active is not null){gamePlanner.SuppressActive();automaticSession=false;}}
    internal void ResumeAfterCancelledClose(){closingRequested=false;gameTimer.Start();}
    internal void SmokePreferences()
    {
        if(!L.Current.PacksComplete)throw new InvalidOperationException("Language packs incomplete");
        string previous=Language;Language="en";
        if(L.Current.Translate("Réglages")!="Settings")throw new InvalidOperationException("English pack missing");
        Language=previous;HudCorner="BottomRight";HudLayout="Compact";HudOpacity=.55;HudScale=1.2;HudShowVram=true;
        if(!SaveSettings(false))throw new InvalidOperationException("Preferences not saved");
        using var json=System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText(System.IO.Path.Combine(data,"settings.json")));
        if(!json.RootElement.GetProperty("CloseToTray").GetBoolean()||!json.RootElement.GetProperty("ShowHudOnStartup").GetBoolean())throw new InvalidOperationException("Lifecycle defaults not persisted");
        if(json.RootElement.GetProperty("HudCorner").GetString()!="BottomRight"||json.RootElement.GetProperty("HudLayout").GetString()!="Compact"||json.RootElement.GetProperty("HudScale").GetDouble()!=1.2||!json.RootElement.GetProperty("HudShowVram").GetBoolean())throw new InvalidOperationException("HUD preferences not persisted");
        HudCorner="TopCenter";HudLayout="Horizontal";HudOpacity=.82;HudScale=1;HudShowVram=false;
        var cardBytes=SessionCardExporter.RenderPng(Context(),Theme,Language);
        if(cardBytes.Length<100||cardBytes[0]!=0x89||cardBytes[1]!=0x50||cardBytes[2]!=0x4E||cardBytes[3]!=0x47)throw new InvalidOperationException("PNG session card export invalid");
        if(latest is not null)
        {
            RefreshSensorGroups(latest);var first=SensorGroups[0];RefreshSensorGroups(latest);
            if(!ReferenceEquals(first,SensorGroups[0]))throw new InvalidOperationException("Sensor group state lost each sample");
            SensorQuery="__no_sensor_matches__";if(SensorGroups.Count!=0)throw new InvalidOperationException("Sensor search ineffective");SensorQuery="";
        }
        SaveSettings(false);
    }
    private static string SensorCategory(Metric metric)
    {
        string id=metric.Id.ToLowerInvariant();
        if(id.Contains("gpu"))return "Carte graphique · GPU";
        if(id.Contains("cpu"))return "Processeur · CPU";
        if(id.StartsWith("ram."))return "Mémoire · RAM";
        if(id.StartsWith("net."))return "Réseau";
        if(id.StartsWith("disk.")||id.Contains("nvme")||id.Contains("hdd")||id.Contains("ssd")||id.Contains("storage"))return "Stockage";
        return "Système";
    }
    private static int SensorOrder(Metric metric)=>metric.Unit switch{"°C"=>0,"%"=>1,"W"=>2,"MHz"=>3,_=>4};
    private void RefreshSensorGroups(Snapshot snapshot)
    {
        string[] order=["Processeur · CPU","Carte graphique · GPU","Mémoire · RAM","Réseau","Stockage","Système"];
        var visible=new HashSet<string>();
        foreach(var category in order)
        {
            var rows=snapshot.Metrics.Where(m=>SensorCategory(m)==category&&(SensorFilter=="all"||SensorFilter==category)&&(IncludeMissingSensors||m.Value.HasValue)&&(m.Name.Contains(SensorQuery,StringComparison.OrdinalIgnoreCase)||m.Device.Contains(SensorQuery,StringComparison.OrdinalIgnoreCase))).OrderBy(m=>!m.Value.HasValue).ThenBy(SensorOrder).ThenBy(m=>m.Device).ThenBy(m=>m.Name,StringComparer.CurrentCultureIgnoreCase)
                .Select(m=>new MetricRow(m.Device,m.Name,Format(m.Value,m.Unit),m.Source)).ToArray();
            if(rows.Length==0)continue;visible.Add(category);
            var group=SensorGroups.FirstOrDefault(g=>g.Title==category);
            if(group is null){group=new(category);int index=SensorGroups.Count(g=>Array.IndexOf(order,g.Title)<Array.IndexOf(order,category));SensorGroups.Insert(index,group);}
            for(int i=0;i<rows.Length;i++){if(i>=group.Items.Count)group.Items.Add(rows[i]);else if(group.Items[i]!=rows[i])group.Items[i]=rows[i];}
            while(group.Items.Count>rows.Length)group.Items.RemoveAt(group.Items.Count-1);
        }
        foreach(var removed in SensorGroups.Where(g=>!visible.Contains(g.Title)).ToArray())SensorGroups.Remove(removed);
    }
}
