namespace Aegis.Domain;

public sealed record GameProcess(int Id,long Started,string Executable,string Title);
public sealed record GameTransition(GameProcess Game,bool Started);

/// <summary>Process names only: no game memory, launcher inspection or network access.</summary>
public static class GameCatalog
{
    public static readonly IReadOnlyDictionary<string,string> Known=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase)
    {
        ["League of Legends"]="League of Legends",
        ["cs2"]="Counter-Strike 2",
        ["VALORANT-Win64-Shipping"]="VALORANT",
        ["FortniteClient-Win64-Shipping"]="Fortnite",
        ["RocketLeague"]="Rocket League",
        ["r5apex"]="Apex Legends",
        ["Overwatch"]="Overwatch 2",
        ["Minecraft.Windows"]="Minecraft",
        ["GTA5"]="Grand Theft Auto V",
        ["GTA5_Enhanced"]="Grand Theft Auto V Enhanced",
        ["dota2"]="Dota 2",
        ["RainbowSix"]="Rainbow Six Siege",
        ["RainbowSix_DX11"]="Rainbow Six Siege",
        ["RainbowSix_Vulkan"]="Rainbow Six Siege",
        ["eldenring"]="Elden Ring",
        ["Cyberpunk2077"]="Cyberpunk 2077",
        ["bg3"]="Baldur’s Gate 3",
        ["bg3_dx11"]="Baldur’s Gate 3",
        ["cod"]="Call of Duty",
        ["Marvel-Win64-Shipping"]="Marvel Rivals",
        ["helldivers2"]="Helldivers 2",
        ["PathOfExileSteam"]="Path of Exile",
        ["PathOfExile_x64"]="Path of Exile",
        ["PathOfExile2Steam"]="Path of Exile 2",
        ["PathOfExile2_x64"]="Path of Exile 2",
        ["Wow"]="World of Warcraft",
        ["WowClassic"]="World of Warcraft Classic",
        ["EscapeFromTarkov"]="Escape from Tarkov",
        ["TslGame"]="PUBG: BATTLEGROUNDS",
        ["project8"]="Deadlock",
        ["destiny2"]="Destiny 2",
        ["RustClient"]="Rust",
        ["Palworld-Win64-Shipping"]="Palworld",
        ["Diablo IV"]="Diablo IV",
        ["MonsterHunterWilds"]="Monster Hunter Wilds",
        ["MonsterHunterWorld"]="Monster Hunter: World",
        ["FC25"]="EA SPORTS FC 25",
        ["FC26"]="EA SPORTS FC 26",
        ["ForzaHorizon5"]="Forza Horizon 5",
        ["RDR2"]="Red Dead Redemption 2",
        ["witcher3"]="The Witcher 3",
        ["HogwartsLegacy"]="Hogwarts Legacy",
        ["Starfield"]="Starfield",
        ["b1-Win64-Shipping"]="Black Myth: Wukong",
        ["Warframe.x64"]="Warframe",
        ["GenshinImpact"]="Genshin Impact",
        ["StarRail"]="Honkai: Star Rail",
        ["Client-Win64-Shipping"]="Wuthering Waves",
        ["tf_win64"]="Team Fortress 2",
        ["Hades2"]="Hades II",
        ["Hades"]="Hades",
        ["hollow_knight"]="Hollow Knight",
        ["Discovery"]="THE FINALS",
        ["bf2042"]="Battlefield 2042",
        ["starcitizen"]="Star Citizen"
    };
    public static string? LauncherTitle(string executable)=>Normalize(executable) is var name &&
        (name.Equals("LeagueClient",StringComparison.OrdinalIgnoreCase)||name.Equals("LeagueClientUx",StringComparison.OrdinalIgnoreCase))?"League of Legends":null;
    public static string Normalize(string executable)=>executable.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)?executable[..^4]:executable;
    public static string? Title(string executable,string custom="")
    {
        string name=Normalize(executable);
        if(Known.TryGetValue(name,out var title))return title;
        return custom.Split(';',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries)
            .Select(Normalize).Any(x=>!x.Contains('/')&&!x.Contains('\\')&&string.Equals(x,name,StringComparison.OrdinalIgnoreCase))?name:null;
    }
    public static string AppendCustom(string existing,string executable)
    {
        string clean=Normalize(executable.Trim());
        if(string.IsNullOrWhiteSpace(clean)||clean.Contains('/')||clean.Contains('\\')||clean.Contains(';'))return existing;
        var entries=existing.Split(';',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries).ToList();
        if(entries.Any(e=>string.Equals(Normalize(e),clean,StringComparison.OrdinalIgnoreCase)))return existing;
        entries.Add(clean+".exe");
        return string.Join("; ",entries);
    }
}

/// <summary>Debounce start, tolerate short disappearance, never restart a manually stopped game.</summary>
public sealed class GameSessionPlanner(int missingObservations=3)
{
    private readonly int missingRequired=missingObservations>0?missingObservations:throw new ArgumentOutOfRangeException(nameof(missingObservations));
    private readonly HashSet<(int,long)> suppressed=[];
    private GameProcess? candidate;
    private int seen,missing;
    public GameProcess? Active{get;private set;}
    public void SuppressActive(){if(Active is {} game)suppressed.Add((game.Id,game.Started));Active=null;candidate=null;seen=missing=0;}
    public GameTransition? Observe(IReadOnlyList<GameProcess> games,bool mayStart)
    {
        suppressed.RemoveWhere(id=>!games.Any(g=>(g.Id,g.Started)==id));
        if(Active is {} active)
        {
            if(games.Any(g=>(g.Id,g.Started)==(active.Id,active.Started))){missing=0;return null;}
            if(++missing<missingRequired)return null;
            Active=null;candidate=null;seen=missing=0;return new(active,false);
        }
        if(!mayStart){candidate=null;seen=0;return null;}
        var next=games.FirstOrDefault(g=>!suppressed.Contains((g.Id,g.Started)));
        if(next is null){candidate=null;seen=0;return null;}
        if(candidate is null||(candidate.Id,candidate.Started)!=(next.Id,next.Started)){candidate=next;seen=1;return null;}
        if(++seen<2)return null;
        Active=next;missing=0;return new(next,true);
    }
}
