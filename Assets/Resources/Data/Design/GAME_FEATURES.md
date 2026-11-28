# Inventaris Fitur Game

Dokumen ini merangkum fitur yang ditemukan pada kode, data JSON, dan scene proyek **IdleDefenseSurvival**. Tujuannya adalah memberi gambaran proyek yang cepat dipahami dan membantu pekerjaan lanjutan.

> **Cara membaca status:** fitur yang memiliki kode dan data belum tentu sudah diuji atau seluruhnya dapat diakses dari build. Keberadaan sistem tidak otomatis berarti kontennya lengkap atau siap dimainkan. Bagian “Batasan dan hal yang perlu diverifikasi” mencatat temuan yang belum boleh dianggap sebagai fitur aktif.

## 1. Gambaran dan alur permainan

- Game 2D bergenre auto-shooter / idle-defense survival.
- Pemain memilih tier yang sudah terbuka dari menu utama, lalu memulai run.
- Musuh muncul otomatis selama wave; pemain menyerang secara otomatis dan bertahan hidup.
- Wave terdiri dari fase jeda dan fase aktif. Kesulitan, komposisi, serta kepadatan spawn bertambah seiring progres.
- Setiap tier memiliki batas wave; setelah batas tersebut progres berlanjut ke tier berikutnya. Implementasi saat ini menggunakan batas 350 wave per tier.
- Sistem memiliki jalur kemenangan/progres tier dan kekalahan saat pemain tidak dapat bertahan.
- Hasil run memberi sumber daya untuk memperkuat karakter, kartu, equipment, dan sistem progresi lainnya.

## 2. Karakter dan progresi pemain

- Karakter memiliki level, EXP, HP, serangan, pertahanan, kecepatan, dan statistik tempur lain.
- Empat atribut utama: CON, STR, INT, dan DEX. Atribut berkontribusi pada statistik sekunder melalui pipeline atribut/modifier.
- Statistik dapat dipengaruhi oleh equipment, kartu, skill tree, pet, buff, serta efek lain yang diproses oleh sistem modifier.
- Skill tree menawarkan pilihan bonus progresi yang disimpan pada save.
- Sistem upgrade menyediakan peningkatan permanen dan menggunakan ekonomi game.
- Pemain berposisi di arena dan fokus pada pertempuran otomatis; jangan mengasumsikan kontrol gerak manual tanpa memeriksa scene dan input yang aktif.

## 3. Pertempuran

### Serangan pemain

- Pemilihan target dan serangan otomatis.
- Serangan jarak jauh menggunakan projectile yang dikelola melalui object pool.
- Projectile mendukung konfigurasi seperti multishot, bounce, pierce, projectile kembali, knockback, lifesteal, serta beberapa efek pengurangan pertahanan/HP.
- Damage dan statistik serangan melewati sistem modifier dan combat, bukan hanya nilai UI.
- Ultimate memberi kemampuan tempur khusus; cooldown dan perilaku spesifik ditangani oleh handler masing-masing.

### Musuh

- Definisi musuh disimpan dalam JSON dan mencakup statistik, tipe/peran, elemen, bobot spawn, serta reward.
- Tipe musuh mencakup musuh biasa, elite, dan boss; variasi perilaku juga menggunakan role dan konfigurasi masing-masing.
- AI memiliki gerak menuju target dan dukungan perilaku pemisahan/variasi gerak.
- Musuh dapat menggunakan aura dan efek status, kemudian menjalankan urutan kematian dan distribusi reward.
- Status yang ditemukan mencakup efek seperti slow, stun, defense break, dan health break.
- Musuh yang dikalahkan dapat memberi EXP, currency, dan material sesuai definisi/reward yang berlaku.

### Ultimate

- Delapan handler ultimate terdaftar: Void, Tank, Root, Bomb, Fountain, Cloud, Lightning, dan Shockwave.
- Data juga memuat entry `Movement`; jangan menganggapnya memakai alur handler ultimate yang sama tanpa memeriksa implementasi dan scene.

## 4. Kartu

- Kartu dapat diperoleh melalui sistem roll dan disimpan dalam koleksi.
- Kartu duplikat digunakan untuk menaikkan level; level meningkatkan nilai atau efek sesuai definisi kartu.
- Kartu dapat dipasang pada slot aktif dan dilepas melalui layanan equipment kartu.
- Sistem progression kartu menyediakan biaya roll, peluang/pity, kebutuhan duplikat, batas level, slot awal/maksimum, serta biaya ekspansi melalui data konfigurasi.
- Efek kartu meliputi bonus statistik dan perilaku khusus yang berjalan pada event combat atau progression.
- Implementasi efek khusus memakai registry dan runtime behavior agar aturan tidak ditumpuk di UI.

## 5. Equipment, inventory, dan gem

### Equipment

- Terdapat 11 slot: Hat, Gloves, Cape, Armor, Belt, Pants, Pendant, Ring, Earring, Bracelet, dan Shoes.
- Equipment memiliki identitas definisi dan instance tersendiri, rarity, statistik, serta kemungkinan affix/efek.
- Sistem mendukung equip, unequip, swap, perbandingan, auto-equip, perhitungan statistik, dan visual equipment.
- Equipment dapat ditingkatkan melalui layanan upgrade dengan material.
- Equipment dapat memiliki durability; layanan terkait menyediakan pemeriksaan durability, repair, dan auto-repair.
- Set bonus didukung oleh arsitektur layanan, tetapi kelengkapan data set saat ini belum terkonfirmasi (lihat bagian batasan).

### Inventory

- Inventory menyimpan item berdasarkan kategori dan identitas stabil, bukan nama tampilan.
- Sistem menangani item yang dapat ditumpuk serta item/instance yang memiliki state khusus.
- Kapasitas inventory dapat diperluas melalui layanan inventory.
- Data inventory dan equipment memiliki jalur serialisasi tersendiri dalam save.
- Beberapa item dunia berupa pickup yang dikumpulkan pemain melalui input klik/tap.

### Gem dan socket

- Equipment menyediakan sistem socket untuk memasang gem.
- Sistem gem mencakup pembuatan/lookup gem, validasi socket, pemasangan/pencopotan, upgrade, dan pengalaman gem.
- Aturan socket dan kurva gem dikonfigurasi melalui JSON.

## 6. Crafting, material, dan consumable

- Crafting memakai pipeline layanan untuk validasi resep, biaya, konsumsi material, roll hasil, validasi reward, penyimpanan, dan antrean pekerjaan.
- Crafting mendukung resep equipment dan potion; queue/job dapat memiliki waktu penyelesaian.
- Hasil craft dapat memiliki statistik/atribut yang di-roll sesuai konfigurasi dan modifier yang berlaku.
- Katalog data menyediakan material, herb, equipment, potion, serta item khusus.
- Consumable mencakup potion HP/MP dan item penggunaan lainnya yang diproses melalui domain item/inventory.
- Resep egg terhubung ke pet hatching. Pet baru diberikan jika definisinya tersedia; pet duplikat memberikan EXP untuk progres pet.

## 7. Pet / companion

- Pet merupakan instance yang dapat dimiliki, disimpan, dipasang, dan dilepas.
- Pet memiliki definisi, rarity, statistik, level, EXP, skill, target, cooldown, dan state runtime.
- Sistem mendukung perilaku serang, pencarian target, mengikuti pemain, kemampuan aktif/pasif, regenerasi stamina, serta mode darurat.
- Targeting menyediakan prioritas berbasis jarak/elite/HP.
- Pet dapat memperoleh EXP dari duplikat; sebagian perilaku/evolusi dibuka berdasarkan level sesuai definisi.
- Integrasi combat menggunakan projectile pool dan sistem status effect yang sudah ada.
- Pet roster yang ditemukan berisi 10 definisi pada snapshot data saat diperiksa.

## 8. Ekonomi, reward, dan fitur meta

- Currency utama yang ditemukan: Gold, Gem, dan Meat; EXP digunakan untuk progres karakter.
- Reward dapat berasal dari musuh, penyelesaian wave/run, misi, daily reward, idle reward, crafting, dan sumber khusus lainnya.
- Drop bag mengumpulkan reward/material hasil run untuk ditampilkan atau diambil.
- Pickup currency di arena menggunakan alur pengumpulan tersendiri.
- Mission memiliki template, slot, progress berbasis event, status lifecycle, cooldown, claim, dan reward.
- Daily reward memiliki urutan tujuh klaim harian yang disimpan dengan jeda lima menit antarklaim; VIP dapat melewati waktu tunggu sesuai aturan layanan.
- Idle/offline reward disimpan berdasarkan waktu klaim terakhir. Data saat ini menetapkan waktu minimum klaim 10 menit dan batas akumulasi 4 jam.
- VIP saat ini berbentuk beberapa flag boolean yang memengaruhi integrasi tertentu seperti daily reward, batas kecepatan game, dan modifier crafting.
- Kecepatan permainan memiliki beberapa tingkat dan batas maksimum yang dipengaruhi konfigurasi/VIP.

## 9. Event

- Terdapat layanan dan model data untuk event, termasuk state/progress event, objective, reward, dan penyimpanan event.
- Snapshot JSON saat diperiksa memuat satu definisi event (`abyss_awakens`).
- Event belum boleh dianggap sebagai alur pemain yang aktif secara normal: satu-satunya pemanggilan start yang ditemukan berada pada komponen debug.
- Kecocokan objective/reward event dengan implementasi saat ini memiliki gap; lihat bagian berikut.

## 10. Scene, UI, dan penyimpanan

- Scene yang ditemukan: Bootstrap, MainMenu, Game, Inventory, CardCollection, Crafting, Upgrade, dan PetCollection.
- Main menu menyediakan navigasi ke fitur utama, pemilihan tier, daily reward, dan mission.
- UI berfungsi sebagai presentasi/pemanggil layanan domain; aturan utama berada di service/gameplay code.
- Save mencakup account/currency, progres wave, inventory, equipment, card, crafting queue, mission, skill tree, pet, daily/idle reward, dan event.
- Versi save yang tercatat di kode saat analisis adalah **v8**. Untuk perubahan schema, verifikasi kembali `GameConstants` dan jalur migrasi sebelum memperbarui dokumentasi versi.
- Keseimbangan dan definisi konten terutama bersumber dari JSON di `Assets/Resources/Data`.

## 11. Snapshot jumlah konten

Jumlah berikut adalah hitungan saat pemeriksaan, bukan konstanta desain. Data dapat berubah, terutama karena ada perubahan worktree lokal pada definisi musuh.

| Konten | Jumlah yang ditemukan |
|---|---:|
| Definisi musuh | 90 |
| Definisi kartu | 85 |
| Definisi pet | 10 |
| Template misi | 11 |
| Definisi event | 1 |
| Entry ultimate | 9 (8 handler terdaftar dan entry Movement) |
| Slot equipment | 11 |

Distribusi rarity kartu saat diperiksa: Common 29, Rare 22, Epic 15, Legendary 9, Mythic 5, Divine 5. Roster pet saat ini hanya berisi rarity Common sampai Mythic.

## 12. Batasan dan hal yang perlu diverifikasi

Temuan berikut membatasi klaim mengenai fitur yang benar-benar dapat dimainkan:

1. **Event belum terbukti aktif di alur normal.** Pemanggilan `StartEvent` yang ditemukan hanya berada di `EventDebug`; periksa kembali akses UI/runtime sebelum menyatakan event live.
2. **Referensi konten event tidak sepenuhnya cocok.** Konfigurasi event merujuk beberapa enemy/boss dan pet `riftling` yang tidak ditemukan pada katalog enemy/pet yang diperiksa.
3. **Objective dan reward event memiliki gap.** Objective `CollectCurrency` tidak memiliki handler yang ditemukan pada service yang diperiksa, dan `EventChestService` tidak menangani reward `PetFragment`.
4. **Egg rarity Divine tidak memiliki roster pet.** Sistem mencari pet berdasarkan rarity dan mengembalikan `null` bila tidak ada kandidat; data pet saat ini tidak memuat Divine.
5. **Set bonus belum memiliki konten terkonfigurasi.** `Equipment/dataSets.json` kosong walaupun layanan set bonus tersedia.
6. **VIP auto-collect masih berupa reservasi.** Flag tersedia, tetapi dokumentasi/kode yang diperiksa menyebut auto-collect sebagai rencana, bukan perilaku aktif yang terverifikasi.
7. **Elemen musuh bukan bukti interaksi elemental aktif.** Elemen terdapat pada data, tetapi jangan mengklaim bonus/kelemahan elemental tanpa jalur combat yang membuktikannya.
8. **Dokumentasi sistem lama dapat berbeda dari implementasi/data terbaru.** Contoh: versi save, jumlah material/herb, skala threat event, dan formula idle reward. Untuk angka/formula, utamakan kode runtime dan JSON yang benar-benar dimuat.
9. **Kode/data tidak membuktikan scene siap dimainkan.** Prefab, Inspector reference, input binding, dan build Unity tetap perlu diperiksa untuk memastikan setiap alur dapat diakses dan tidak rusak.

## 13. Sumber utama untuk pemeriksaan lanjutan

- Sistem combat: [Combat_Design.md](./Combat_Design.md), [Player_Design.md](./Player_Design.md), [Projectile_Design.md](./Projectile_Design.md), [Enemy_Design.md](./Enemy_Design.md), [StatusEffect_Design.md](./StatusEffect_Design.md)
- Progression: [Wave_Design.md](./Wave_Design.md), [Card_Design.md](./Card_Design.md), [Ultimate_Design.md](./Ultimate_Design.md), [PetSystem.md](./PetSystem.md)
- Equipment dan item: [Equipment_Design.md](./Equipment_Design.md), [Inventory_Design.md](./Inventory_Design.md), [Item_Design.md](./Item_Design.md), [Crafting_Design.md](./Crafting_Design.md), [DropBag_Design.md](./DropBag_Design.md)
- Reward/meta: [Economy_Design.md](./Economy_Design.md), [Reward_Design.md](./Reward_Design.md), [DailyReward_Design.md](./DailyReward_Design.md), [IdleReward_Design.md](./IdleReward_Design.md), [Mission_Design.md](./Mission_Design.md), [VIP_Design.md](./VIP_Design.md)
- Data JSON: `Assets/Resources/Data/dataEnemy.json`, `dataWave.json`, `Card/dataCard.json`, `Player/dataUltimate.json`, `Player/dataMission.json`, `Pet/dataPet.json`, `Event/dataEvent.json`, `Equipment/dataSets.json`, serta katalog `Crafting/`, `Gems/`, dan `Items/`.