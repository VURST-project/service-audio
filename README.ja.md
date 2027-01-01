# VURST Audio Service
SDKのaudio.level機能を実装するUPM。Unityマイクドライバーによるローカル音量を型付きパイプラインへ渡す。TryStartまで録音しない。Stop/Disposeで解放。録音保存・通信なし。LipSyncゲインとVRM表情反映はホスト側。実マイク検証はホストのGPUスモークテストとは別に実施する。

## ライセンス
MIT。 [LICENSE.md](LICENSE.md)を参照。
