# Lab 04 Starter – Shooting Game with Visual Effects

Scene, Prefab và asset cho game bắn súng góc nhìn thứ nhất. Gói không có script, hiệu ứng và giao diện.

## Setup
1. Mở project đã làm Lab 01–03 (bản commit `lab03` chạy được).
2. Assets > Import Package > Custom Package… > `Lab04_starter.unitypackage` > Import. Layer `Player` (số 10) và `Bullet` (số 11) được tạo tự động.
3. Mở `Assets/Lab04_ShootingVFX/Scenes/Lab04_Level1.unity`, thêm hai scene của Lab 04 vào File > Build Profiles > Scene List.
4. Viết script trong `Assets/Lab04_ShootingVFX/Scripts` (namespace `Lab04`). Popup, AudioManager, SceneLoader lấy từ Lab 02, `IDamageable` lấy từ Lab 03.

## Scenes
| Scene | Nội dung |
|---|---|
| `Lab04_Level1` | Trạm ban đêm, 10 thùng, 3 thùng nổ; dành cho hiệu ứng mưa |
| `Lab04_Level2` | Vùng băng tuyết, 12 thùng, 4 thùng nổ; dành cho tuyết và lốc xoáy |

Cả hai scene có `Global Volume` đã bật Bloom (Threshold 1), nên material có màu HDR lớn hơn 1 sẽ phát sáng.

## Prefabs
| Prefab | Có sẵn |
|---|---|
| `Player` | Rigidbody (khóa xoay), Capsule Collider không ma sát; `Head` (xoay object này để nhìn), `Head/Main Camera`, `Head/Main Camera/WeaponHolder` chứa ba súng, chỉ `Weapon_Pistol` đang bật |
| `Weapon_Pistol`, `Weapon_Rifle`, `Weapon_Launcher` | `Model` (dùng để giật súng), `Model/Muzzle` (đầu nòng, trục Z hướng ra trước) |
| `Crate` | Box Collider, Rigidbody, `Visual`; mục tiêu phải phá |
| `ExplosiveBarrel` | Box Collider, Rigidbody, `Visual`; thùng nổ, không tính vào số thùng phải phá |
| `Portal` | `Ring` (khung), Box Collider (Trigger), `Point Light` đang để Intensity = 0; chưa có hiệu ứng bên trong |

## Other assets
- `Textures/`: texture hạt (tia lửa, khói, vòng sóng, tia sáng…) để tự tạo material và Particle System.
- `Sprites/`: icon ba súng.
- `Audio/`: Shot_Pistol, Shot_Rifle, Shot_Launcher, Hit, Explosion, Crate_Break, Portal_Open, Portal_Enter, Rain và Wind (lặp liền mạch).

## Credits
Model: Kenney Space Kit (CC0). Texture hạt: Kenney Particle Pack (CC0). Âm thanh: Kenney (CC0), xem `Audio/License.txt`. Thùng, súng phóng lựu, khung portal, tiếng nổ, mưa, gió: làm riêng cho môn học.
