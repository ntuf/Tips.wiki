|操作|コマンド例|
|:--|:--|
|gitの初期設定||
|ユーザ名を設定|$ git config　--global user.name "[name]"|
|Eメールを設定|$ git config --global user.email "[email address]"   |
|リポジトリの作成|   |
|指定された名前を持つ新しいローカルリポジトリを作成|$ git init "[project-name]"|
|projectとそのバージョン履歴全体をダウンロード|$ git clone "[url]"|
|コミット|   |
|コミットすべての新規または変更されたファイルを一覧表示|$ git status|
|まだステージングされていないファイルの違いを表示|$ git diff|
|バージョン管理のためにファイルをスナップショット(ステージにあげる)|$ git add "[file]"|
|ステージとの差分を表示|$ git diff --staged |
|ファイルをアンステージしますが、内容は保存します|$ git reset "[file]"|
|ステージに上がっているファイルをコミットメッセージとともに記録します|$ git commit -m "[コミットメッセージ]"|
|ブランチ操作|   |
|新しいブランチを作成|$ git branch "[branch-name]"|
|$ git checkout "[branch-name]"|指定されたブランチに切り替えて作業ディレクトリを更新|
|$ git merge "[branch]"|指定されたブランチを結合し、作業ディレクトリを更新します。|
|$ git branch -d "[branch-name]"|指定されたブランチを削除します。|
|$ git rm "[file]"|作業ディレクトリからファイルを削除し、削除をステージングします|
|$ git rm --cached "[file]"|バージョン管理からファイルを削除しますが、ファイルをローカルに保存します|
|$ git mv "[file-original]" "[file-renamed]"|ファイル名を変更し、コミットの準備をします|
|$ git ls-files --other --ignored --exclude-standard|このプロジェクトのすべてで、無視されたファイルを一覧を表示します|
|新しいブランチを作成する|$ git branch "[branch-name]"|
|指定されたブランチに切り替えて作業ディレクトリを更新する |$ git checkout "[branch-name]"|
|指定されたブランチを結合し、作業ディレクトリを更新します。|$ git merge "[branch]"|
|指定されたブランチを削除します。|$ git branch -d "[branch-name]"|
|作業ディレクトリからファイルを削除し、削除をステージングします|$ git rm "[file]"|
|バージョン管理からファイルを削除しますが、ファイルをローカルに保存します|$ git rm --cached "[file]"|
|ファイル名を変更し、コミットの準備をします|$ git mv "[file-original]" "[file-renamed]"|
|このプロジェクトのすべてで、無視されたファイルを一覧を表示します|$ git ls-files --other --ignored --exclude-standard|
|変更されたすべてのファイルを一時的に保存する|$ git stash|
|最新の一時保存したファイルを復元する|$ git stash pop|
|一時保存したすべてのファイル一覧を表示する|$ git stash list |
|最後に一時保存したファイルを削除する|$ git stash drop|
|現在のgitの履歴を一覧表示する|$ git log|
|ファイルのバージョン履歴をリネームも含めて表示する|$ git log --follow "[file]"|
|2つのブランチ間の差分を表示します|$ git diff "[first-branch]...[second-branch]"|
|指定されたコミットのメタデータとコンテンツの変更を出力します。|$ git show "[commit id]"|
|[commit]の後にすべてのコミットを元に戻し、ローカルに変更を保存します|# git reset "[commit id]" |
|すべての履歴と変更を破棄します|# git reset --hard "[commit id]"|
|リモートリポジトリからすべての履歴をダウンロードする|$ git fetch "[origin]"|
|リモートリポジトリのブランチを現在のローカルブランチに結合する|$ git merge "[origin]"/"[branch]"|
|ブランチをすべてアップロードするローカルブランチはGitHubにコミットする|$ git push "[origin]" "[branch]"|
|リモートリポジトリの履歴をダウンロードし、変更を組み込む|$ git pull|
