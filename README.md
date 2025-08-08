# AvaloniaMacAVPlayer

**Минимальный пример видеоплеера для macOS на .NET 8 и Avalonia, использующий нативный AVPlayer через P/Invoke.**

## Возможности

- Проигрывание любого видеофайла/URL через нативный AVFoundation (`AVPlayerView`)
- Использование в приложениях Avalonia (Desktop)
- Без VLC, без кроссплатформенных зависимостей — только macOS

## Системные требования

- macOS 12+ (AVFoundation)
- .NET 8+
- Xcode (для сборки Objective-C модуля)

---

## Быстрый старт

```bash
git clone https://github.com/yourusername/AvaloniaMacAVPlayer.git
cd AvaloniaMacAVPlayer
dotnet restore
dotnet build -c Release
dotnet run -c Release
