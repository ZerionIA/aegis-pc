using System.Globalization;
using System.Net;
using System.Text;
using Aegis.Domain;
namespace Aegis.Infrastructure;
public static class Reports
{
    public static string Csv(Session s)
    {
        var b=new StringBuilder("utc,elapsed_seconds,device,metric,unit,value,state,source\r\n");
        double start=s.Samples.FirstOrDefault()?.MonotonicSeconds ?? 0;
        string Cell(string text) => "\"" + (text.Length>0 && "=+-@\t\r".Contains(text[0]) ? "'"+text : text).Replace("\"","\"\"") + "\"";
        foreach(var sample in s.Samples) foreach(var m in sample.Metrics)
            b.AppendLine(string.Join(',',Cell(sample.Utc.ToString("O")),(sample.MonotonicSeconds-start).ToString("F3",CultureInfo.InvariantCulture),Cell(m.Device),Cell(m.Name),Cell(m.Unit),m.Value?.ToString("G",CultureInfo.InvariantCulture) ?? "",Cell(m.State.ToString()),Cell(m.Source)));
        return b.ToString();
    }
    public static string Html(Session s)
    {
        var a=SessionAnalysis.Summarize(s); string E(string t)=>WebUtility.HtmlEncode(t);
        string Fmt(double? v,string u)=>v.HasValue?$"{v.Value:F1} {u}":"—";
        var b=new StringBuilder("<!doctype html><html lang=fr><meta charset=utf-8><meta name=viewport content='width=device-width'><title>Aegis · rapport</title><style>body{font:16px system-ui,-apple-system,sans-serif;background:#101511;color:#eef4e9;max-width:960px;margin:40px auto;padding:24px}h1,h2{color:#c1f68b}article{padding:20px;background:#19211b;border:1px solid #344936;border-radius:12px;margin:14px 0}.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(160px,1fr));gap:12px;margin:20px 0}.kpi{background:#19211b;border:1px solid #344936;border-radius:12px;padding:14px}.kpi b{display:block;font-size:24px;color:#c1f68b;margin-top:6px}.chart{background:#19211b;border:1px solid #344936;border-radius:12px;padding:16px;margin:20px 0}small{color:#a3b59f}</style>");
        b.Append($"<h1>Aegis · {E(s.Name)}</h1><p>{E(s.Started.ToLocalTime().ToString("g"))} · {a.SampleCount} échantillons · {a.DurationSeconds:F0} secondes</p><p>{E(s.Conditions)}</p>");
        b.Append($"<div class='grid'><div class='kpi'><small>CPU moyen</small><b>{Fmt(a.CpuAverage,"%")}</b></div><div class='kpi'><small>Pic CPU</small><b>{Fmt(a.CpuPeak,"%")}</b></div><div class='kpi'><small>Pic GPU</small><b>{Fmt(a.GpuPeak,"%")}</b></div><div class='kpi'><small>Pic RAM</small><b>{Fmt(a.MemoryPeak,"%")}</b></div><div class='kpi'><small>Temp. max</small><b>{Fmt(a.TemperaturePeak,"°C")}</b></div></div>");
        if(s.Samples.Count>=2)
        {
            double t0=s.Samples[0].MonotonicSeconds,span=Math.Max(1,s.Samples[^1].MonotonicSeconds-t0);
            string Poly(string id)
            {
                var pts=new StringBuilder();int step=Math.Max(1,s.Samples.Count/200);
                for(int i=0;i<s.Samples.Count;i+=step){var v=Metrics.Latest(s.Samples[i],id);if(!v.HasValue)continue;double x=Math.Clamp((s.Samples[i].MonotonicSeconds-t0)/span,0,1)*800;double y=(1-Math.Clamp(v.Value,0,100)/100)*140;pts.Append(FormattableString.Invariant($"{x:F1},{y:F1} "));}
                return pts.ToString().Trim();
            }
            b.Append("<div class='chart'><small>CPU (cyan) · RAM (violet) · Marqueurs (ambre)</small><svg viewBox='0 0 800 140' style='width:100%;height:140px;margin-top:8px'>");
            foreach(var m in s.Markers){double mx=Math.Clamp(m.Seconds/span,0,1)*800;b.Append(FormattableString.Invariant($"<line x1='{mx:F1}' y1='0' x2='{mx:F1}' y2='140' stroke='#ffb443' stroke-dasharray='4 3' stroke-width='1.5'/>"));}
            b.Append($"<polyline fill='none' stroke='#52daee' stroke-width='2' points='{Poly("cpu.load")}'/><polyline fill='none' stroke='#b59cff' stroke-width='2' points='{Poly("ram.load")}'/></svg></div>");
        }
        foreach(var f in a.Findings) b.Append($"<article><h2>{E(f.Title)}</h2><p>{E(f.Detail)}</p><small>À vérifier : {E(f.NextCheck)}</small></article>");
        if(s.Frames is {Stats:{} stats}capture)b.Append($"<h2>Présentations : {E(capture.Process)}</h2><p>FPS moyens {stats.AverageFps:F1} · 1% low {stats.OnePercentLowFps:F1} · p99 {stats.P99Milliseconds:F2} ms</p><p>{E(capture.Status)}</p><small>1% low : inverse de la durée moyenne du 1 % des présentations les plus lentes. Ce n’est pas une mesure de toutes les images effectivement affichées.</small>");
        b.Append("<h2>Marqueurs</h2>"); foreach(var m in s.Markers) b.Append($"<p>{m.Seconds:F1} s · {E(m.Label)}</p>");
        b.Append("<small>Analyse descriptive · généré localement par Aegis (zerionia.com/apps/aegis).</small></html>"); return b.ToString();
    }
}
