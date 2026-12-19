using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Aegis.Domain;
namespace Aegis.Desktop;

/// <summary>Renders a 1200x630 shareable PNG summary card for a recorded session.</summary>
public static class SessionCardExporter
{
    public static void SavePng(Session session,string path,string theme="Forest",string language="fr")
    {
        byte[] bytes=RenderPng(session,theme,language);
        File.WriteAllBytes(path,bytes);
    }

    public static byte[] RenderPng(Session session,string theme="Forest",string language="fr")
    {
        const int width=1200,height=630;
        var summary=SessionAnalysis.Summarize(session);
        bool en=language=="en";
        var (bg,panel,border,text,muted,accent)=theme switch
        {
            "Light"=>(
                Color.FromRgb(242,244,239),Color.FromRgb(255,255,255),Color.FromRgb(205,215,200),
                Color.FromRgb(20,34,24),Color.FromRgb(82,100,84),Color.FromRgb(58,107,40)),
            "Midnight"=>(
                Color.FromRgb(12,16,26),Color.FromRgb(21,29,43),Color.FromRgb(43,61,85),
                Color.FromRgb(237,244,251),Color.FromRgb(155,173,202),Color.FromRgb(131,201,255)),
            _=>(
                Color.FromRgb(16,21,17),Color.FromRgb(25,33,27),Color.FromRgb(52,73,54),
                Color.FromRgb(238,244,233),Color.FromRgb(163,181,159),Color.FromRgb(193,246,139))
        };

        var bgBrush=new SolidColorBrush(bg);
        var panelBrush=new SolidColorBrush(panel);
        var borderPen=new Pen(new SolidColorBrush(border),1.5);
        var textBrush=new SolidColorBrush(text);
        var mutedBrush=new SolidColorBrush(muted);
        var accentBrush=new SolidColorBrush(accent);
        var typeface=new Typeface(new FontFamily("Segoe UI"),FontStyles.Normal,FontWeights.Normal,FontStretches.Normal);
        var boldface=new Typeface(new FontFamily("Segoe UI"),FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);

        FormattedText Text(string value,double size,Brush brush,bool bold=false,double maxWidth=1080)
        {
            var ft=new FormattedText(value,CultureInfo.CurrentCulture,FlowDirection.LeftToRight,bold?boldface:typeface,size,brush,1.0)
            {
                MaxTextWidth=maxWidth,
                MaxLineCount=1,
                Trimming=TextTrimming.CharacterEllipsis
            };
            return ft;
        }

        var visual=new DrawingVisual();
        using(var dc=visual.RenderOpen())
        {
            dc.DrawRectangle(bgBrush,null,new Rect(0,0,width,height));
            dc.DrawRoundedRectangle(panelBrush,borderPen,new Rect(28,28,width-56,height-56),18,18);

            // Header
            dc.DrawText(Text("Z / AEGIS",18,accentBrush,bold:true),new Point(64,56));
            dc.DrawText(Text(en?"SESSION SUMMARY · LOCAL TELEMETRY":"BILAN DE SESSION · MESURES LOCALES",12,mutedBrush,bold:true),new Point(176,61));
            string meta=$"{session.Started.ToLocalTime():g}  ·  {FormatDuration(summary.DurationSeconds)}  ·  {summary.SampleCount} {(en?"samples":"échantillons")}";
            var metaFt=Text(meta,13,mutedBrush,false,520);
            dc.DrawText(metaFt,new Point(width-64-metaFt.Width,60));

            // Title & Conditions
            dc.DrawText(Text(session.Name,36,textBrush,bold:true,1060),new Point(64,96));
            string subtitle=!string.IsNullOrWhiteSpace(session.Conditions)
                ?session.Conditions
                :(session.Frames?.Stats is not null?(en?"Hardware sensors + PresentMon frame pacing":"Capteurs matériels + cadence PresentMon"):(en?"Hardware sensors only":"Capteurs matériels uniquement"));
            dc.DrawText(Text(subtitle,15,mutedBrush,false,1060),new Point(64,148));

            // KPI Cards
            var cards=new List<(string Label,string Value,string Sub,bool Highlight)>();
            if(session.Frames?.Stats is {} fs)
            {
                cards.Add((en?"AVG FPS":"FPS MOY.",$"{fs.AverageFps:F1}",$"p99 {fs.P99Milliseconds:F1} ms",true));
                cards.Add(("1% LOW",$"{fs.OnePercentLowFps:F1}",$"{fs.Frames} frames",true));
                cards.Add((en?"CPU PEAK":"PIC CPU",Fmt(summary.CpuPeak,"%"),(en?"Avg ":"Moy. ")+Fmt(summary.CpuAverage,"%"),false));
                cards.Add((en?"GPU PEAK":"PIC GPU",Fmt(summary.GpuPeak,"%"),(en?"RAM ":"RAM ")+Fmt(summary.MemoryPeak,"%"),false));
                cards.Add((en?"MAX TEMP":"TEMP. MAX",Fmt(summary.TemperaturePeak,"°C"),$"{session.Markers.Count} {(en?"markers":"marqueurs")}",false));
            }
            else
            {
                cards.Add((en?"CPU AVG":"CPU MOY.",Fmt(summary.CpuAverage,"%"),en?"Overall load":"Charge moyenne",true));
                cards.Add((en?"CPU PEAK":"PIC CPU",Fmt(summary.CpuPeak,"%"),en?"Maximum sample":"Pic observé",false));
                cards.Add((en?"GPU PEAK":"PIC GPU",Fmt(summary.GpuPeak,"%"),en?"Core load":"Charge cœur",false));
                cards.Add((en?"RAM PEAK":"PIC RAM",Fmt(summary.MemoryPeak,"%"),en?"Physical memory":"Mémoire physique",false));
                cards.Add((en?"MAX TEMP":"TEMP. MAX",Fmt(summary.TemperaturePeak,"°C"),$"{session.Markers.Count} {(en?"markers":"marqueurs")}",false));
            }

            double cardGap=16,startX=64,cardY=192,cardH=118;
            double cardW=(width-128-cardGap*(cards.Count-1))/cards.Count;
            for(int i=0;i<cards.Count;i++)
            {
                var c=cards[i];
                double x=startX+i*(cardW+cardGap);
                dc.DrawRoundedRectangle(bgBrush,borderPen,new Rect(x,cardY,cardW,cardH),12,12);
                dc.DrawText(Text(c.Label,11,mutedBrush,bold:true,cardW-24),new Point(x+16,cardY+14));
                dc.DrawText(Text(c.Value,30,c.Highlight?accentBrush:textBrush,bold:true,cardW-24),new Point(x+16,cardY+38));
                dc.DrawText(Text(c.Sub,12,mutedBrush,false,cardW-24),new Point(x+16,cardY+84));
            }

            // Timeline Chart Box
            var chartRect=new Rect(64,334,width-128,196);
            dc.DrawRoundedRectangle(bgBrush,borderPen,chartRect,12,12);
            dc.DrawText(Text(en?"SESSION TIMELINE (0–100%)":"ÉVOLUTION DE LA SESSION (0–100 %)",11,mutedBrush,bold:true,500),new Point(chartRect.Left+18,chartRect.Top+14));
            var legend=Text(en?"CPU — cyan   /   RAM — violet   /   Markers — amber":"CPU — cyan   /   RAM — violet   /   Marqueurs — ambre",11,mutedBrush,false,500);
            dc.DrawText(legend,new Point(chartRect.Right-18-legend.Width,chartRect.Top+14));

            var plot=new Rect(chartRect.Left+20,chartRect.Top+44,chartRect.Width-40,chartRect.Height-62);
            var gridPen=new Pen(new SolidColorBrush(Color.FromArgb(90,border.R,border.G,border.B)),1);
            for(int g=0;g<=4;g++)
            {
                double gy=plot.Top+plot.Height*g/4.0;
                dc.DrawLine(gridPen,new Point(plot.Left,gy),new Point(plot.Right,gy));
            }

            if(session.Samples.Count>=2)
            {
                double t0=session.Samples[0].MonotonicSeconds;
                double span=Math.Max(1,session.Samples[^1].MonotonicSeconds-t0);
                var markerPen=new Pen(new SolidColorBrush(Color.FromRgb(255,180,67)),1.5){DashStyle=DashStyles.Dash};
                foreach(var marker in session.Markers)
                {
                    double mx=plot.Left+Math.Clamp(marker.Seconds/span,0,1)*plot.Width;
                    dc.DrawLine(markerPen,new Point(mx,plot.Top),new Point(mx,plot.Bottom));
                }

                void DrawSeries(string metricId,Color lineColor)
                {
                    var pen=new Pen(new SolidColorBrush(lineColor),2.2);
                    Point? prev=null;
                    int step=Math.Max(1,session.Samples.Count/240);
                    for(int i=0;i<session.Samples.Count;i+=step)
                    {
                        var sample=session.Samples[i];
                        var v=Metrics.Latest(sample,metricId);
                        if(!v.HasValue){prev=null;continue;}
                        double px=plot.Left+Math.Clamp((sample.MonotonicSeconds-t0)/span,0,1)*plot.Width;
                        double py=plot.Top+(1-Math.Clamp(v.Value,0,100)/100.0)*plot.Height;
                        var pt=new Point(px,py);
                        if(prev.HasValue)dc.DrawLine(pen,prev.Value,pt);
                        prev=pt;
                    }
                }
                DrawSeries("cpu.load",Color.FromRgb(82,218,238));
                DrawSeries("ram.load",Color.FromRgb(181,156,255));
            }

            // Footer
            dc.DrawText(Text(en?"Measured locally with Aegis · Free & Open Source (MIT) · No account, no ads":"Mesuré localement avec Aegis · Gratuit & Open Source (MIT) · Sans compte ni pub",13,mutedBrush,false,760),new Point(64,552));
            var urlFt=Text("zerionia.com/apps/aegis",14,accentBrush,bold:true,320);
            dc.DrawText(urlFt,new Point(width-64-urlFt.Width,551));
        }

        var bitmap=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var encoder=new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var ms=new MemoryStream();
        encoder.Save(ms);
        return ms.ToArray();
    }

    private static string Fmt(double? value,string unit)=>value.HasValue?$"{value.Value:F1} {unit}":"—";
    private static string FormatDuration(double seconds)
    {
        var ts=TimeSpan.FromSeconds(Math.Max(0,seconds));
        return ts.TotalHours>=1?ts.ToString(@"hh\:mm\:ss",CultureInfo.InvariantCulture):ts.ToString(@"mm\:ss",CultureInfo.InvariantCulture);
    }
}
