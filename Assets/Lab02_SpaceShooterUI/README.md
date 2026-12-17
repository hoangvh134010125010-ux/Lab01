# Lab 02 Starter – Space Shooter UI

Bộ asset để làm giao diện cho game Space Ship Shooter của Lab 01. Gói không có scene, Prefab và script.

## Setup
1. Mở project đã làm Lab 01 (bản commit `lab01` chạy được).
2. Assets > Import Package > Custom Package… > `Lab02_starter.unitypackage` > Import.
3. Cài DOTween (HOTween v2) từ Package Manager > My Assets nếu project chưa có, rồi bấm **Setup DOTween…** > Apply.
4. Tạo các scene mới trong `Assets/Lab02_SpaceShooterUI/Scenes`, Prefab trong `Prefabs`, script trong `Scripts` (namespace `Lab02`).

## Assets
| Thư mục | Nội dung |
|---|---|
| `Sprites/` | `Button`, `Panel`, `Chip`, `Bar_Track` (đã đặt Border, dùng Image Type **Sliced**); `Bar_Fill` (Image Type **Filled**); `Spinner`, `Circle`, `Ring`, `Background`, `Stars` (Tiled), `Ship`; 16 icon |
| `Fonts/` | Roboto Regular, Bold kèm TMP Font Asset có đủ tiếng Việt |
| `Audio/` | `Bgm_Menu`, `Bgm_Game`, `Click`, `NewRecord` |

Sprite có màu trắng xám để tô màu theo theme bằng thuộc tính **Color** của Image. Ba bảng màu gợi ý:

| Theme | Background | Panel | Primary | Secondary | Accent |
|---|---|---|---|---|---|
| Nebula | `4A3CA8` | `2A2466` | `FF6B4A` | `7B61FF` | `FFB627` |
| Ocean | `12708A` | `0B3B4A` | `1E9E8F` | `2F8FD8` | `FFD166` |
| Solar | `8A2F4E` | `3F1426` | `E5652B` | `C93F78` | `FFD07A` |

## Credits
Icon: Material Design Icons (Google, Apache 2.0). Font: Roboto (Apache 2.0). `Ship`: Kenney Space Kit (CC0). Âm thanh: xem `Audio/License.txt`.
