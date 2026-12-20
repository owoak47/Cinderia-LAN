# Cinderia LAN

[下載 Windows 安裝包](./Cinderia-LAN-27486982.zip) · [安裝程式原始碼](Install.cs) · [直連面板原始碼](Direct.cs)

Cinderia 區網直連補丁  |  Windows  |  coop_beta 27486982

兩台電腦都要安裝。這是非官方修改，建議先備份存檔。
保留遊戲原有啟動和 Steam 授權流程。此模式以 KCP 直接連線，無須透過 Steam 大廳邀請。未測試完全離線啟動與雙機遊玩。

## 安裝
1. 關閉遊戲，將 ZIP 完整解壓縮到遊戲目錄以外的資料夾。
2. 開啟 Anaconda Prompt，將解壓後的 LAN.exe 拖入視窗，按 Enter。
3. 出現提示後，將含有 Cinderia.exe 的 Cinderia 資料夾拖入視窗，再按 Enter。
4. 顯示 Installed 即完成。若顯示 Unsupported version，請先確認兩台的遊戲版本。補丁只接受指定版本的原始檔。

## 遊玩
雙方各自正常進入遊戲，留在基地，先不要進入關卡、建立 Steam 房間或加入其他人的隊伍。
房主按 F8，確認 Local IP 和 Host UDP，按 Host 開放 120 秒。只在信任的區網使用，沒有房間密碼，同一網段第一個連入的玩家會占用名額。按 Close LAN 可提前停止等待。F8 或 X 只是隱藏面板。
另一人按 F8，在 Host IPv4 輸入房主目前的位址，UDP port 填房主顯示的數字（預設 7777），按 Join。F8 關閉面板。
請使用同一個有 IPv4 閘道的私有網段。訪客 Wi-Fi 可能隔離裝置。若面板沒有 IP，請確認網路設定。不要關閉防火牆或設定對外轉發。
切換連線會離開目前的單人場次。若連線失敗，請重新進入基地後重試。

## 還原
關閉遊戲，再按安裝步驟執行一次，出現 Already installed 時輸入 RESTORE 並按 Enter。
原始檔在遊戲資料夾 LAN-Backup-27486982\original.bin。若 Steam 已更新，請勿用舊備份覆寫新版，可使用 Steam 驗證檔案完整性。
本工具附上 C# 原始碼及 Mono.Cecil 授權。


### ZIP SHA-256

`a0f0bebe1f64b31790a9228cd7f9117f163058f7ca11a1a61516c6838afd5c7d`
