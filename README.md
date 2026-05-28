# Autonomous Ground Station (Otonom Yer İstasyonu)

Endüstriyel otonom sistemler (İHA ve Otonom Araçlar) için geliştirilmiş, gerçek zamanlı veri takibi ve kontrol sağlayan merkezi yer istasyonu arayüzü.

## ⚙️ Sistem Mimarisi ve Teknolojiler
* **Edge Computing (Sınır Bilişim):** Raspberry Pi 5 üzerinde çalışan, Python tabanlı otonom karar motoru, görüntü işleme ve donanım kontrol algoritmaları.
* **Yer İstasyonu (GCS):** C# / Windows Forms ile geliştirilmiş, düşük gecikmeli veri izleme ve manuel kontrol arayüzü.
* **Haberleşme:** Donanım (Python) ve Arayüz (C#) arasında TCP/IP protokolü üzerinden sağlanan, Nagle algoritması optimize edilmiş asenkron veri akışı.
* **Görüntü İşleme:** 1MB Buffer kapasitesiyle, senkron kaybı yaşatmadan Base64 üzerinden aktarılan çift kamera (Stereo Vision) canlı görüntü akışı.

## 🚀 Temel Özellikler
* **Sensör Füzyonu:** Donanımdan alınan anlık veriler ile stereo kameradan elde edilen 3 boyutlu derinlik algılama verilerinin Python tarafında birleştirilerek anlamlı telemetriye dönüştürülmesi.
* **Gerçek Zamanlı Telemetri:** Pitch, Roll, Yaw, irtifa ve hız verilerinin arayüz üzerinden anlık takibi.
* **Otonom Karar Motoru:** Raspberry Pi'den gelen yapay zeka kararlarının (İleri, Dur, Sola Kır vb.) arayüze aktarılması ve istendiğinde sisteme manuel müdahale imkanı.
* **Endüstriyel Kalibrasyon:** Hassas sistem ayarları, haberleşme logları ve donanım optimizasyonları için arayüze entegre kalibrasyon modülü.

---
*Bu proje; düşük maliyetli otonom sistemlerde stereo kamera tabanlı derinlik algılama, sensör füzyonu ve donanım-yazılım haberleşmesi üzerine geliştirilmiş bir Ar-Ge çalışmasıdır.*
