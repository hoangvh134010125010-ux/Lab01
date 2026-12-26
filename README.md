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
===================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================================
## Lab 03 - Cloud Jumping

Game platformer 3D góc nhìn ngang phát triển trên Unity 6 (Universal 3D): người chơi điều khiển nhân vật nhảy liên tục qua ba loại đám mây, vung gậy đánh quái bay, bắn tia sáng dịch chuyển bằng năng lượng, thu thập phần thưởng và đi càng xa càng tốt.

### Điều khiển
| Phím / Thao tác | Chức năng |
| :--- | :--- |
| `A / D` hoặc `Phím mũi tên Trái / Phải` | Di chuyển trái, phải và quay mặt theo hướng đi |
| `Space` | Nhảy (chỉ nhảy được khi đang đứng trên mây) |
| `Chuột trái` hoặc `J` | Vung gậy tấn công quái phía trước mặt |
| `Chuột phải` hoặc `E` | Bắn tia sáng dịch chuyển lên đám mây đầu tiên tia chạm vào (tốn năng lượng) |
| Nút `Pause` trên HUD | Tạm dừng game và mở Pause Popup |

### Danh sách tính năng đã làm
* **Di chuyển vật lý & Camera:**
  * Điều khiển nhân vật đi trái/phải và nhảy bằng `Rigidbody` trong `FixedUpdate`, tự quay mặt theo hướng di chuyển.
  * Kiểm tra tiếp đất bằng `Physics.OverlapSphere` theo Layer `Cloud`, chặn nhảy giữa không trung.
  * Camera bám theo nhân vật mượt bằng `Vector3.SmoothDamp` trong `LateUpdate`.
* **Hệ thống 3 loại mây (tối thiểu 10 đám mây trong màn chơi):**
  * `Cloud_Normal`: rung cảnh báo và rơi dần sau một khoảng thời gian khi nhân vật đứng lên.
  * `Cloud_Slippery`: gắn `PhysicsMaterial` ma sát thấp khiến nhân vật vẫn trượt khi thả phím, đồng thời rơi dần sau khi đứng lên.
  * `Cloud_Special`: không rơi và đặt sẵn các phần thưởng phía trên.
* **Đánh gậy & Tia sáng dịch chuyển:**
  * Vung gậy có hoạt ảnh DOTween, quét quái phía trước bằng `Physics.OverlapSphere` và gây sát thương thông qua `IDamageable`.
  * Bắn tia sáng bằng `Physics.Raycast` theo hướng chuột, hiển thị tia bằng `LineRenderer`, dịch chuyển nhân vật lên bề mặt đám mây đầu tiên chạm vào và tiêu hao năng lượng (không dùng được khi thiếu năng lượng).
* **Quái & Phần thưởng:**
  * Quái bay (`FlyingMonster`) di chuyển tuần tra ngang màn hình; chạm nhân vật gây mất máu qua `Trigger`, trúng đòn đánh gậy sẽ bị hạ.
  * Ba loại phần thưởng (`Reward_Health`, `Reward_Coin`, `Reward_Energy`) cài đặt `ICollectable`, thu thập qua `Trigger`.
* **Điểm số, Kết thúc & Giao diện:**
  * Điểm tính theo quãng đường đi xa nhất cộng với số tiền nhặt được; rơi khỏi màn chơi (`DeathZone` / giới hạn trục Y) hoặc hết máu sẽ mở `ResultPopup`, lưu kỷ lục mới và cho phép chơi lại.
  * HUD hiển thị máu, năng lượng, điểm, tiền, nút `Pause` và bảng hướng dẫn phím điều khiển; cập nhật theo cơ chế event và tái sử dụng sprite, font, Popup cùng `AudioManager` từ Lab 02.

### Các file của Lab trước đã sửa
| File | Nội dung chỉnh sửa |
| :--- | :--- |
| `Assets/Lab02_SpaceShooterUI/Scripts/Popups/PausePopup.cs` | Đổi hàm `OnPressReplayBtn()` tải lại `SceneManager.GetActiveScene().name` thay vì cố định `Lab02_Game` để dùng chung cho cả Lab 02 và Lab 03. |
| `Assets/Lab02_SpaceShooterUI/Scripts/Popups/ResultPopup.cs` | Đổi hàm `OnPressReplayBtn()` tải lại `SceneManager.GetActiveScene().name` tương tự `PausePopup.cs`. |
| `Assets/Lab02_SpaceShooterUI/Scripts/Core/AudioManager.cs` | Bổ sung `AudioSource` phụ và hàm `PlaySfx(AudioClip, float)` để phát hiệu ứng âm thanh dùng chung cho Lab 03 mà không ảnh hưởng nhạc nền của Lab 02. |

### Mô tả ngắn từng script (`Assets/Lab03_CloudJumping/Scripts/`)
| Đường dẫn | Mô tả |
| :--- | :--- |
| `Interfaces/IDamageable.cs` | Interface định nghĩa hành vi nhận sát thương (`TakeDamage`) cho nhân vật và quái. |
| `Interfaces/ICollectable.cs` | Interface định nghĩa hành vi nhặt vật phẩm (`Collect`) cho các phần thưởng. |
| `Core/CloudGameManager.cs` | Singleton tính điểm theo quãng đường và số tiền, kiểm tra điều kiện thua khi rơi, lưu điểm cao nhất và phát event cập nhật HUD. |
| `Core/CameraFollower.cs` | Bám theo vị trí nhân vật mượt trong `LateUpdate` và giới hạn độ cao thấp nhất của camera. |
| `Core/DeathZone.cs` | Vùng Trigger đặt dưới đáy màn chơi, kích hoạt Game Over khi nhân vật rơi vào. |
| `Player/PlayerStats.cs` | Quản lý máu, năng lượng, trạng thái bất tử nhấp nháy, cài đặt `IDamageable` và gọi `ICollectable.Collect()` trong `OnTriggerEnter`. |
| `Player/PlayerMover.cs` | Xử lý di chuyển trái/phải, quán tính trượt trên mây trơn và nhảy bằng `Rigidbody` trong `FixedUpdate`. |
| `Player/PlayerAttack.cs` | Xử lý vung gậy bằng DOTween, quét quái phía trước bằng `Physics.OverlapSphere` và gây sát thương qua `IDamageable`. |
| `Player/TeleportBeam.cs` | Bắn tia `Physics.Raycast`, vẽ tia bằng `LineRenderer`, kiểm tra và trừ năng lượng rồi dịch chuyển nhân vật lên đám mây chạm đầu tiên. |
| `Clouds/CloudType.cs` | Enum phân loại 3 loại mây (`Normal`, `Slippery`, `Special`). |
| `Clouds/CloudPlatform.cs` | Xử lý hành vi rung cảnh báo và rơi dần bằng `Rigidbody.MovePosition` cho mây thường và mây trơn khi nhân vật đứng lên. |
| `Entities/FlyingMonster.cs` | Điều khiển quái bay tuần tra ngang màn hình trong `FixedUpdate`, gây sát thương qua `Trigger` và cài đặt `IDamageable`. |
| `Entities/RewardType.cs` | Enum phân loại 3 loại phần thưởng (`Health`, `Coin`, `Energy`). |
| `Entities/RewardItem.cs` | Cài đặt `ICollectable`, tự xoay bằng DOTween và cộng máu, tiền hoặc năng lượng khi nhân vật nhặt. |
| `UI/CloudGameScreen.cs` | Điều khiển HUD Lab 03 theo event và kết nối `PausePopup`, `ResultPopup` tái sử dụng từ Lab 02. |

### Nguồn Asset & Giấy phép
* **Starter Package:** Các mô hình 3D, Physics Material và âm thanh được cung cấp trong `Lab03_starter.unitypackage` của môn học *3D Game Engine* (giảng viên Trần Văn Tiến).
* **Tái sử dụng từ Lab 02:** Sprite UI, font TextMesh Pro, nhạc nền và các Prefab Popup từ `Lab02_starter.unitypackage`.
* **Chi tiết Asset & Giấy phép:** *(Sao chép danh sách tác giả và giấy phép cụ thể của từng model, âm thanh từ file `Assets/Lab03_CloudJumping/README.md` vào đây trước khi commit).*
* **Thư viện bên thứ ba:**
  * **DOTween (HOTween v2)** – Demigiant (Standard Unity Asset Store EULA / DOTween License).
  * **TextMesh Pro** – Unity Technologies (Unity Companion License).
* **Mã nguồn:** Mã nguồn trong `Assets/Lab03_CloudJumping/Scripts/` được viết cho mục đích học tập môn 3D Game Engine.
