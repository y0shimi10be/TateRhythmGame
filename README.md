# 「Will You Play the Music?」
## 概要

手が小さい人でも遊びやすい、シンプル操作でクラシカルな音楽を演奏する音楽ゲーム  

https://github.com/user-attachments/assets/5568308d-86b0-4c2d-93bf-84217e66613d

<table>
  <tr>
    <td align="center">
      <img width="500" height="279" alt="README_ScreenShot_RhythmMusicGame01" src="https://github.com/user-attachments/assets/5062ccff-e166-4022-8924-e10f4730d8da" />
    </td>
    <td align="center">
<img width="500" height="279" alt="README_ScreenShot_RhythmMusicGame04" src="https://github.com/user-attachments/assets/e9f7ebe9-9ef5-4a59-aaa1-3dbef00e51b7" />
    </td>
  </tr>
</table>  
<table>
  <tr>
    <td align="center">
<img width="333" height="186" alt="README_ScreenShot_RhythmMusicGame02_2" src="https://github.com/user-attachments/assets/8e1863af-790f-4459-b46a-3952092a9592" />
    </td>
    <td align="center">
<img width="333" height="186" alt="README_ScreenShot_RhythmMusicGame03" src="https://github.com/user-attachments/assets/df7b6d4d-bc4a-4382-85e9-a7e9f17b9c51" />
    </td>
    <td align="center">
<img width="333" height="186" alt="README_ScreenShot_RhythmMusicGame05" src="https://github.com/user-attachments/assets/09a116c9-5dc3-4336-88c6-2e1764f7e4e9" />
    </td>
  </tr>
</table>


## 制作者情報 <a id="author-info"></a>

| 項目 | 内容 |
|------|------|
| **制作者名** | 戸邉 良美 (とべよしみ) |
| **リポジトリ名** | TateRhythmGame |
| **GitHub URL** | https://github.com/y0shimi10be/TateRhythmGame |
| **作成日** | 2026/11/16～2026/12/21(随時更新中)|
| **Unity バージョン** | Unity 6（URP） |

---

## 使用技術
- 言語: C#
- フレームワーク: Unity
- その他: GitHub, Figma, Adobe Photoshop, Adobe Illustrator, Adobe Media Encoder

## なぜ作ったのか(動機・課題意識)
<table>
  <tr>
    <td align="center">
       <img width="500" height="333" alt="Presentation01" src="https://github.com/user-attachments/assets/55ebea92-0c2e-4dd0-9d49-b506a3d3bfd8" />
    </td>
    <td align="center">
     <img width="500" height="333" alt="Presentation02" src="https://github.com/user-attachments/assets/4953684a-ad86-4f00-8f4b-4ac69ff74ff3" />
    </td>
  </tr>
</table>  
スマートフォンの大型化に伴い、手が小さいと画面中央のノーツに指が届きにくいという課題が発生した。  

そこで、タップ箇所を画面の左右端に配置する設計にすることで、より多くの方が遊びやすいゲームを実現した。
  
## 起動方法
- Unityでこのプロジェクトを開き、Assets/ScenesのTitleSceneを開いて、再生ボタンを押す。　◎推奨     
- 次のunityroomのURLから起動する https://unityroom.com/games/will_you_play_the_music  
※プラットフォームの仕様上、PCブラウザからは問題なくプレイできますがスマートフォンではボタンが反応しづらい場合がございます     
  
## 動作確認済端末  
PC：Windows  
スマートフォン：iPhone15(unityroom)  
  
## 操作方法   
<img width="1100" height="160" alt="ImageHowToPC_NoShadow" src="https://github.com/user-attachments/assets/e39bf5cb-c2b6-4a5e-b9b2-59e204a9b9a1" />     
<img width="1100" height="160" alt="ImageHowToPhone_NoShadow" src="https://github.com/user-attachments/assets/f0212041-afa1-45c9-a314-58b522ebcca7" />     
    
　    
【PCブラウザ版】 画面右の判定ラインにノーツが到達した時に、    
- 通常ノーツ(金)：Spaceキーor左クリック   
- ダブルタップノーツ(透明)：Spaceキーor左クリック + Fキー   
    
【スマートフォン版】 画面右の判定ラインにノーツが到達した時に、   
- 通常ノーツ(金)：画面右の判定ラインをタップ   
- ダブルタップノーツ(透明)：画面右の判定ラインと、画面左のボタンを同時にタップ    
  
## 工夫した点・学んだこと 
- 譜面作成時、保守の属人化や外部ツールの仕様変更やリスクを避けるため、標準機能のTimeLineのみで実装した。  
- ノーツ設計時に継承を使うことで、変更に強い設計にした。    
- 画像Assetに対しアンカー設定や9スライス前提の素材制作等、様々な端末でも崩れにくいレイアウトや設計、流用しやすいAssetの構成を心掛けた。  
  
## 今後の課題
- 現在は「ノーツを少しずつ下へ動かす」という形式だが、  
フレームレート（FPS）の揺れや処理落ちが積み重なると、実際の曲のタイミングとノーツの位置がズレてしまうデメリットがある。  
なので「BPMや曲の再生時刻からノーツの位置を計算する」方式に修正予定  
- 譜面データの作成時にタップのタイミングが分かりやすいエディターの作成、  
曲データ作成時にJSONデータの読み込み/書き込みで作成出来る機能など、実務でのチームのニーズを踏まえた仕組みの実装  
- より簡潔なコード、より適切なオブジェクトへデータを持たせる等のリファクタリング  
- ハイスコア更新機能など、ユーザー体験をさらに高めるためのブラッシュアップ
　　
  
## 仕様素材・ライセンス  
■フォント  
キウイ丸（Kiwi Maru）　https://fonts.google.com/specimen/Kiwi+Maru
  
■BGM  
・Gemini(楽曲・ジャケット画像生成)  
・Unity Asset Store  
└Action Soundtrack MP3　https://assetstore.unity.com/packages/audio/music/orchestral/action-soundtrack-mp3-70362  
