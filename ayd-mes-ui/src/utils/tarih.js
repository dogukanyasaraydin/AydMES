// Yerel saate göre yyyy-MM-dd. (toISOString UTC döndürür; Türkiye'de 00:00-03:00 arası bir önceki günü verirdi.)
export const yerelTarih = (d = new Date()) =>
  `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;

// Kaydın tarihi seçili aralıkta mı? Filtre boşsa her kayıt, filtre doluyken yalnızca tarihi uyan kayıtlar geçer.
export const tarihAraliginda = (kayit, filtre) => {
  if (!filtre?.baslangic && !filtre?.bitis) return true;
  const ham = kayit.tarih || kayit.Tarih;
  if (!ham) return false;
  const gun = /^\d{4}-\d{2}-\d{2}$/.test(ham) ? ham : yerelTarih(new Date(ham));
  if (filtre.baslangic && gun < filtre.baslangic) return false;
  if (filtre.bitis && gun > filtre.bitis) return false;
  return true;
};
