OSI階層モデル<br>
OSI参照モデル<br>
<br>
アプセトネデブ  Up瀬戸寝デブ<br>
<br>
・アプリケーション層(L7)<br>
アプリケーション層のプロトコルの例：DHCP,DNS,FTP,HTTP,LDAP,MIME,NFSSDP,SMTP,SOAP,SSH,TELNET,などたくさん<br>
<br>
・プレゼンテーション層(L6)<br>
プレゼンテーション層のプロトコルの例：（ほとんど聞いたことがない）<br>
<br>
・セッション層(L5)<br>
データが流れる論理的な回路の確立や切断、回線状態などの管理方式が規定されている<br>
例：NetBIOS,など<br>
<br>
・トランスポート層(L4)<br>
データの送受信を行う端末どうしでデータが正しく手順を踏んで送り届けられたか、という管理と信頼性の確保のための方式<br>
トランスポート層のプロトコル例：UDP,TCP,DCCP,SCTP<br>
<br>
・ネットワーク層(L3)<br>
異なるネットワーク間の通信。通信相手を識別するためにIPアドレスの割り当てを行う<br>
ネットワーク層のPDU（protocol data unit）は、パケット<br>
例：IPv4/IPv6,IPSec,IPX,RIP,OSPF,DDP<br>
<br>
・データリンク層(L2)<br>
回線やネットワークで物理的に繋がれた二台の機器の間でデータの受け渡しを行うもの<br>
データリンク層のプロトコル例：イーサネット,IEEE 802.11無線LAN<br>
<br>
・物理層(L1)<br>
ケーブルや電磁波などの伝送媒体上で電気信号や光信号の形でデータを送受するための方法や手順が規定される<br>
物理層の規格例：LANケーブル規格,光ファイバ規格<br>
物理層の実装例：DSL,ADSL,ISDN,USB,PCIe,Wifi,Bluetooth,LTE,5G通信


<img src="OSI_BASE.gif" alt="" title=""><br>

https:/xxx/でリクエストした場合
SSL(L7〜L5),TCP(L4),IP(L3),MAC(L2)
<br>

<img src="OSI_BASE2.PNG" alt="" title=""><br>
<img src="OSI_AWS.PNG" alt="" title=""><br>

VPCがデータリンク層にあり、その上にソフトウェアルータを構築している。