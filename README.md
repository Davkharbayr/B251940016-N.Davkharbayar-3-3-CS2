# CS2 HUB — ажиллуулах заавар

## 1. Шаардлага
Windows, Visual Studio 2022 (ASP.NET and web development workload, .NET 8 SDK), SQL Server LocalDB эсвэл SQL Server Express/Developer, NuGet package татах интернет. SSMS нь заавал биш, хүснэгт харахад хэрэгтэй.

## 2. Ажиллуулах
1. ZIP файлыг Extract All хийнэ.
2. CS2Hub.sln дээр дарж Visual Studio дээр нээнэ.
3. appsettings.json дахь DefaultConnection нь LocalDB-д зориулсан. SSMS-ийн Server name нь .\\SQLEXPRESS бол JSON дотор Server=.\\SQLEXPRESS гэж (хоёр backslash) бичнэ. Өөрийн серверийн нэрээр солино. Windows Authentication ашиглана.
4. Build > Restore NuGet Packages, дараа нь Build Solution (Ctrl+Shift+B).
5. Ctrl+F5. Эхний ажиллуулалтаар EF Core EnsureCreated() нь CS2HubDB болон 5 хүснэгтийг үүсгэж, Seed.Load() мэдээлэл оруулна. Урьдчилж хоосон/өөр бүтэцтэй ижил нэрийн database үүсгэхгүй. Өмнөх database байвал устгахын оронд шинэ database нэр сонгоно.
6. http://localhost:5090 дээр Register дарна. Жишээ: player123@gmail.com, шинэ 6-аас дээш тэмдэгттэй нууц үг. Жинхэнэ Google нууц үг биш. Дараа нь Login.
7. Compare хэсэгт donk болон ZywOo сонго. Баг, улсын мэдээлэл, Rating 3.0, Headshot % харагдана. K/D оруулаагүй тул зураас гарна.
8. SSMS-ээр холбогдож Data/CheckDatabase.sql ажиллуулан хүснэгт, мөрийн тоог шалгана.

## 3. Таван хүснэгт
Users (Email unique, PasswordHash), Teams (Ranking unique), Players (TeamId FK), Achievements (TeamId FK, optional PlayerId FK), PlayerHistory (PlayerId FK). Cookie login, ASP.NET password hasher ашигласан; Identity-ийн нэмэлт хүснэгт үүсэхгүй. Gmail зөвхөн формат шалгана; эзэмшлийг баталгаажуулахгүй. Нийтийн сайт биш, локал сургалтын хувилбар.

## 4. Өгөгдөл ба хязгаар
HLTV 2025-12-15 архив: https://www.hltv.org/ranking/teams/2025/december/15 — 20 баг, 97 нэр (The MongolZ 4, paiN 3 гэж архивт гарсан). Одоогийн чансаа биш. Тоглогчийн бүрэн намтар, зураг, шагналын мөнгө, бүх тоглогчийн статистик оруулаагүй; баталгаагүй утгыг хоосон үлдээсэн. Тоглогчийн түүх нь архивын нэг бичлэгээс эхэлнэ. Зураг оронд нэрийн эхний үсэг харуулна. 6 амжилтын жишээ эх сурвалжтай. Админ хэсэг байхгүй; SSMS-ээр мэдээлэл шинэчилнэ.

Харьцуулах статистик: https://www.hltv.org/stats/players/compare/21167/donk/11893/zywoo?p1MapFilter=allMaps&p1MatchFilter=BigEvents&p1TimeFilter=2025&p2MapFilter=allMaps&p2MatchFilter=BigEvents&p2TimeFilter=2025 — 2025 Big events, all maps; энэ нь бүтэн жилийн статистик учраас чансааны архивын өдрөөс ялгаатай.

## 5. Туршилтын жагсаалт (өөрийн компьютер дээр)
- Буруу домэйн, хоосон нэр, 6-аас богино нууц үг: бүртгүүлэхгүй.
- Зөв форматтай Gmail: бүртгүүлнэ. Давхар имэйл: татгалзана. SQL-д нууц үг хэш хэлбэртэй.
- Буруу нууц үг: нэвтрэхгүй. Зөв нууц үг: нэвтэрнэ. Гарахад хамгаалалттай хуудсыг нээхэд Login руу шилжинэ.
- 20 баг, 97 тоглогч; хайлтаар The MongolZ, donk олдоно.
- Багийн дэлгэрэнгүй, тоглогчийн дэлгэрэнгүй, шагнал ажиллана.
- Compare: donk vs ZywOo; ижил тоглогч сонгоход алдаа; дутуу статистикт — харуулна.
- SSMS CheckDatabase.sql: 5 хүснэгт. Вебийг дахин асаахад өгөгдөл давхардахгүй.

Бэлтгэсэн орчинд .NET SDK болон SQL Server байхгүй байсан тул compile, database connection, browser runtime туршилт хийгдээгүй. Энд файлын бүтэц, JSON/XML болон seed өгөгдлийг статик байдлаар шалгасан.
