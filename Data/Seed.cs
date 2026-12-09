using CS2Hub.Models;
namespace CS2Hub.Data;
public static class Seed {
 public static void Load(HubDb db){
 if(db.Teams.Any())return;
 var rows=new (string Name,int Points,string Region,string Roster)[]{
 ("Vitality",954,"Europe","apEX,ropz,ZywOo,flameZ,mezii"),
 ("FURIA",805,"Americas","FalleN,yuurih,YEKINDAR,KSCERATO,molodoy"),
 ("Falcons",585,"Europe","NiKo,TeSeS,m0NESY,kyxsan,kyousuke"),
 ("MOUZ",479,"Europe","Brollan,torzsi,Spinx,Jimpphat,xertioN"),
 ("Spirit",439,"Europe","chopper,sh1ro,tN1R,donk,zweih"),
 ("FaZe",378,"Europe","karrigan,frozen,Twistzz,broky,jcobbb"),
 ("The MongolZ",354,"Mongolia","bLitz,Techno,mzinho,910"),
 ("Natus Vincere",346,"Europe","Aleksib,iM,b1t,w0nderful,makazze"),
 ("Aurora",209,"Europe","MAJ3R,XANTARES,woxic,Wicadia,jottAAA"),
 ("G2",202,"Europe","huNter-,malbsMd,SunPayus,HeavyGod,MATYS"),
 ("Astralis",182,"Europe","device,Magisk,HooXi,jabbi,Staehr"),
 ("B8",153,"Europe","headtr1ck,alex666,npl,kensizor,esenthial"),
 ("3DMAX",153,"Europe","bodyy,Maka,Lucky,Ex3rcice,Graviti"),
 ("paiN",135,"Americas","biguzera,nqz,snow"),
 ("Liquid",130,"International","NAF,EliGE,NertZ,siuhy,ultimate"),
 ("Passion UA",126,"International","JT,hallzerk,Grim,Kvem,nicx"),
 ("Legacy",116,"Americas","dumau,latto,n1ssim,lux,saadzin"),
 ("PARIVISION",85,"Europe","Jame,BELCHONOKK,AW,xiELO,nota"),
 ("HEROIC",84,"Europe","xfl0ud,nilo,Chr1zN,yxngstxr,Alkaren"),
 ("SAW",78,"Europe","MUTiRiS,story,Ag1l,aragornN,krazy")};
 var teams=new List<Team>();
 for(int i=0;i<rows.Length;i++){var r=rows[i];var t=new Team{Name=r.Name,Points=r.Points,Ranking=i+1,Region=r.Region,History="2025-12-15-ны HLTV архивт #"+(i+1)+" байрт бүртгэгдсэн. Дэлгэрэнгүй түүхийг нэмж болно."}; foreach(var nick in r.Roster.Split(',')){var p=new Player{Nickname=nick};p.History.Add(new PlayerHistory{Period="2025-12-15",Description=r.Name+" багийн HLTV архивын бүрэлдэхүүнд бүртгэгдсэн."});if(nick=="donk"||nick=="ZywOo"){bool d=nick=="donk";p.FullName=d?"Danil Kryshkovets":"Mathieu Herbaut";p.Country=d?"Russia":"France";p.Role=d?"Rifler":"AWP";p.Rating=d?1.43m:1.34m;p.Headshot=d?61.1m:43.5m;p.StatsPeriod="2025 / Big events / All maps / Rating 3.0";} t.Players.Add(p);}teams.Add(t);}
 db.Teams.AddRange(teams);
 void Award(string team,string title,string placement,string url,string? nick=null){var t=teams.Single(x=>x.Name==team);db.Achievements.Add(new Achievement{Team=t,Player=nick==null?null:t.Players.Single(x=>x.Nickname==nick),Title=title,Placement=placement,SourceUrl=url});}
 Award("Vitality","StarLadder Budapest Major 2025","1-р байр","https://www.hltv.org/news/43457/vitality-reclaim-no-1-on-hltv-after-major-victory");
 Award("Spirit","Perfect World Shanghai Major 2024","1-р байр","https://www.hltv.org/news/40565/spirit-defeat-faze-2-1-to-win-shanghai-major");
 Award("The MongolZ","Esports World Cup 2025","1-р байр","https://www.hltv.org/news/42531/the-mongolz-sweep-aurora-to-claim-ewc-2025");
 Award("Aurora","Esports World Cup 2025","2-р байр","https://www.hltv.org/news/42531/the-mongolz-sweep-aurora-to-claim-ewc-2025");
 Award("Vitality","HLTV Top 20 players 2025","1-р байр","https://www.hltv.org/news/43610/top-20-players-of-2025-zywoo-1","ZywOo");
 Award("Spirit","HLTV Top 20 players 2025","2-р байр","https://www.hltv.org/news/43609/top-20-players-of-2025-donk-2","donk");
 db.SaveChanges();
 }
}
