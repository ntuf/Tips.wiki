Chainerで作るコンテンツ自動生成AIプログラミング入門ではLINUX環境で動かすのでLINUXが欲しかった。
これからはMacよりLinuxがくるかもしれないという考えもあって。

windowsとLinux系Ubuntuを動かすために
デュアルブートを考えたが、
https://qiita.com/yo_kanyukari/items/2a944a300db22482c696
WSL2使えるならデュアルブートは不要です。WSL2を使いましょう。

という記載があったのでWSL2を検討する。
https://ascii.jp/elem/000/004/007/4007561/
2020年03月29日 10時00分更新の記事。
まだらしい（2020/4/7現在）。春リリース予定らしい。もうちょっとということ。


https://www.geekfeed.co.jp/geekblog/wsl2-with-windows10-insider-preview-build
2019年9月現時点ではWSL2は「Windows 10 Insider Preview ビルド」でのみ提供されています。
そもそも「Windows 10 Insider Preview ビルド」は、将来安定板としてリリースされる予定の現在開発中の機能をいち早く入手する仕組みなので、安定性が失われるというトレードオフが生じます。
実際私もPreviewビルドをインストールしてwsl2を使ってから、これまでは起きなかった不具合でwindows自体が自動再起動するということを何度も経験しております。

Windows10 Insider Previewビルドで使えるらしい。

https://slacknotebook.com/os-dual-boot-is-a-bad-idea/
市販PCの性能向上と仮想化技術の普及により、OSのマルチブート化はむしろ時代遅れになりつつあると私は考える。
まだまだ発展途上ではあるがWSL (Windows Subsystem for Linux)といったツールの開発も行われているので今後どんどん不要になっていきそうだ。

20H1