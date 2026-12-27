# ディレクトリ構成（オニオンアーキテクチャ + DDD）

## 概要

- 層ごとに .NET プロジェクトを分け、`ProjectReference` で依存の向きを強制する。
- 各プロジェクト内は、DDD の概念（集約、ユースケース、機能など）ごとにフォルダを分ける。
- 依存の向き: `Presentation → Application → Domain → Primitives`、`Infrastructure → Application`（Presentation からも Infrastructure を参照し、DI の組み立てに使う）。

## プロジェクト構成

```
/app/api
├── api.slnx
├── src/
│   ├── Primitives/             # Api.Primitives（共通の基底型。参照なし）
│   ├── Domain/                 # Api.Domain（→ Primitives）
│   ├── Application/            # Api.Application（→ Domain）
│   ├── Infrastructure/         # Api.Infrastructure（→ Application）
│   └── Presentation/           # Api.Presentation（Microsoft.NET.Sdk.Web。→ Application, Infrastructure）
└── tests/
    ├── Api.Domain.Tests/
    ├── Api.Application.Tests/
    ├── Api.Infrastructure.Tests/
    └── Api.Presentation.Tests/
```

## 層ごとのフォルダ構成

### Primitives

- 共通の基底型を置く（`Entity` など）。
- 特定の集約に依存しない型だけを置く。

### Domain

- 集約（機能）ごとにフォルダを分ける。現在は `Users/`、`Circles/`。
- 集約フォルダ内に、集約ルート、値オブジェクト、ドメインサービス、Repository インターフェース、ドメイン例外、通知インターフェースをまとめる。

### Application

- 集約（機能）ごとにフォルダを分ける。現在は `Users/`、`Circles/`。
- 各機能フォルダ内に、ユースケースのサービス、`Command/`（入力）、`Exceptions/`（アプリケーション例外）を置く。
- 層全体の登録は `DependencyInjection.cs` にまとめる。

### Infrastructure

- `Persistence/` に、`DbContext`、`Configurations/`（EF Core 設定）、`Records/`（永続化用のレコード）、`Repositories/`（Repository 実装）を置く。
- `Migrations/` に EF Core のマイグレーションを置く。
- 層全体の登録は `DependencyInjection.cs` にまとめる。

### Presentation

- `Features/<機能名>/` に、機能ごとのコントローラーと、そのリクエスト・レスポンス DTO をまとめる。現在は `Features/Users/`。
- `Middlewares/` に、例外変換などの横断処理を置く。
- `Program.cs` でコンポジションルート（DI の組み立て）を行う。
- `Properties/` に起動設定を置く。

## 設計ルール

- Repository のインターフェースは Domain、実装は Infrastructure に置く。
- Application はユースケース単位でフォルダを分ける。
- Presentation の DTO は Application の DTO と分ける。
- Presentation は Infrastructure の具象クラスを直接 `new` しない（DI 経由で使う）。
- フォルダは必要になった時点で作る（使われていない層のフォルダを先に作りすぎない）。
- 機能（集約）フォルダは、Presentation・Application・Domain で同じ名前に揃える。

## 命名

- 横断的な要素のフォルダは `Middlewares` のように役割で名づける。
- フォルダと名前空間は一致させることを基本とする。
- 先頭に `_` を付けたフォルダ名は使わない（名前空間が読みにくくなるため）。

## 今後の候補（未作成）

- Application の `Ports/`（外部サービスのインターフェース）と Infrastructure の `External/`（その実装）は、外部連携が必要になった時点で作成する。
- Application の `Abstractions/`（時刻、現在ユーザーなどの共通インターフェース）は、必要になった時点で作成する。
- Presentation の `Requests/` や `Responses/` を機能フォルダから分けるかどうかは、DTO の数が増えた時点で判断する。現在は機能フォルダ内にまとめている。

## 現在の状態

- 5 つの src プロジェクト（Primitives を含む）と 4 つのテストプロジェクトは作成・登録済み。
- Domain、Application、Infrastructure は `Users` と `Circles` の機能フォルダを持つ。
- Presentation は `Features/Users/` と `Middlewares/` を持ち、`Program.cs` は DI の組み立てを行っている。
- テストは `tests/Api.Infrastructure.Tests/Users/` にある。
