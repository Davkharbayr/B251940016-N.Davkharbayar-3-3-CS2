using CS2Hub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
namespace CS2Hub.Controllers;
[Authorize] public class HomeController(HubDb db):Controller {
 public async Task<IActionResult> Index()=>View(await db.Teams.OrderBy(t=>t.Ranking).Take(5).ToListAsync());
 public async Task<IActionResult> Teams(string? q)=>View(await db.Teams.Where(t=>q==null||t.Name.Contains(q)).OrderBy(t=>t.Ranking).Take(20).ToListAsync());
 public async Task<IActionResult> Team(int id){var team=await db.Teams.Include(t=>t.Players).SingleOrDefaultAsync(t=>t.Id==id); if(team==null)return NotFound(); ViewBag.Awards=await db.Achievements.Where(a=>a.TeamId==id).ToListAsync(); return View(team);}
 public async Task<IActionResult> Players(string? q)=>View(await db.Players.Include(p=>p.Team).Where(p=>q==null||p.Nickname.Contains(q)||p.Team.Name.Contains(q)).OrderBy(p=>p.Nickname).ToListAsync());
 public async Task<IActionResult> Player(int id){var p=await db.Players.Include(p=>p.Team).Include(p=>p.History).SingleOrDefaultAsync(p=>p.Id==id); if(p==null)return NotFound(); ViewBag.Awards=await db.Achievements.Where(a=>a.PlayerId==id).ToListAsync();return View(p);}
 public async Task<IActionResult> Awards()=>View(await db.Achievements.Include(a=>a.Team).Include(a=>a.Player).ToListAsync());
 public async Task<IActionResult> Compare(int? left,int? right){var players=await db.Players.Include(p=>p.Team).OrderBy(p=>p.Nickname).ToListAsync(); var m=new CompareView{Players=players}; if(left.HasValue||right.HasValue){m.Left=players.Find(p=>p.Id==left);m.Right=players.Find(p=>p.Id==right);if((left.HasValue&&m.Left==null)||(right.HasValue&&m.Right==null)||(left.HasValue&&right.HasValue&&left==right))m.Error="Хоёр өөр тоглогч сонгоно уу.";}return View(m);}
}
