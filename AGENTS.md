# NetTool 專案指引

## 提交與推送

完成變更後，執行相關測試，核對差異並只提交本次任務的檔案。自動將提交推送至 [goldshoot0720/NetTool](https://github.com/goldshoot0720/NetTool) 的目前工作分支，並確認遠端已收到該提交。

使用者要求發佈 Release 時，更新 `Directory.Build.props` 的版本，推送對應的 `vX.Y.Z` 標籤，並確認 GitHub Release 已提供 macOS 和 Windows 下載檔。

## 設計與工程

介面採用淺色科技風格。一般啟動只顯示主視窗，關閉主視窗時結束程式。設計或檢視介面時參考本機 `~/.agents/skills/hallmark/SKILL.md`，驗證視窗縮放與鍵盤操作。

依工程任務選讀 `~/.agents/skills/` 中相符的 AI Hero 技能。查詢函式庫、框架、SDK、API、CLI 或雲端服務用法時，先用 `npx ctx7@latest library` 取得官方專案 ID，再用 `npx ctx7@latest docs` 查詢相關概念。
