# Kết quả kiểm thử • Ninja: Curse of the Forgotten Temple

Ngày 13/12/2026 · Unity 6000.6.5f1 · Windows x64 · URP 2D · Input System

## Phạm vi và kết quả

**20/20 điều kiện kiểm tra tự động đạt** trong lượt Play Mode 1920×1080. Xem [nhật ký gốc](PlayMode.txt). Các ảnh PNG bên cạnh tài liệu được chụp từ Game View trong lúc chạy, bao gồm menu, hội thoại, túi đồ, bốn khu vực, hai trận boss, tạm dừng, thất bại và chiến thắng.

| Mã | Điều kiện đã kiểm tra | Kết quả |
|---|---|---|
| TC01 | WASD lần lượt thay đổi vị trí và trạng thái Walk theo đúng hướng | Đạt |
| TC02 | Độ lớn vận tốc thẳng và chéo cùng bằng 5 đơn vị/giây | Đạt |
| TC03 | Nhân vật tiếp xúc và dừng trước BoxCollider2D thử nghiệm trên layer 8 | Đạt |
| TC04 | Đòn Space lên mục tiêu có hai collider chỉ trừ 1 HP | Đạt |
| TC05 | Không nhận đòn mới ở 0,30 giây. Hai lần trúng đích cách nhau khoảng 0,45 giây | Đạt |
| TC06 | Sát thương lặp bị chặn tại 0 và 0,45 giây rồi được nhận lại sau 0,87 giây | Đạt |
| TC07 | Nhấn Q lúc đầy máu giữ nguyên thuốc và HP | Đạt |
| TC08 | HP về 0, GameOver khóa chơi và không nhận thêm sát thương | Đạt |
| TC09 | Quái đuổi, quay lại và tiếp tục tuần tra sau khi mất mục tiêu | Đạt |
| TC10 | Mini boss chết, không nhận sát thương lần nữa và kích hoạt một vật phẩm rơi | Đạt |
| TC11 | Tương tác với trưởng làng hai lần, không thêm được kiếm thứ hai | Đạt |
| TC12 | Cổng rừng giữ collider khi chưa có khóa | Đạt |
| TC13 | Cổng tiêu hao khóa, giữ Stone01 và chuyển sang Ruins. Đọc lại JSON thành công | Đạt |
| TC14 | Nhập 2 → 3 trả tiến trình về 0, cửa vẫn chặn | Đạt |
| TC15 | Nhập 2 → 1 → 3 đặt cờ giải đố, vô hiệu collider, không còn vật cản ở tâm cửa | Đạt |
| TC16 | Nhặt đủ 3 đá và từ chối thêm mã đá trùng | Đạt |
| TC17 | Esc dừng, Esc tiếp tục và khôi phục thời gian | Đạt |
| TC18 | R sau khi thua trả về đầu rừng, giữ kiếm, HP và thuốc ban đầu, bỏ khóa vừa nhặt | Đạt |
| TC19 | Boss còn 9 HP ở pha I, 8 HP sang pha II và giữ pha II ở 7 HP | Đạt |
| TC20 | Bệ từ chối khi boss sống. Sau khi boss chết, đủ ba đá và nhấn E thì Victory | Đạt |

Các kiểm tra bổ sung đã xác nhận cổng làng chặn khi chưa có kiếm, Q hồi 2 máu khi bị thương, nhạc và hiệu ứng phát riêng, tải lại từ menu bằng Enter và trở về menu chỉ còn một bộ phát âm thanh.

## Phương pháp và giới hạn

Bộ chạy tạm thời gửi sự kiện bàn phím qua Input System và quan sát Rigidbody2D, Animator, máu, cờ tiến trình và dữ liệu lưu. Để kiểm tra từng tương tác độc lập, bộ chạy dịch chuyển nhân vật tới các điểm mục tiêu, tạo tường và quái thử nghiệm, gọi trực tiếp SetHP hoặc TakeDamage cho một số tình huống, gồm cả hai boss. Kịch bản nạp điểm lưu đền từ phiên trước rồi bắt đầu mới để thử cả hành trình. Dữ liệu thử dùng thư mục Temp, tách khỏi tệp lưu người chơi. Mã kiểm thử tạm đã được đưa ra khỏi Assets trước khi build.

Các kiểm tra này chưa đánh giá độ khó qua một lượt chơi thủ công liên tục. Chưa đo FPS bằng Profiler, chưa xác nhận trên máy khác hoặc xác nhận nút Thoát trong bản Windows.

## Những điểm đã sửa khi kiểm tra

- Lượt đầu mất tín hiệu bàn phím thử khi Game View mất focus. Thiết lập Input System tạm cho lượt kiểm thử và chạy lại. Đã xử lý lỗi khôi phục cấu hình tạm sau khi đổi scene.
- Tách lời nhắc E khỏi thanh máu boss và chuyển thông báo nhặt đồ lên giữa hai cụm HUD để tránh che nhân vật.
- Bản build đầu ghi 8 lỗi đèn toàn cục. Đã tắt Global Light 2D không dùng trong MainMenu và build lại.

## Bản chạy độc lập

Unity BuildReport cuối ghi Succeeded, 0 lỗi, 0 cảnh báo, 124.936.694 byte. Gói ZIP Windows x64 đã bỏ thư mục sao lưu debug. Đã kiểm tra sự hiện diện của level0–level4, Assembly-CSharp.dll, UnityPlayer.dll và NinjaTemple.exe trong ZIP.

Thử chạy tiến trình ẩn với tham số 1280×720. Sau 8 giây tiến trình vẫn phản hồi. Nhật ký ghi nhận Direct3D 12 trên NVIDIA GeForce RTX 4050 Laptop GPU, Mono và Windows.Gaming.Input, có thông báo không truy vấn được D3D12 info queue. Không có exception C# trong đoạn log. Cửa sổ ẩn không nhận CloseMainWindow nên đã dừng riêng tiến trình thử nghiệm. Các ảnh và kết quả gameplay phía trên đến từ Play Mode.

## Đánh giá hình ảnh 2D

Điểm quan sát chủ quan theo thang 5, trước và sau khi sửa HUD. Màu dựa trên sprite có sẵn và giao diện xanh đen, vàng kem, đỏ son. Phần ánh sáng 3D được thay bằng đánh giá đường viền pixel.

| Tiêu chí | Trước | Sau |
|---|---:|---:|
| Bảng màu | 4 | 4 |
| Thống nhất phong cách | 4 | 4 |
| Đường viền và độ tách nền | 4 | 4 |
| Nhận diện nhân vật | 4 | 4 |
| Bố cục UI | 2 | 4 |
| Phản hồi hành động | 3 | 4 |

Các hướng dẫn Unity đã đối chiếu gồm camera-rigs, playable-loop, game-feel, vfx, game-audio, game-shell và visual-scorecard. Các phần liên quan đến chuyển scene, tạm dừng và kiểm thử nền sử dụng [SceneManager.LoadScene](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/SceneManagement.SceneManager.LoadScene.html), [Time.timeScale](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Time-timeScale.html) và [Application.runInBackground](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Application-runInBackground.html). Dự án dùng Canvas uGUI với font hệ thống Windows, camera bám tùy chỉnh và AudioSource độc lập.
