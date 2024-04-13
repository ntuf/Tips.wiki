■特徴<BR>
・関数型言語<BR>
　C#のLinqも関数型<BR>
　　高階関数を用いたデータ処理における主要な機能は次の 5 つ<BR>
　　　逐次処理(each)<BR>
　　　写像(map)<BR>
　　　フィルター(filter)<BR>
　　　並び替え(sort)<BR>
　　　畳み込み(fold)<BR>
　　LINQ の魅力は Ruby や関数型プログラミングでよく使われる 高階関数を使ったデータ処理<BR>
　関数型言語は オブジェクト指向より短いコードで書ける<BR>
　関数型言語が 配列などのコレクションを高階関数を使って処理できる機能を持っているから<BR>
・JVM(Java Virtual Machine )で動く<BR>
・javaをやっているとスキルの移行をしやすい<BR>
・サービス<BR>
　国内<BR>
　・SmartNews<BR>
　・Chatwork<BR>
　海外<BR>
　・Twitter<BR>
　・Linkdin（リンクトイン）世界最大のビジネス特化型SNS<BR>
　企業<BR>
　ドワンゴ<BR>
　ビズリーチ<BR>
　サイバーエージェント<BR>
<BR>
■環境構築<BR>
JavaJDKのインストール<BR>
<BR>
インストール確認<BR>
$ java -version<BR>
<BR>
sbtをインストール<BR>
$ brew install sbt<BR>
<BR>
インストール確認<BR>
$ sbt sbtVersion<BR>
<BR>
■ Eclipseでscalaをやりたい<BR>
EclipseでScala始めました。<BR>
https://pandanote.info/?p=1798<BR>
・Eclipseのインストール<BR>
・Scala IDE for Eclipseを追加する<BR>
　・Eclipseを起動<BR>
　・「Scala IDE for Eclipse」のページにアクセスし”update sites”のリンククリック<BR>
　・アップデート用のURLとして記載されているURLをコピー<BR>
　・Eclipseのワークベンチのメニューバーから「Help」→「Install New Software」を選択<BR>
　・Work with:にURLをペースト<BR>
　・インストール可能なソフトウェアの一覧がInstallウィザード上に表示されますので、<BR>
　　「Select All」ボタンを押してすべてのソフトウェアを選択後、「Next」ボタンを押します。<BR>
　・「Install Detail」ページが表示されますので、「Next」ボタンを押します。<BR>
　・「Review Licences」ページが表示されますので、「I accept the terms of the license agreements」のラジオボタンをチェックして、<BR>
　　「Next」ボタンを押します。すると、Installウィザードが消えて、インストールが開始されます。<BR>
　・インストールが完了すると、Eclipseの再起動を促すポップアップが表示されますので、「Restart Now」ボタンを押します。<BR>
　　Eclipseの再起動後、Eclipseのワークベンチのメニューバーから「File」→「New」→「Project」を選択します。<BR>
　　すると、「New Project」ウィザードの「Select a wizard」ページが表示されますので、<BR>
　　「Scala Wizards」が追加されていれば、インストールは成功です。


