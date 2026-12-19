## Lab 02 - Space Shooter UI

Nâng cấp hoàn thiện giao diện cho game *Space Ship Shooter* (từ Lab 01) trên Unity 6 với 3 màn hình (`Lab02_Start`, `Lab02_Loading`, `Lab02_Game`), hỗ trợ đổi bảng màu (theme), nhạc nền xuyên scene, hiệu ứng DOTween và bố cục tương thích nhiều tỉ lệ màn hình.

### Danh sách tính năng đã làm
* **Start Screen (`Lab02_Start`):**
  * Hiển thị tên game, điểm cao nhất (`High Score`), nút **Play** và nút **Settings**.
  * **Setting Popup:** Hỗ trợ chọn tối thiểu 2 bảng màu (theme) và bật/tắt nhạc nền.
  * Đổi theme áp dụng ngay lập tức trên cả 3 màn hình; theme và trạng thái nhạc nền được lưu qua `PlayerPrefs`, mở lại game vẫn giữ nguyên lựa chọn.
  * Nhạc nền phát xuyên suốt khi chuyển đổi giữa các scene mà không bị ngắt.
* **Loading Screen (`Lab02_Loading`):**
  * Chuyển từ Start sang Game thông qua scene Loading sử dụng `SceneManager.LoadSceneAsync`.
  * Hiển thị thanh tiến trình, phần trăm tải và hiệu ứng xoay biểu tượng bằng DOTween.
* **Game Screen & HUD (`Lab02_Game`):**
  * Hiển thị thanh máu phi thuyền, điểm số và thời gian chơi; HUD cập nhật theo cơ chế **event** từ `GameManager`, không đọc lại giá trị mỗi frame.
  * Nút **Pause** tạm dừng trò chơi (`Time.timeScale = 0f`) và mở **Pause Popup** gồm 3 nút **Resume**, **Replay**, **Home**.
  * Chặn thao tác bắn khi con trỏ chuột bấm lên các phần tử UI.
* **Game Over & New Record:**
  * Khi hết mạng, tự động mở **Result Popup** hiển thị điểm ván chơi, kỷ lục cao nhất cùng 2 nút **Replay** và **Home**.
  * Tự động phát hiện và lưu kỷ lục mới kèm thông báo **New Record** có hiệu ứng nhấn mạnh.
* **Hiệu ứng & Bố cục:**
  * Sử dụng **DOTween** cho hiệu ứng mở/đóng Popup, phản hồi nhấn nút và hiệu ứng nảy khi tăng điểm.
  * Cấu hình `Canvas Scaler` (`Scale With Screen Size`) và `TextMesh Pro`, hiển thị chuẩn trên cả hai tỉ lệ **16:9** và **20:9**, không bị cắt hay chồng lấn.
  * Đóng gói các Popup (`SettingPopup`, `PausePopup`, `ResultPopup`) và nút dùng lại thành Prefab; đảm bảo scene `Lab01_Game` vẫn chạy bình thường.

### Các file của Lab 01 đã sửa
| File | Nội dung chỉnh sửa |
| :--- | :--- |
| `Assets/Lab01_SpaceShooter/Scripts/GameManager.cs` | Bổ sung 3 event (`onScoreChanged`, `onLivesChanged`, `onGameOver`) phát ra khi điểm, mạng hoặc trạng thái kết thúc thay đổi để HUD lắng nghe; đặt lại `Time.timeScale = 1f` trong `Awake()` và `RestartGame()`. |
| `Assets/Lab01_SpaceShooter/Scripts/PlayerShip.cs` | Bổ sung kiểm tra `Time.timeScale == 0f` trong `Update()` để dừng điều khiển khi Pause và dùng `EventSystem.current.IsPointerOverGameObject()` trong `HandleShooting()` để bấm nút UI không làm tàu bắn (có kiểm tra `null` để giữ tương thích với `Lab01_Game`). |

### Mô tả ngắn từng script (`Assets/Lab02_SpaceShooterUI/Scripts/`)
| Script | Mô tả |
| :--- | :--- |
| `SaveManager.cs` | Lớp static quản lý đọc/ghi dữ liệu cục bộ bằng `PlayerPrefs` (kỷ lục cao nhất, chỉ số theme và trạng thái nhạc nền). |
| `SceneTransitionManager.cs` | Lớp static quản lý tên scene, chuyển scene trực tiếp hoặc qua màn hình `Lab02_Loading`, đồng thời reset `Time.timeScale = 1f`. |
| `ThemeRole.cs` | Enum định nghĩa vai trò màu sắc cho từng nhóm thành phần UI (`Background`, `Panel`, `PrimaryButton`, `Accent`, `TextPrimary`, `TextSecondary`). |
| `ThemeData.cs` | Lớp dữ liệu `[System.Serializable]` lưu tên và bộ màu của một bảng màu (theme). |
| `ThemeManager.cs` | Singleton tồn tại xuyên scene (`DontDestroyOnLoad`), lưu danh sách theme và phát event `onThemeChanged` khi người chơi đổi bảng màu. |
| `ThemeElement.cs` | Gắn lên các đối tượng UI có `Graphic` (`Image`, `TMP_Text`) để tự động đổi màu theo `ThemeRole` ngay khi bật hoặc khi nhận event đổi theme. |
| `AudioManager.cs` | Singleton tồn tại xuyên scene (`DontDestroyOnLoad`) quản lý phát nhạc nền liên tục và bật/tắt thông qua `AudioSource.mute`. |
| `ButtonFeedback.cs` | Xử lý hiệu ứng thu nhỏ/phóng lại bằng DOTween khi nhấn giữ và thả nút (hoạt động cả khi game đang Pause). |
| `BasePopup.cs` | Lớp cơ sở cho mọi Popup, xử lý hiệu ứng mở/đóng mượt (`DOFade`, `DOScale`) bằng DOTween và quản lý tương tác `CanvasGroup`. |
| `SettingPopup.cs` | Kế thừa `BasePopup`, xử lý các nút đổi bảng màu, bật/tắt nhạc nền và cập nhật nhãn trạng thái tương ứng. |
| `PausePopup.cs` | Kế thừa `BasePopup`, xử lý 3 nút `Resume` (phát event `onResumed`), `Replay` và `Home`. |
| `ResultPopup.cs` | Kế thừa `BasePopup`, hiển thị điểm ván chơi, kỷ lục, hiệu ứng thông báo `New Record` cùng 2 nút `Replay` và `Home`. |
| `StartScreen.cs` | Điều khiển màn hình `Lab02_Start`: hiển thị điểm cao nhất, mở `SettingPopup` và chuyển sang `Lab02_Loading` khi bấm Play. |
| `LoadingScreen.cs` | Điều khiển màn hình `Lab02_Loading`: tải `Lab02_Game` bất đồng bộ bằng `LoadSceneAsync`, cập nhật thanh tiến trình và xoay biểu tượng tải bằng DOTween. |
| `GameScreen.cs` | Điều khiển HUD trong `Lab02_Game`: lắng nghe event từ `GameManager` để cập nhật máu, điểm (có hiệu ứng nảy), đếm thời gian chơi, mở `PausePopup` và `ResultPopup`. |

### Nguồn Asset & Giấy phép
* **Starter Package:** Các sprite UI, font và âm thanh được cung cấp trong `Lab02_starter.unitypackage` của môn học *3D Game Engine* (giảng viên Trần Văn Tiến).
* **Chi tiết Asset & Giấy phép:** *(Sao chép danh sách tác giả và giấy phép cụ thể của sprite, font, nhạc nền từ file `Assets/Lab02_SpaceShooterUI/README.md` vào đây trước khi commit).*
* **Thư viện bên thứ ba:**
  * **DOTween (HOTween v2)** – Demigiant (Standard Unity Asset Store EULA / DOTween License).
  * **TextMesh Pro** – Unity Technologies (Unity Companion License).
* **Mã nguồn:** Mã nguồn trong `Assets/Lab02_SpaceShooterUI/Scripts/` được viết cho mục đích học tập môn 3D Game Engine.
