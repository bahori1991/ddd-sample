# ディレクトリ構成（オニオンアーキテクチャ + DDD）

## 概要

- 層ごとに .NET プロジェクトを分け、`ProjectReference` で依存の向きを強制する。
- 各プロジェクト内は、DDD の概念（集約、ユースケース、機能など）ごとにフォルダを分ける。
- 依存の向き: `Presentation → Application → Domain`、`Infrastructure → Application`（Presentation からも Infrastructure を参照し、DI の組み立てに使う）。

## プロジェクト構成

```
/app/api
├── api.slnx
├── src/
│   ├── Domain/                 # Api.Domain（参照なし）
│   ├── Application/            # Api.Application（→ Domain）
│   ├── Infrastructure/         # Api.Infrastructure（→ Application）
│   └── Presentation/           # Api.Presentation（Microsoft.NET.Sdk.Web。→ Application, Infrastructure）
└── tests/
    ├── Api.Domain.Tests/
    ├── Api.Application.Tests/
    ├── Api.Infrastructure.Tests/
    └── Api.Presentation.Tests/
```

## 層ごとのフォルダ（提案）

```
src/
├── Domain/
│   ├── Shared/                 # 共通の基底型（Entity 基底、ValueObject 基底、IDomainEvent）
│   ├── Users/                  # 集約ごとにフォルダを分ける例
│   │   ├── User.cs             # Aggregate Root
│   │   ├── UserId.cs           # Value Object
│   │   ├── Email.cs            # Value Object
│   │   ├── UserRegistered.cs   # Domain Event
│   │   └── IUserRepository.cs  # Repository インターフェース（実装は置かない）
│   ├── Services/               # 複数の集約にまたがるドメインサービス
│   └── Exceptions/             # ドメイン例外
│
├── Application/
│   ├── Users/
│   │   ├── RegisterUser/       # ユースケースごと（Command、Handler、Result）
│   │   └── GetUser/            # Query 側
│   ├── Ports/                  # 外部サービスのインターフェース（メール送信など）
│   └── Abstractions/           # 時刻、現在ユーザーなどの共通インターフェース
│
├── Infrastructure/
│   ├── Persistence/            # DbContext、Repository 実装、マイグレーション
│   ├── External/               # Ports の実装（外部 API クライアント）
│   └── DependencyInjection.cs  # 各層の登録をまとめる拡張メソッド
│
└── Presentation/
    ├── Users/                  # 機能ごとに Controller（または Endpoint）
    ├── Requests/               # 入力 DTO
    ├── Responses/              # 出力 DTO
    ├── Middleware/             # 例外変換などの横断処理
    └── Program.cs              # コンポジションルート（DI 組み立て）
```

## 設計ルール

- Repository のインターフェースは Domain、実装は Infrastructure に置く。
- Application はユースケース単位でフォルダを分ける。
- Presentation の DTO は Application の DTO と分ける。
- Presentation は Infrastructure の具象クラスを直接 `new` しない（DI 経由で使う）。
- フォルダは必要になった時点で作る（Shared、Services などを先に作りすぎない）。

## 命名

- 共通フォルダは `Shared` とする（`_Shared` は名前空間が `Api.Domain._Shared` になり読みにくいため採用しない）。

## 現在の状態

- 4 つの src プロジェクトと 4 つのテストプロジェクトは作成・登録済み。
- 層の内部フォルダ（Shared、Users など）は未作成。
- `Presentation/Program.cs` は動作確認用のサンプルのまま。
