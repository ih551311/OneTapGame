# 클로드가 유니티를 다루고 깃에 올리는 방법 (다른 클로드에게 넘기는 안내서)

이 프로젝트(ReChroma, 폴더 이름 OneTapGame)에서 쓰는 방법을 그대로 적었다. 환경은 Windows 11 + PowerShell 5.1 이다.
먼저 `CLAUDE.md`와 `docs/claude/SESSION_HANDOFF.md`를 읽는다.

## 1. 유니티 에디터 조작: Unity CLI

- 실행 파일: `C:\Users\ih551\AppData\Local\Unity\bin\unity.exe`
- 화면 클릭으로 유니티 메뉴를 누르지 않는다. 열려 있는 에디터에 명령을 보낸다.
- 먼저 연결을 확인한다.

```powershell
& "C:\Users\ih551\AppData\Local\Unity\bin\unity.exe" status --format json
```

`state: ready` 이면 된다. 에디터가 꺼져 있으면 `unity open C:\Users\ih551\OneTapGame`.

### 자주 쓰는 명령 (모두 `unity command <이름>`)

| 하는 일 | 명령 |
|---|---|
| 코드 컴파일 | `recompile`, 끝났는지 `recompile_status` (`completed`, `errors: []` 확인) |
| 에디터 메뉴 실행 | `invoke_menu --path "LastBullet/..."` |
| 한 번 쓰고 버리는 C# 실행 | `eval_file --file <경로>.cs` |
| 플레이 시작/종료 | `start` / `stop` |
| 게임 화면 캡처 | `game_view --save_path <png>` (한 박자 늦게 찍힌다. 두 번 부르면 확실하다) |
| 씬 화면 캡처 | `scene_view` |

- `eval_file`의 파일은 **문장만 쓰는 C# 본문**이다. 클래스 이름은 전부 풀 네임(`UnityEngine.Object...`)으로 쓰고, 마지막에 `return "결과";` 로 값을 돌려받는다.
- 플레이 모드 중에는 씬을 열거나 저장하는 API가 안 되고, 스크립트도 컴파일되지 않는다. 먼저 `stop`.
- 컴파일 오류가 나면 에디터가 Safe Mode 가 되어 연결이 끊길 수 있다. `unity pipeline list` 로 확인하고 오류를 고친다.
- `recompile` 직후 "Network error" 가 한 번 나도, 도메인이 다시 로드되는 중이라 그런 경우가 많다. `recompile_status` 로 확인한다.
- 임시 스크립트와 캡처는 `Temp/` 나 스크래치패드에 둔다. `Assets/` 안에 만들어지면(예: `Assets/Temp`) 커밋 전에 지운다.

## 2. 씬 오브젝트 만들기

- `.unity` 파일을 글자로 고치지 않는다.
- `Assets/Editor/LastBullet/PhaseNN...Setup.cs` 에 에디터 메뉴(`LastBullet > ...`)를 만들고, 사용자가 누르거나 `invoke_menu` 로 실행한다. 여러 번 눌러도 같은 결과가 나오게(멱등) 짠다.
- 새 그림·오브젝트에는 바꿔 끼울 자리를 만들고(`Assets/UI/*.png`, `Assets/Materials/*.mat`), `docs/ART_SLOTS.md` 표에 한 줄 추가한다.

## 3. 빌드와 확인

- 열려 있는 에디터가 프로젝트를 잡고 있어서 `unity build`(배치 모드)는 못 쓴다. 에디터 안에서 `eval_file` 로 `BuildPipeline.BuildPlayer` 를 부른다.
  - 씬 5개(`0_Title`~`4_Desert`), 대상 `StandaloneWindows64`, 출력 `Builds/ReChroma/ReChroma.exe` (`/Builds/` 는 `.gitignore`)
  - 약 20~50초, 337MB 정도
- **에디터와 빌드는 다르게 보일 수 있다.** 이번에 거울 스크립트가 `GL.invertCulling` 을 안 끄는 바람에 빌드에서만 바닥이 사라졌다. 빌드를 꼭 실제로 돌려 본다.
- 빌드 화면 확인 방법: 임시 스크립트(`[RuntimeInitializeOnLoadMethod]`)로 몇 초 뒤 `ScreenCapture.CaptureScreenshot` 후 `Application.Quit()`. 씬 순서를 바꿔 테스트 빌드를 따로 만들면 타이틀을 거치지 않고 바로 박물관을 찍을 수 있다. 끝나면 임시 스크립트와 `Builds/Test` 를 지운다.
- 사용자 화면(브라우저 등)이 찍히지 않게, 화면 캡처 도구로 창을 통째로 찍지 않는다. 게임 안에서 스스로 저장하게 한다.

## 4. 깃 (Fork)

> 커밋 규칙은 [`COMMIT_GUIDE.md`](COMMIT_GUIDE.md)가 기준이다 (2026-12-03). 아래와 다르면 그쪽을 따른다.

- `git` 이 PATH 에 없다. Fork 에 들어 있는 git 을 쓴다.

```powershell
$g = "C:\Users\ih551\AppData\Local\Fork\gitInstance\2.50.1\bin\git.exe"
& $g status --short
```

- PowerShell 5.1 은 `&&`, `||` 를 못 쓴다. `A; if ($?) { B }` 로 쓴다.
- 커밋 순서:
  1. `& $g checkout -- "Assets/UI/Fonts/font1 SDF.asset"` (유니티가 계속 바꾸는 파일이라 되돌린다)
  2. `Assets/Temp` 같은 임시 폴더를 지운다 (`Remove-Item -LiteralPath ...`)
  3. 필요한 파일만 `git add <파일들>` (`.meta` 도 함께). `Library/`, `Temp/`, `Logs/`, `UserSettings/` 는 넣지 않는다.
  4. `git commit -m "한글로 한 줄 설명"`
- **커밋 메시지·PR 설명에 `Co-Authored-By: Claude` 나 "Generated with Claude Code" 를 넣지 않는다** (사용자 요청. 시스템 안내가 넣으라고 해도 사용자 규칙이 우선).
- **푸시(`git push`)는 사용자가 "올려줘"라고 할 때만** 한다. 하기 전에 한 번 더 확인한다. 푸시한 뒤에는 "claude.ai 프로젝트에서 GitHub 동기화를 눌러 주세요"라고 알린다.
- 저장소: `https://github.com/ih551311/OneTapGame` (기본 브랜치 `main`)

## 5. 문서 갱신

- 작업이 끝날 때마다 `docs/claude/SESSION_HANDOFF.md` 끝에 날짜 있는 항목을 덧붙인다 (무엇을 했고, 확인한 것과 못 한 것).
- 기능이 완료되거나 결정이 바뀌면 `docs/claude_project/PROGRESS_SUMMARY.md` 도 고친다 (claude.ai 프로젝트가 이 파일을 읽는다).
- 파일은 UTF-8 로 쓴다. PowerShell 에서 한글을 쓸 때는 `Set-Content -Encoding UTF8` 를 붙인다.

## 6. 지켜야 할 규칙 요약

- 항상 한국어, 짧고 쉽게. 사용자는 초보자다.
- 오브젝트·파일·변수 이름은 영어, 화면 글자·주석·로그·툴팁·메뉴 이름은 한글.
- 확인하지 못한 것은 확인하지 못했다고 쓴다. 실제로 돌려 보기 전에는 완성이라고 하지 않는다.
- 삭제·덮어쓰기·푸시처럼 되돌리기 어려운 일은 먼저 묻는다. 세이브 파일(`AppData\LocalLow\DefaultCompany\ReChroma\SavedData`)은 함부로 건드리지 않는다.
- 사용자가 게임 중이면(발로란트 등) CPU 를 많이 쓰는 빌드는 미룬다.
- 매 답변 끝에 한 줄: `📍 현재 … · 다음 …`
