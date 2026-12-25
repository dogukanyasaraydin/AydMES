using System.Collections.Concurrent;

namespace AydMES.Api.Security
{
    /// <summary>
    /// Kaba kuvvet (brute-force) koruması: aynı IP'den dakikada en fazla 5 HATALI giriş denemesine izin verir.
    /// Hak, şifre doğrulanmadan önce ayrılır (eşzamanlı isteklerle sınır aşılamaz) ve giriş başarılıysa geri verilir;
    /// böylece doğru şifreyle yapılan girişler sınıra takılmaz.
    /// </summary>
    public class GirisSinirlayici
    {
        private const int EnFazlaHata = 5;
        private const int TemizlikEsigi = 1000;
        private static readonly TimeSpan Pencere = TimeSpan.FromMinutes(1);

        private sealed record Durum(int Sayi, DateTime Baslangic);

        private readonly ConcurrentDictionary<string, Durum> _denemeler = new();

        /// <summary>Bir deneme hakkı ayırır. Sınır dolmuşsa false döner.</summary>
        public bool DenemeAyir(string ip)
        {
            var simdi = DateTime.UtcNow;
            if (_denemeler.Count > TemizlikEsigi)
            {
                foreach (var kayit in _denemeler.Where(k => simdi - k.Value.Baslangic >= Pencere))
                    _denemeler.TryRemove(kayit);
            }

            var yeni = _denemeler.AddOrUpdate(ip,
                _ => new Durum(1, simdi),
                (_, d) => simdi - d.Baslangic >= Pencere
                    ? new Durum(1, simdi)
                    : d with { Sayi = Math.Min(d.Sayi + 1, EnFazlaHata + 1) });
            return yeni.Sayi <= EnFazlaHata;
        }

        /// <summary>Başarılı girişte ayrılan hakkı geri verir.</summary>
        public void HakkiGeriVer(string ip)
        {
            while (_denemeler.TryGetValue(ip, out var d) && d.Sayi > 0)
            {
                if (_denemeler.TryUpdate(ip, d with { Sayi = d.Sayi - 1 }, d)) return;
            }
        }
    }
}
