# Đội Lạc Hồng / Lac Hong Squad

Game bắn súng đi màn 2D, màn hình ngang, chơi bằng **một ngón tay**. Làm bằng Unity 6.3 LTS cho Android.
Chữ trong game có tiếng Việt và tiếng Anh, đổi trong phần Cài đặt; lần đầu mở, game theo ngôn ngữ của máy.

*A 2D side-scrolling run and gun for Android, played with one finger. Vietnamese and English.*

| Thao tác | Kết quả |
| --- | --- |
| Chạm | Nhảy; chạm lần nữa khi đang trên không để nhảy đôi |
| Giữ | Dừng lại và núp |
| Không làm gì | Tí tự chạy, tự ngắm, bắn, chém, ném lựu đạn và dùng Nỏ Thần |

Bản 0.1.0 có 4 màn (Cổng làng, Đồng lúa chín, Lũy tre, Trâu máy xung trận), 8 vũ khí, 8 trang bị và 3 nâng cấp.

## Mở bằng Unity

1. Cài Unity **6000.3.28f1** kèm *Android Build Support* trong Unity Hub.
2. Mở thư mục này. Cảnh `Assets/Scenes/Main.unity` tự tạo ở lần mở đầu; bấm Play để chơi bằng chuột.
3. Menu **Đội Lạc Hồng > Build APK** tạo file trong `Build/Android/`.

## Build APK tự động

Workflow `Test and build` chạy sau mỗi lần merge vào `main`. Nó cần ba secret trong
*Settings > Secrets and variables > Actions*: `UNITY_LICENSE` (nội dung file `Unity_lic.ulf` của giấy phép
Personal miễn phí), `UNITY_EMAIL`, `UNITY_PASSWORD`. Có APK trong mục *Artifacts* của lần chạy.
Trên máy Linux có docker, `Tools/build_apk.sh` làm đúng việc đó. APK thử được ký bằng khóa debug.

## APK chơi thử không cần Unity

`Tools/preview-apk/build.sh` dựng một APK tạm bằng .NET cho Android, dùng cùng `Assets/Scripts/Core`, hình và âm thanh.
Bản này chỉ để chơi thử khi chưa có giấy phép Unity, và cài song song được với bản chính.

## Cấu trúc

| Đường dẫn | Nội dung |
| --- | --- |
| `Assets/Scripts/Core` | Toàn bộ luật chơi, màn chơi, giao diện và chữ. C# thuần, không dùng Unity |
| `Assets/Scripts/Unity` | Phần nối với Unity: vẽ, âm thanh, chạm, lưu |
| `Assets/Editor/Builder.cs` | Cài đặt dự án và lệnh build |
| `Tools/headless` | Chơi thử tự động và chụp hình màn hình, không cần Unity |
| `Tools/preview-apk` | APK chơi thử không cần Unity |
| `Tools/art` | Code vẽ mọi hình ảnh và tạo mọi âm thanh |

Chỉnh cân bằng ở `Defs.cs`, chỉnh màn ở `Levels.cs`, chỉnh chữ ở `Loc.cs`.

```
dotnet run -c Release --project Tools/headless -- test          # kiểm tra và chơi thử cả 4 màn
dotnet run -c Release --project Tools/headless -- shots /tmp/s  # rồi: python3 Tools/headless/render.py /tmp/s
pip install -r Tools/art/requirements.txt
python3 Tools/art/build_assets.py && python3 Tools/art/build_audio.py
```

Font Baloo 2 và Paytone One dùng giấy phép SIL Open Font License 1.1.
