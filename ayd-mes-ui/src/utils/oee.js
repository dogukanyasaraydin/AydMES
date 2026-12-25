// API ve mock verideki OEE değerini okur
export const oeeDegeri = (kayit) => Number(kayit?.genelOee ?? kayit?.oee ?? 0) || 0;

// Her makine için en güncel kaydı döndürür (geçmiş kayıtlar anlık ortalamayı bozmasın diye)
export const makineBasinaSonOee = (kayitlar) => {
  const sonlar = new Map();
  (Array.isArray(kayitlar) ? kayitlar : []).forEach(k => {
    const onceki = sonlar.get(k.makineKod);
    if (!onceki || (k.tarih || '') >= (onceki.tarih || '')) sonlar.set(k.makineKod, k);
  });
  return [...sonlar.values()].sort((a, b) => String(a.makineKod).localeCompare(String(b.makineKod)));
};
