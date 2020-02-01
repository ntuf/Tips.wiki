●フレームワーク

RxSwift<br>
MVVM<br>
MVC<br>
MVP<br>
Clean Architecture（VIPER）<br>
Flux<br>
Redux<br>
Micro View Controller <br>

■RxSwiftってなに？<br>
非同期イベントを受け取るための枠組み」を提供してくれるライブラリ<br>
https://qiita.com/usamik26/items/444d6dd7386b2949c06b<br>

■なぜMVCから脱却したいのか?<br>
ViewControllerの肥大化<br>
いわゆるFatViewController / MassiveViewController<br>
iOSアプリではController≒ViewController<br>
→View要素とController要素の2つの持つため、役割がわかりづらくなってしまう<br>
テストが書きづらい依存関係が絡み合ってモックとか作れない<br>

各階層の役割がなんなのかを比較してみる<br>


■
と思ったがSwiftUIでフレームワークそのものの存在が要らなくなったりしていないか？<br>
swiftUIで何ができるかの概要を確認してみる<br>




SwiftUIhttps://qiita.com/tamadeveloper/items/3ea2696333725735fee8<br>
従来のModel-View-Controller（MVC）のアーキテクチャにも影響がありそうです。MVCにおけるコントローラーの役割のひとつにモデルとビューの同期がありますが、SwiftUIでは前述の仕組みでこれが自動的に行われるからです。<br>

Combineフレームワーク<br>
また現在はdelegateやtarget-action, key-value-observingなどに混在している非同期処理も、Combineフレームワークを使うことによって一連の流れにまとめることができる<br>

・target-action<br>
Cocoa Touch ではイベント処理については Objective-C の API であるターゲット・アクション (target-action) を利用しています<br>
target-action では、Window イベントが発生した時に、どのオブジェクトのどのメソッドを呼び出すかを指定します。<br>

・key-value-observing(KVO)<br>
　プロパティーの値の変化を通知してくれる仕組み<br>
https://fortee.jp/iosdc-japan-2019/proposal/397c4fa6-1ae5-46ec-b069-472b6bd69d5f<br>
SwiftUI が登場し、Clean Architecture をもう一度見直すチャンスがやってきました。<br>

https://note.com/masa7351/n/n22a327124497<br>
「SwiftUIアプリ設計をReduxを使って開発する(Reduxの特徴をおさらいする)」SwiftUI + Combine Framework の発表は、MVCからMVVMへのAppleから開発者に向けて、「2年後には、開発のメインストリームがMVVMに移るからしっかり勉強しておいてね」といったメッセージのように感じました。MVC一択脳の方は、MVVM脳を構築する必要がありますMVVMの記事を書こうとも考えましたが、既に世の中にSwiftUIを使ったMVVMの良質な記事をいくつか目にするのでそれは見送ります。<br>

https://qiita.com/shintax/items/6dcf6537cac81bb85d56<br>
「Combineフレームワーク と RxSwift その１」<br>
Combineフレームワークは<br>
大枠ではRxSwiftのネイティブ実装といっても良い<br>

⇨SwiftUi には何がいいのかいろいろ言われていて何がいいのかわからん