# CardGame 개인 프로젝트

> C#과 Windows Forms를 학습하며 직접 만든 기억력 카드 맞추기 게임입니다. 같은 이미지의 카드 두 장을 찾아 모든 쌍을 맞추는 방식이며, 난이도별 최고 기록을 MySQL에 저장합니다.

## 프로젝트 정보

| 항목 | 내용 |
| --- | --- |
| 구분 | 개인 학습 프로젝트 (1명) |
| 기간 | 2026.07.30 ~ 2026.07.31 |
| 구현 | 카드 매칭과 난이도별 설정, 타이머와 입력 차단으로 중복 클릭 제어, 닉네임·난이도별 최고 기록 MySQL 저장 |
| 언어·프레임워크 | C#, .NET 6, Windows Forms |
| 데이터베이스 | MySQL 8, MySqlConnector 2.6.1 |
| 주요 학습 내용 | WinForms 이벤트, 동적 UI, Timer, 비동기 대기, 게임 상태 관리, DB CRUD |
| 현재 저장소 상태 | 게임·MySQL 연동·실행 안내까지 구현 완료 |

완성된 WinForms 소스코드와 카드 이미지, 새 컴퓨터용 MySQL 설치 스크립트 및 실행 안내문을 함께 제공합니다.

## 시연 영상

[![기억력 카드 맞추기 시연 영상](docs/demo-thumbnail.png)](docs/CardGame_Demo.mp4)

[▶ 1분 시연 영상 보기](docs/CardGame_Demo.mp4)

닉네임·난이도 선택부터 카드 미리보기, 짝 맞추기, MySQL 최고 기록 순위 조회까지 핵심 흐름을 약 1분으로 정리했습니다. 영상에는 한글 자막이 포함되어 있어 소리 없이도 확인할 수 있습니다.

## 만든 목적

Windows Forms의 기본 컨트롤을 단순히 배치하는 데서 끝내지 않고 다음 과정을 하나의 프로그램으로 구현하는 것이 목표였습니다.

- 사용자 입력을 받아 게임 설정 생성
- 난이도에 따라 카드 수와 화면 크기 변경
- 카드 이미지 무작위 선택과 배치
- 두 카드의 일치 여부와 게임 진행 상태 관리
- Timer를 이용한 미리보기와 플레이 시간 측정
- 게임 결과를 MySQL에 저장하고 순위로 표시

## 주요 기능

### 난이도 선택

| 난이도 | 카드 수 | 배열 | 시작 전 공개 시간 | 틀렸을 때 추가 시간 |
| --- | ---: | ---: | ---: | ---: |
| 쉬움 | 16장 | 4 × 4 | 4초 | 1초 |
| 보통 | 24장 | 4 × 6 | 7초 | 2초 |
| 어려움 | 30장 | 5 × 6 | 10초 | 2초 |

### 게임 진행

- 이미지 목록에서 필요한 수만큼 무작위로 선택합니다.
- 같은 `PairId`를 가진 카드 두 장을 만든 뒤 Fisher–Yates 방식으로 다시 섞습니다.
- 시작할 때 모든 카드를 일정 시간 공개한 뒤 뒷면으로 전환합니다.
- 한 번에 두 장만 선택할 수 있고, 같은 쌍이면 열린 상태를 유지합니다.
- 다른 쌍이면 추가 시간을 반영하고 0.65초 뒤 다시 뒤집습니다.
- 모든 쌍을 찾으면 플레이 시간과 시도 횟수를 보여줍니다.
- 게임 중 창을 닫으면 종료 여부를 다시 확인합니다.

### 기록과 순위

- 닉네임과 난이도별 최고 기록을 MySQL에 저장합니다.
- `(nickname, difficulty)`에 Unique 제약을 사용합니다.
- 같은 사용자가 같은 난이도를 다시 완료하면 `ON DUPLICATE KEY UPDATE`로 더 빠른 기록만 유지합니다.
- 쉬움·보통·어려움 기록을 각각 플레이 시간순으로 표시합니다.
- 메뉴에서 전체 기록을 초기화할 수 있으며 실행 전에 확인 창을 표시합니다.

### 화면 테마

- Purple
- Blue
- Dark

공통 색상과 버튼 스타일은 `UiTheme`에서 관리합니다.

## 프로그램 흐름

```text
Program.cs
   ↓
StartForm: 닉네임·난이도 선택, 게임 시작, 순위 조회, 테마 변경
   ├─ GameForm: 카드 생성·배치, 매칭 판정, 시간·시도 횟수 관리
   └─ RankingForm: 난이도별 최고 기록 표시

StartForm / RankingForm
   ↓
GameRecordRepository
   ↓
MySQL game_record 데이터베이스
```

## 프로젝트 구조

```text
CardGame/
├─ Program.cs
├─ StartForm.cs / StartForm.Designer.cs
├─ GameForm.cs / GameForm.Designer.cs
├─ RankingForm.cs / RankingForm.Designer.cs
├─ GameSettings.cs
├─ GameRecord.cs
├─ GameRecordRepository.cs
├─ UiTheme.cs
├─ Database/
│  └─ game_record_setup.sql
├─ docs/
│  ├─ CardGame_Demo.mp4
│  ├─ CardGame_Demo_Captions.srt
│  └─ demo-thumbnail.png
├─ Resources/
├─ Properties/
├─ recordsettings.example.json
├─ CardGame.csproj
└─ CardGame.sln
```

## 구현하면서 사용한 방법

- `TableLayoutPanel`에 난이도별 행·열과 `PictureBox`를 동적으로 생성했습니다.
- 각 `PictureBox.Tag`에 카드 상태 객체를 연결해 UI와 카드 정보를 대응시켰습니다.
- `Random.Shared`로 이미지 선택 순서와 전체 카드 순서를 섞었습니다.
- 두 장을 확인하는 동안 추가 입력을 막아 세 번째 카드가 눌리는 것을 방지했습니다.
- 틀린 카드는 `Task.Delay` 후 다시 뒤집어 화면이 멈추는 시간을 줄였습니다.
- 이미지 파일을 스트림으로 읽은 뒤 `Bitmap`으로 복사해 원본 파일 잠금을 해제했습니다.
- DB 쿼리는 매개변수를 사용해 닉네임·난이도·기록 값을 전달했습니다.
- 별도 Repository가 기록 저장·조회·전체 삭제 SQL을 담당하도록 분리했습니다.

## 현재 확인된 한계

- 게임 규칙과 화면 코드가 `GameForm`에 함께 있어 자동화 테스트가 어렵습니다.
- 실제 DB 접속 설정인 `recordsettings.json`은 Git에서 제외하며 예제 파일을 복사해 사용합니다.
- 닉네임 길이와 일부 입력값 검증이 DB 제약과 완전히 맞춰져 있지 않습니다.
- 기록 전체를 조회한 후 화면에서 정렬하므로 데이터가 많아질 때 비효율적입니다.
- 자동화 테스트가 없고 현재는 수동 실행으로 동작을 확인합니다.
- 빠른 시연과 DB 저장 확인을 위한 숨겨진 완료 버튼이 포함되어 있습니다.
- 사용 중인 캐릭터 이미지의 출처와 재배포 권리를 공개 전에 확인하거나 직접 제작한 이미지로 교체해야 합니다.

## 이후 개선할 수 있는 부분

1. DB 계정과 비밀번호를 별도 사용자 설정으로 관리
2. 이미지 라이선스 확인 또는 직접 제작한 카드 이미지로 교체
3. 매칭 규칙과 게임 상태를 UI에서 분리하고 단위 테스트 추가
4. .NET 8 이상으로 업그레이드
5. 게임 규칙과 DB 기능에 대한 자동화 테스트 추가
