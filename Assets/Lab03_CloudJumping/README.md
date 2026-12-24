# Lab 03 Starter – Cloud Jumping

Scene, Prefab và asset cho game nhảy mây góc nhìn ngang. Gói không có script và giao diện.

## Setup
1. Mở project đã làm Lab 01, Lab 02 (bản commit `lab02` chạy được).
2. Assets > Import Package > Custom Package… > `Lab03_starter.unitypackage` > Import. Layer `Cloud` (số 9) được tạo tự động.
3. Mở `Assets/Lab03_CloudJumping/Scenes/Lab03_Game.unity`.
4. Viết script trong `Assets/Lab03_CloudJumping/Scripts` (namespace `Lab03`). Sprite, font, AudioManager, Popup lấy từ Lab 02.

## Scene `Lab03_Game`
| Object | Nội dung |
|---|---|
| `Main Camera` | Nhìn ngang theo trục X; có sẵn `Background` và `DeadZone` (Trigger) nằm dưới màn hình, di chuyển cùng camera |
| `Player` | Đứng trên đám mây đầu tiên |
| `Clouds`, `Rewards` | 11 đám mây, 5 phần thưởng đặt sẵn |

## Prefabs
| Prefab | Có sẵn |
|---|---|
| `Player` | Rigidbody (khóa trục Z và xoay), Capsule Collider; `Visual` (xoay Y 90 hoặc -90 để quay mặt), `Visual/Stick` (gậy), `Visual/HitPoint` (tâm vùng đánh), `LightBeam` (Line Renderer đang tắt) |
| `Cloud_Normal`, `Cloud_Slippery`, `Cloud_Special` | Box Collider, Rigidbody đang bật Is Kinematic; mặt trên của mây nằm ở Y = 0 của Prefab |
| `FlyingMonster` | Sphere Collider (Trigger), Rigidbody kinematic |
| `CoinReward`, `HeartReward`, `EnergyReward` | Sphere Collider (Trigger) |

Physics Material (`Materials/`): `Cloud_Normal`, `Cloud_Slippery`, `Player_Ground`, `Player_Air` (không ma sát, dùng khi nhân vật đang bay để không bám vào cạnh mây).

Âm thanh (`Audio/`): Jump, Swing, Beam, Beam_Fail, Hurt, Monster_Die, Coin, Heart, Energy, GameOver.

## Credits
Nhân vật, quái, tinh thể: Kenney Space Kit (CC0). Âm thanh: Kenney (CC0), xem `Audio/License.txt`. Mây, trái tim, đồng xu: làm riêng cho môn học.
