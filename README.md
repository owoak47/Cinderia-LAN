# Cinderia 區網直連 v2

適用於 Windows 的 Steam `coop_beta`，Build **27486982**。雙方都需要自己的遊戲。這是非官方補丁，請先備份存檔。

| 角色 | 直接下載 ZIP | 解壓縮後開啟 |
| --- | --- | --- |
| 加入朋友的房間 | [朋友免安裝版 v2](https://raw.githubusercontent.com/owoak47/Cinderia-LAN/main/Cinderia-Guest-v2.zip) | `Join.exe` |
| 開房或加入 | [房主版 v2](https://raw.githubusercontent.com/owoak47/Cinderia-LAN/main/Cinderia-Host-v2.zip) | `LAN.exe` |

只需下載其中一份，完整解壓縮至遊戲資料夾以外。舊檔 `Cinderia-LAN-27486982.zip` 為 v1，不支援自動搜尋。兩份 v2 工具均未簽章，若遭系統攔截，請保留警示資訊並停止執行，勿停用防護。

## 房主

1. 關閉遊戲，執行 `LAN.exe`，輸入或拖入含有 `Cinderia.exe` 的資料夾，按 Enter。看到 `Installed` 或 `Updated` 即完成。可直接從本專案 v1 更新。
2. 正常啟動遊戲，進入基地，按 **F8 → Host**。只在可信任的區網開房，120 秒內同網段第一位玩家可加入，沒有密碼。
3. 按 **Close LAN** 可停止等待。F8 只會隱藏面板。

## 朋友

1. 登入 Steam，關閉遊戲，執行 `Join.exe`。若找不到遊戲，選取原版 `Cinderia.exe`。保留啟動視窗並預留約 2 GB 暫存空間。
2. 進入基地按 **F8**。房主開放後，點選清單中的房間，核對 IP 和連接埠，再按 **Join**。
3. 正常退出遊戲後會清除暫時副本。朋友版使用原有帳號與存檔，原遊戲檔案不會被改寫。已安裝房主版 v2 的朋友可以直接在遊戲內加入。

## 找不到房間時

- 確認雙方在同一個有預設閘道的私有 IPv4 網段，且房主仍在倒數。搜尋使用 UDP `39782`，訪客 Wi-Fi 或裝置隔離可能阻擋廣播。
- 手動填房主面板的 **Local IP** 和 **Host UDP**，使用畫面上的實際數字，未必是 `7777`。注音輸入法若攔截數字，可切換英文或貼上。
- 遊戲連線走區網，仍保留 Steam 啟動與授權。已在房主端測試輸入、開關房間，並完成本機 UDP 搜尋模擬。尚未驗證兩台實機的角色同步。

## 還原與校驗

關閉遊戲後再次執行房主版 `LAN.exe`，指定原資料夾並依提示輸入 `RESTORE`。Steam 更新後請勿用舊備份覆寫新版。

| 檔案 | SHA-256 |
| --- | --- |
| Cinderia-Guest-v2.zip | `a639daaeafdb148acf436991103d6347e6ee1de21e886b0f0d2afb7fd3e811b3` |
| Cinderia-Host-v2.zip | `b58446a9c2e88b0b8578c523ed710a0476f1630d017597abbe09f05e1fa0f90e` |

[Mono.Cecil 第三方授權](Cecil-LICENSE.txt)
