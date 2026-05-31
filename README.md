# 🪙 Yazı-Tura Simülasyonu (Heads or Tails Simulator)

Bu proje, C# (.NET) programlama dili kullanılarak geliştirilmiş, rastgelelik algoritmalarını ve temel olasılık hesaplamalarını temel alan dinamik bir **Yazı-Tura Simülasyonu** uygulamasıdır. 

Proje; döngü yapıları, rastgele sayı üretimi (`Random`), kullanıcı etkileşimi ve istatistiksel veri tutma mantığını pratik etmek amacıyla kurgulanmıştır.

---

## 🚀 Öne Çıkan Özellikler

* **🎲 Tekli Atış Modu:** Kullanıcının manuel olarak tek bir madeni para fırlatıp anlık sonucu (Yazı veya Tura) görsel/metinsel olarak görmesini sağlar.
* **📊 Çoklu Simülasyon Modu:** Kullanıcıdan alınan girdi miktarına göre (Örn: 1000, 10.000 veya 1.000.000 kez) arka arkaya otomatik atış gerçekleştirir.
* **📈 Gelişmiş İstatistik Paneli:** * Toplam fırlatma sayısı.
    * Kaç kez Yazı, kaç kez Tura geldiği.
    * Elde edilen sonuçların matematiksel yüzde oranları (%50 olasılık yakınsamasının gözlemlenmesi).
* **🧹 Geçmişi Sıfırlama:** Mevcut skorları ve simülasyon istatistiklerini temizleyerek yeni bir teste başlama imkanı.

---

## 🛠 Kullanılan Teknolojiler

* **Programlama Dili:** C# (.NET)
* **Geliştirme Ortamı:** Microsoft Visual Studio / JetBrains Rider
* **Temel Kavramlar:** `System.Random` sınıfı, `Console` girdi/çıktı yönetimi, koşullu ifadeler (`if-else`) ve performanslı döngü (`for`) mimarileri.

---

## 📂 Proje Yapısı

```text
├── yazi_tura.slnx         # Yeni nesle uyumlu Visual Studio XML Çözüm dosyası
└── yazi_tura/
    ├── yazi_tura.csproj   # C# Proje konfigürasyon dosyası
    └── Program.cs         # Simülasyon ve olasılık algoritmalarının bulunduğu ana kod dosyası
