using Jam.Cassettes2D;
using Page = Jam.Cassettes2D.CassetteTutorialSO.Page;
using Row = Jam.Cassettes2D.CassetteTutorialSO.Row;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Kaset tutorial metinleri (editor builder: metin burada yazılır, asset'e aktarılır). Tuşlar Controls_2D_UI'dan;
    /// K4 Controls_3D (WASD + fare); K3 şu an C3DebugMover tuşlarıyla (Sarp'ın test hareketi) — tuşlar değişirse burayı güncelle ve menüyü yeniden çalıştır.
    /// </summary>
    internal static class TutorialContent
    {
        public const string NextHint = "Devam  ►   Space / Enter";
        public const string StartHint = "Başla  ►   Space / Enter";
        public const string PageFormat = "{0} / {1}";

        private static Row R(string text, params string[] keys) => new Row { keys = keys, text = text };
        private static Page P(string title, params Row[] rows) => new Page { title = title, rows = rows };

        public const string K1Header = "KASET 1  -  NASIL OYNANIR";
        public static Page[] K1() => new[]
        {
            P("Hareket",
                R("Sağa sola yürü (ok tuşları da olur).", "A", "D"),
                R("Zıpla (yukarı ok da olur).", "W"),
                R("Odaları geç, en sondaki potaya basket at.")),
            P("Top ve Zaman",
                R("Basılı tut: nişan al (fareyle yön ve güç). Bırak: topu at.", "Space", "Sol tık"),
                R("Son attığın topu havada dondur. Donmuş topun üstüne basıp yükselebilirsin.", "Q"),
                R("Donmuş top varken tekrar bas: topları çöz.", "Q"),
                R("Yerdeki topun üstüne yürüyünce geri alırsın.")),
            P("Rakipler",
                R("Rakiplere değersen odanın başına dönersin."),
                R("Üstlerine zıplarsan sersemlerler, içlerinden geçebilirsin.", "W"),
                R("Savunmacı önden gelen topu bloklar: üstten ya da arkadan at."),
                R("Son odada 24 saniyen var: süre bitmeden basket at!")),
        };

        public const string K2Header = "KASET 2  -  SANAT ATÖLYESİ";
        public static Page[] K2() => new[]
        {
            P("Görev",
                R("Gelen fişteki resmi katman katman, alttan üste bas."),
                R("Fiş 5 saniye sonra kaybolur: resmi aklında tut!"),
                R("5 resim var: Kolay, Orta, Zor. Hepsini bitirince kaset biter.")),
            P("Tuşlar",
                R("Renk seç.", "1 - 7"),
                R("Kalıp seç (Q W E R T Y U I).", "Q - I"),
                R("Seçtiğin renk ve kalıbı kağıda bas.", "Space"),
                R("Biten resmi teslim et.", "Enter"),
                R("Kağıdı temizle, baştan başla.", "Backspace")),
            P("Dikkat",
                R("Yanlış baskı 2 saniye götürür, fiş bir anlığına görünür."),
                R("Süre biterse aynı resim baştan başlar."),
                R("Eksik resim teslim edilmez.")),
        };

        public const string K3Header = "KASET 3  -  NASIL OYNANIR";
        public static Page[] K3() => new[]
        {
            P("Hareket",
                R("Sağa sola yürü (ok tuşları da olur).", "A", "D"),
                R("Zıpla.", "Space", "W"),
                R("Taş blokları yürüyerek it, üstlerine çıkıp yükseğe ulaş.")),
            P("Çağ ve Kazma",
                R("Çağ değiştir: Antik çağ ile Yıkık çağ arasında geç.", "Q"),
                R("Kazmayla önündeki duvara vur. Antik çağda 3, Yıkık çağda 1 vuruşta kırılır.", "E", "Sol tık"),
                R("Aşağı kaz.", "S + E")),
            P("Fosiller ve Tehlikeler",
                R("Duvarların içinde gizli fosiller var. Hepsini bulunca sunak kapısı açılır."),
                R("Antik çağda dikenler ve ok atan muhafızlar tehlikeli; Yıkık çağda zararsızlar."),
                R("Bir şeyin içine düşecek şekilde çağ değiştiremezsin.")),
        };

        public const string K4Header = "KASET 4  -  NASIL OYNANIR";
        public static Page[] K4() => new[]
        {
            P("Hareket",
                R("Yürü.", "W", "A", "S", "D"),
                R("Etrafına bak.", "Fare"),
                R("Bahçede onu bul ve ona sarıl: üstüne yürümen yeterli.")),
            P("Eski Ben",
                R("Her 6 saniyede bir, son 6 saniyelik yürüyüşün bir gölgeye dönüşür ve aynı yolu tekrar tekrar yürür."),
                R("En fazla 4 gölge olur; yenisi gelince en eskisi kaybolur."),
                R("Gölgene değersen eski hâline yakalanırsın ve kaset baştan başlar.")),
            P("Hedef",
                R("10 kez sarıl, kaset biter."),
                R("Her sarılmadan sonra bahçede başka bir yere geçer."),
                R("Sol üstte: sarılma sayısı, gölge sayısı, yeni gölgeye kalan süre.")),
        };
    }
}
