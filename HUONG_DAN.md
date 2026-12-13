# Ninja • Curse of the Forgotten Temple

Dự án Unity 6000.6.5f1, URP 2D, Windows x64. Dùng thư mục có Assets, Packages và ProjectSettings khi mở trong Unity Hub.

## Cách chơi

Chạy **Build/Windows/NinjaTemple.exe** cùng các tệp nằm cạnh nó, hoặc mở **Assets/Scenes/MainMenu.unity** rồi nhấn Play. Menu nhận chuột, phím mũi tên và Enter. Trong Unity, bấm vào cửa sổ Game để nhận phím.

| Phím | Thao tác |
|---|---|
| WASD hoặc mũi tên | Di chuyển, chọn hướng nhìn |
| Space | Chém theo hướng đang nhìn. Có thể giữ phím để đánh tiếp sau hồi chiêu |
| E | Tương tác với đối tượng gần nhất, tiếp lời thoại |
| I | Mở hoặc đóng túi đồ |
| Q | Dùng một bình thuốc để hồi tối đa 2 máu |
| Esc | Tạm dừng, tiếp tục hoặc quay lại từ hướng dẫn |
| R | Thử lại khi đã thua |

## Hành trình

1. **Làng Trúc**. Đi lên gặp trưởng làng. Đọc hết lời thoại để nhận kiếm. Nhặt bình thuốc phía đông, đi qua cổng bắc.
2. **Rừng Sương**. Nhặt chìa khóa phía tây và linh thạch phía đông. Mở cổng bắc để sang tàn tích. Một đòn kiếm gây 1 sát thương với hồi chiêu 0,45 giây. Sau khi trúng đòn, ninja có 0,8 giây miễn sát thương.
3. **Tàn tích**. Đọc bia đá. Bật công tắc giữa, trái, phải (2 → 1 → 3). Né bẫy, qua cửa lấy viên thứ hai. Hạ Quỷ Một Mắt và nhặt viên thứ ba ở nơi nó ngã xuống.
4. **Đền cổ**. Nhặt thuốc trước khi vào đấu trường. Rời vùng đỏ trước khi Huyết Võ Sĩ ra đòn và áp sát trong thời gian boss nghỉ. Từ 8/16 máu, boss đánh nhanh hơn và có thêm vùng sát thương. Sau khi thắng, nhấn E ở bệ đá phía bắc.

Trò chơi lưu tự động **ở đầu khu vực**. Chọn Tiếp tục để tải lại điểm này. Chọn Chơi mới sẽ thay điểm lưu. Vị trí trên Windows là `%USERPROFILE%\AppData\LocalLow\DefaultCompany\NINJA_CURSE_OF_THE_FORGOTTEN_TEMPLE\temple-checkpoint-v1.json`.

## Cấu trúc dự án

- **Assets/Scenes** chứa MainMenu, Village, Forest, Ruins và Temple theo thứ tự build. SampleScene là bản mẫu ban đầu, nằm ngoài danh sách build.
- **Assets/Scripts** chứa quản lý phiên, giao diện tiếng Việt, nhiệm vụ, checkpoint, tương tác và camera. Canvas sinh các thành phần giao diện lúc chạy.
- **Assets/Combat** chứa prefab, Animator Controller, clip, AI và các thông số chiến đấu. Các layer 8, 9, 10 lần lượt được dùng cho vật cản, địch và ninja.
- **Assets/WorldArt** chứa atlas 16 pixel mỗi ô và các Tile. Để sửa bố cục, chỉnh Tilemap trực tiếp trong từng scene.
- **Assets/AudioSystem**, **Assets/TempleArt** chứa phần phát âm thanh và tài nguyên giao diện.
- **Assets/Editor** chứa các công cụ dựng scene và đóng gói. Dùng **Temple → Build Windows x64** để xuất bản. Lệnh **Rebuild all five scenes** ghi lại cả năm scene từ mã nguồn và SampleScene. Hãy sao lưu các chỉnh sửa thủ công trước khi dùng.

Đồ họa nhân vật, địa hình, vật phẩm, nhạc và hiệu ứng sử dụng **Ninja Adventure** của Pixel-boy và AAA, theo tệp LICENSE.txt đi cùng bộ asset. Nền menu Moonrise được tạo riêng bằng AI. Logo, cửa, bẫy, công tắc và các thành phần giao diện được dựng riêng cho dự án.
