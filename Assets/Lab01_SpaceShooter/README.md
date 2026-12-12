# Lab 01 Starter – Space Ship Shooter

Bộ tài nguyên cho Lab 01: model, Prefab, material, âm thanh và scene đã dựng sẵn. Bộ này **chưa có script**, học viên tự viết toàn bộ gameplay theo đề bài trên Google Classroom.

## Setup
1. Mở project Unity dùng chung cho các bài Lab (Unity 6 – 6000.3, template **Universal 3D**). Lần đầu: Unity Hub > New project > Universal 3D.
2. Assets > Import Package > Custom Package… > chọn `Lab01_starter.unitypackage` > Import.
3. Toàn bộ nội dung nằm trong `Assets/Lab01_SpaceShooter/`. Mở `Scenes/Lab01_Game.unity`.
4. Tạo thư mục `Assets/Lab01_SpaceShooter/Scripts/` và viết script của Lab 01 trong đó.

## Folder
| Thư mục | Nội dung |
|---|---|
| Scenes | `Lab01_Game` |
| Prefabs | Prefab tàu, thiên thạch, đạn, hiệu ứng nổ |
| Models | Model Kenney Space Kit |
| Materials | Material đạn, nền sao, hiệu ứng nổ |
| Audio | Âm thanh bắn, nổ, Game Over |
| Scripts | Học viên tự tạo |

## Scene Lab01_Game
| GameObject | Ghi chú |
|---|---|
| Main Camera | Đặt ở (0, 20, 0), nhìn thẳng xuống. Mặt phẳng chơi là mặt XZ (y = 0); hướng lên trên màn hình là +Z |
| Directional Light | Ánh sáng chính |
| Starfield | Particle System tạo nền sao bay xuống, chạy sẵn, không cần code |
| GameManager | GameObject trống, có sẵn AudioSource |
| Spawner | GameObject trống |
| PlayerShip | Tàu người chơi ở (0, 0, -7), có AudioSource và điểm bắn `Muzzle` |

## Prefabs
| Prefab | Ghi chú |
|---|---|
| PlayerShip | Model `craft_speederA`, mũi tàu hướng +Z, child `Muzzle` ở đầu mũi |
| EnemyShip | Model `craft_racer` quay mũi xuống (−Z), child `Muzzle` |
| Asteroid_S, Asteroid_M, Asteroid_L | Thiên thạch 3 kích cỡ |
| PlayerBullet | Đạn xanh phát sáng, hướng bay +Z của Prefab |
| EnemyBullet | Đạn đỏ |
| Explosion | Hiệu ứng nổ, tự hủy khi chạy xong (chỉ cần `Instantiate`) |

## Input
Dùng Input Actions có sẵn của template (`Assets/InputSystem_Actions.inputactions`):
- `Player/Move`: WASD, phím mũi tên.
- `Player/Attack`: chuột trái.
- Vị trí chuột: `Mouse.current.position.ReadValue()`.

## Audio
| File | Gợi ý dùng |
|---|---|
| laser1 | Người chơi bắn |
| laser6 | Tàu địch bắn |
| spaceTrash2 | Thiên thạch vỡ |
| lowDown | Tàu địch nổ |
| impactMetal_heavy_000 | Tàu người chơi trúng đòn |
| jingles_NES00 | Game Over |

## Submission
Làm xong thì commit với message `lab01` rồi push lên repo GitHub của các bài Lab.

## Credits
- Kenney Space Kit – https://kenney.nl/assets/space-kit (CC0)
- Kenney Digital Audio, Impact Sounds, Music Jingles – https://kenney.nl (CC0)
