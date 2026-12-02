# 내 그림 넣는 곳 (아트 슬롯)

게임에 나오는 그림과 겉모습은 모두 아래 파일 중 하나로 정해진다.
지금 들어 있는 것은 **임시 그림**이다. 직접 그린 것으로 바꾸면 게임에 바로 반영된다.

## UI 그림 바꾸기 (PNG)

1. 그림을 PNG로 저장한다. 배경은 **투명**으로 둔다.
2. `Assets/UI/` 폴더에 **같은 파일 이름으로 덮어쓴다.**
3. 유니티 창을 클릭하면 자동으로 바뀐다.

- 그림 색이 그대로 나온다. 유니티에서 색을 덧칠하지 않는다.
- 크기는 아래 "권장 크기"보다 크게 그려도 된다. 비율은 유지된다.

| 파일 | 어디에 나오나 | 권장 크기 | 비고 |
|---|---|---|---|
| `Assets/UI/Crosshair.png` | 화면 가운데 조준점 | 64×64 | 가운데가 정확히 조준 위치 |
| `Assets/UI/HealthBar_Back.png` | 체력바 배경 (왼쪽 아래) | 256×32 | 화면에서는 400×40으로 보인다 |
| `Assets/UI/HealthBar_Fill.png` | 체력바 채움 | 256×32 | 체력만큼 왼쪽부터 채워진다. 배경 테두리 안쪽에 맞게 그린다 |
| `Assets/UI/HealthBar_Gain.png` | 처치 회복으로 체력이 찰 때 체력바에서 늘어난 만큼을 1초쯤 다른 색(연두)으로 보여 주는 채움. 체력바 채움(Fill) 바로 뒤에 놓이는 `HealthBar/HealGain` | 256×32 | 채움과 같은 크기·모양으로 그린다 |
| `Assets/UI/StageClear.png` | 스테이지 클리어 문구 (화면 가운데) | 1024×256 | 화면에서는 800×200 안에 비율 유지 |
| `Assets/UI/Popup_Panel.png` | 팝업 창 배경 | 128×128 | **9-slice**, 모서리 32px. 창 크기 900×560으로 늘어난다 |
| `Assets/UI/Button_Normal.png` | 버튼 (보통) | 96×96 | **9-slice**, 모서리 24px. 모든 버튼이 같이 쓴다 |
| `Assets/UI/Button_Highlighted.png` | 버튼 (마우스 올림) | 96×96 | 9-slice 24px |
| `Assets/UI/Button_Pressed.png` | 버튼 (누름) | 96×96 | 9-slice 24px |
| `Assets/UI/Button_Disabled.png` | 버튼 (잠김) | 96×96 | 9-slice 24px |
| `Assets/UI/Button_Close.png` | 팝업 닫기 (X) | 64×64 | |
| `Assets/UI/Paint_Panel.png` | 그림판 창 배경 (9-slice, 모서리 40) | 128×128 | 크림색 둥근 사각형 |
| `Assets/UI/Paint_Toolbar.png` | 왼쪽 도구 막대 (9-slice, 모서리 28) | 96×96 | |
| `Assets/UI/Paint_Tool_Pen1~4.png` | 펜 굵기 2/5/10/20px 버튼 그림 | 96×96 | 굵기를 알아볼 수 있게 |
| `Assets/UI/Paint_Tool_Eraser.png` | 지우개 버튼 그림 | 96×96 | |
| `Assets/UI/Paint_Tool_Selected.png` | 고른 도구 표시 테두리 | 96×96 | 선택된 버튼 위에 겹침 |
| `Assets/UI/Paint_CanvasFrame.png` | 종이 테두리 (9-slice, 모서리 24) | 128×128 | 정사각형 고정 |
| `Assets/UI/Paint_Color_<색>.png` (9장) | 색 고르는 물감 덩어리 (Red…Black). 2026-11-26 갈색 테두리 + 광택으로 새로 그림 | 128×128 | 색 이름은 `PaintColor`와 같게 |
| `Assets/UI/Paint_Color_Selected.png` | 고른 색 표시 테두리 | 80×80 | |
| `Assets/UI/Paint_Button_Cancel_*.png`, `Paint_Button_Done_*.png` | 취소/완성 버튼 (Normal·Highlighted·Pressed, 완성만 Disabled 추가) | 96×96 | 9-slice 모서리 32 |
| `Assets/UI/FrameProgress_Panel.png` | 화면 위 가운데 진행도("서로 다른 작품 3 / 9")의 배경 판. 글자와 숫자는 그림이 아니라 TextMeshPro(font1 SDF)라서 이 그림만 바꾸면 된다 (`Canvas/FrameProgress`의 자식 `Label`, `Count`가 글자) | 128×128 | **9-slice**, 모서리 24px |
| `Assets/UI/Scrollbar_Track.png`, `Scrollbar_Handle.png` | 그림 목록 스크롤바의 길(어두운 반투명)과 손잡이(크림색, 갈색 테두리). 둥근 사각형 9-slice(모서리 12px) | 48×48 | 타이틀 `GalleryPopup`, 미술관 `GalleryPopup`·`FramePickerPopup`의 `Panel/Scroll/Scrollbar` |
| `Assets/UI/Profile_Empty.png` | 프로필 사진이 없을 때 보이는 빈 사람 모양 (회색 배경 + 머리·어깨) | 256×256 | 타이틀 `ProfileCard`·`ProfilePopup`의 `Empty` |
| `Assets/UI/Profile_NamePlate.png` | 프로필 카드 아래 닉네임 이름표 배경 (둥근 사각형 9-slice, 모서리 12px) | 96×96 | 타이틀 `ProfileCard/NamePlate` |
| `Assets/UI/Input_Background.png` | 닉네임 입력 칸 배경 (어두운 칸 + 밝은 테두리, 9-slice 12px). 입력 글자는 TextMeshPro 한글 글꼴 `font1 SDF` | 96×96 | 옵션의 `NicknameInput` |
| `Assets/UI/Hud_Panel.png`, `Hud_Name.png`, `Hud_Photo.png` | 화면 왼쪽 위 프로필 패널(`HudProfile`): 어두운 판 `Hud_Panel`(9-slice 20px) 안에 큰 정사각형 사진(금색 얇은 테두리 `Hud_Photo` 10px, 빈 사람 모양은 `Profile_Empty.png`)과 조용한 어두운 이름 칸 `Hud_Name`(14px). 전투 맵은 패널 맨 아래에 체력바(`HealthBar`)가 가로로 놓인다 | 96×96, 96×96, 64×64 | 미술관·숲·성 마을·사막 `Canvas/HudProfile`. (2026-11-06) `Hud_Name`은 베이지 종이 쪽지 + 갈색 글자로 바꿨다(메뉴 Phase 78) |
| `Assets/Audio/Museum/Door_Open.wav`, `Door_Close.wav` | 미술관 장롱 문이 열릴 때(삐걱)·닫힐 때(쿵) 소리. 임시로 합성한 소리라 같은 이름으로 덮어써서 바꿔 끼운다 (`WardrobeDoors`) | 열기 약 1초, 닫기 약 0.5초, 모노 | `1_Museum/MuseumHall/Decor/Wardrobe_*` |
| `Assets/UI/Hud_Panel_L.png` | 전투 맵 왼쪽 아래 상태창의 L자 배경 (왼쪽은 사진 높이까지, 오른쪽 위는 비어 있고 닉네임 칸 아래부터 가로로 길게). 크기 고정이라 9-slice가 아니다. 사진 테두리는 `Hud_Photo.png`, 닉네임 칸은 `Hud_Name.png`, 체력바는 `HealthBar_*.png` | 440×218 | 전투 맵(숲·성 마을·사막) `Canvas/HudProfile`. 사진 자리 (14,14) 150×150, 닉네임 칸 (176,114) 250×50, 체력바 (14,176) 412×28 |
| `Assets/Textures/Heal_Sparkle.png`, `Assets/Audio/Heal/heal_01.wav`, `heal_02.wav` | 적을 처치해 체력이 찰 때 효과: 종소리(`Player/HealSound`, 둘 중 무작위, 코드로 합성한 임시 소리라 바꿔 끼울 수 있다). 플레이어 주위 반짝이(`HealParticles`, 재료 `Heal_Sparkle` + 머티리얼 `HealParticle.mat`)는 지금 꺼 둠. 화면 가장자리 번쩍은 없앴다 | 64×64, 1.3초 wav | 숲·성 마을·사막 |
| `Assets/Audio/Footsteps/footstep_01~08.wav`(풀), `sand_01~06.wav`(모래) | **적 발소리**: 플레이어 발소리와 같은 소리를 적 프리팹의 `Footsteps` 오브젝트(3D, 직선 감쇠 3~18m, `EnemyFootsteps`)가 쓴다. 적마다 크기·음높이가 다르다(돌진형 묵직, 작은 분열체 가볍게). 다른 소리로 바꾸려면 `EnemyFootsteps`의 Grass Clips·Sand Clips 칸에 끼운다 | `Prefabs/Enemy_Charger·Splitter·SplitterMini·Thrower`의 `Footsteps` |
| `Assets/UI/Vignette_Hit.png` | 맞았을 때 번쩍이는 화면 가장자리 빨간 테두리 (가운데는 투명, 가장자리일수록 진함. 화면 전체로 늘려 씀) | 256×256 | 숲·성 마을·사막 `Canvas/HitFeedback/Flash` |
| `Assets/UI/Vignette_LowHealth.png` | 체력이 낮을 때(35% 아래) 계속 덮이는 진한 붉은 테두리 (가운데 투명) | 256×256 | `Canvas/HitFeedback/LowHealth` |
| `Assets/UI/PaintDrop_<Red|Orange|Yellow|Green|Blue|Purple|Pink|White|Black>.png` (9장) | 적을 잡으면 가방 아이콘으로 날아가는 물감 방울 (색마다 한 장, 눈물 모양, 2026-11-26 갈색 테두리 + 광택으로 새로 그림) | 128×128 | 숲·성 마을·사막 `Canvas/PaintCollect` (도착 지점은 가방 패널의 `Icon_Paint_*`) |
| `Assets/UI/Fonts/font1.ttf` + `font1 SDF.asset` | 글꼴 "이서윤체(LeeSeoyun)" (사용자가 넣은 파일). 한글 11,172자 모두 들어 있다. TextMeshPro 글자의 Font Asset 칸에 `font1 SDF`를 끼우면 그 글꼴로 나온다. 다른 글꼴을 넣으면 메뉴 `LastBullet/글꼴 에셋 만들기`로 같은 에셋을 만든다 | 모든 UI 글자가 이 글꼴이다 (TMP Settings의 기본 글꼴도 이것) |
| 에셋 `Assets/FreeWeaponSFX_v1.1/Handgun/Gunshots/*.wav` | 총소리: 사격 소리 변형 3개(`gunshot_01~03`)와 여운 2개(`tail_01~02`). 플레이어 사격은 Player의 `SfxPlayer`(소리 0.8, 2D, 여운 같이), 원거리 적 공격은 `Enemy_Thrower` 프리팹의 `SfxPlayer`(소리 0.3, 3D, 6~45m에서 멀수록 작게). 다른 소리로 바꾸려면 `SfxPlayer`의 Clips 칸에 끼운다 | `2_Forest`·`3_CastleVillage`·`4_Desert`·`1_Museum`의 Player, `Prefabs/Enemy_Thrower` |
| 에셋 `Assets/Free UI Click Sound Effects Pack/AUDIO/Wooden/*.wav` (3개) | 마우스 클릭 소리 (따뜻한 나무 소리 변형 3개, 소리 0.6, 2D). 총을 쏠 때(커서가 잠겼을 때)는 나지 않는다. 다른 소리로 바꾸려면 `ClickSound` 오브젝트의 `SfxPlayer` Clips 칸에 끼운다 | 모든 씬(`0_Title` `1_Museum` `2_Forest` `3_CastleVillage` `4_Desert`)의 `ClickSound` |
| 에셋 `Assets/VOiD1 Gaming - HALFTONE SFX PACK LITE/.../3. Movement/*.wav` | 플레이어 움직임 소리(발소리는 에셋 Footstep(Snow and Grass)에서 다듬은 것): 걷기·달리기는 맵마다 바닥이 다르다 — 숲·성 마을 `Assets/Audio/Footsteps/footstep_01~08.wav`(풀밭), 사막 `sand_01~06.wav`(모래, 코드로 만든 임시 소리), 미술관 `wood_*.wav`(나무 바닥, 코드로 만든 임시 소리). 걷기 0.5, 달리기 0.65·더 높게, 점프 `Assets/Audio/Jump/rustle_01~03.wav (옷자락 스치는 소리, 점프는 이것 + 바닥 발소리를 크고 낮게)`(코드로 만든 임시 소리: 툭 + 슉, 음높이 없음), 착지 `Bounce_2·3`, 회피(Q) `Jump_14·15`. 발소리는 걸은 거리(걷기 2.0m, 달리기 2.6m)마다 한 걸음. 소리를 바꾸려면 Player 아래 `MovementSfx`의 각 `SfxPlayer` Clips 칸에 끼운다 | 미술관·숲·성 마을·사막의 `Player/MovementSfx` |
| 에셋 `Assets/Models/Character/` (JellyFishGirl 모델 `Models/JellyFishGirl.fbx`, 재질 7개, 그림 `Textures/`, 동작 5개 `Animations/Mot_*.fbx`) + 프리팹 `Assets/Prefabs/PlayerCharacter.prefab` + 컨트롤러 `Assets/Animations/PlayerCharacter.controller` | **주인공 플레이어 모델** (임시. 나중에 3ds Max로 만든 모델로 바꿀 때는 Player 아래 `Model`만 교체하고 `PlayerAnimator`의 Animator 칸을 맞춘다). 동작: 대기·걷기·달리기(이동 속도 `Speed`로 전환)·사격·피격. 점프·회피 동작은 없다. 총구(`Muzzle`)는 모델의 총 앞(-0.3, 1.05, 0.75)에 둔다. 재질은 모델 전용 `Kurage_*` 7개(URP Lit) | 4개 씬의 `Player/Model` |
| 에셋 `Assets/PolyOne/Free Stickman/` (스틱맨 `Model/Free Pack - Stick Man.fbx`, 프리팹, 동작 `Animation/*.anim`) + 컨트롤러 `Assets/Animations/EnemyStickman.controller` | **적 2종(돌진형·원거리형)의 모양** (임시. 3ds Max 모델로 바꿀 때는 각 적 프리팹의 `Model`만 교체하고 `Head`·`Body`(맞는 부위 충돌)와 `EnemyAnimator`의 Animator 칸을 맞춘다). 크기 돌진형 1.25·원거리형 0.95배. 몸 색은 코드(`EnemyDrop`)가 적마다 "잡으면 주는 물감 색"으로 칠한다(재질 `Enemy_Charger/Thrower.mat`은 흰색 바탕). 동작: 대기·걷기·달리기·빨리 달리기를 이동 속도로 전환 | `Prefabs/Enemy_*.prefab`의 `Model` |
| 에셋 `Assets/FREE Adventure RPG Fantasy Game Music Pack/Core Gameplay/` 의 `Happy Clouds LOOP BPM110.wav`(타이틀, 0.35), `Harping On LOOP BPM98.wav`(미술관, 0.3) | 배경음악. 서서히 커지며 시작해 끝없이 되풀이. 다른 곡으로 바꾸려면 씬의 `BackgroundMusic`(MusicPlayer)의 Music 칸에 끼운다. 전투 맵에는 음악이 없다 | `0_Title`, `1_Museum`의 `BackgroundMusic` |
| `Assets/UI/StageTitle_<Forest|Castle|Desert>_<Day|Night>.png` (6장) | 맵 입장 안내의 맵 이름과 낮/밤 글자 "사막 · 밤" 등 | 640×96 | 안내 창 배경은 `Popup_Panel.png`, 아래 "얻는 물감" 줄은 `StageColors_*.png`를 같이 씀. 숲·성 마을·사막 씬의 `Canvas/MapIntro` |
| `Assets/UI/Arrow_Right.png` | 만드는 법 화살표 (재료 → 결과) | 96×64 | 오른쪽을 가리키게 그린다 |
| `Assets/UI/Title_Background.png`, `Title_Logo.png` | 예전 타이틀 배경·로고. 2026-12-02부터 쓰지 않음 (아래 캔버스 그림으로 바뀜) | | |
| `Assets/UI/Title_Canvas.png` | 타이틀 배경 (화면 전체): 흰 밑칠을 한 아마천 캔버스. `Canvas/Background` (Phase 108) | 1920×1080 | 화면 크기에 맞게 늘어난다 |
| `Assets/UI/Title_Swatches.png` | 제목 아래 물감 9색 붓 자국 줄. `Canvas/Logo`가 쓴다. 제목 글자는 그림이 아니라 `Canvas/TitleText`(TMP) | 1180×118 | 투명 배경 |
| `Assets/UI/Title_Stroke_Normal/Hover/Pressed.png` | 타이틀 메뉴 단추: 보통(투명)·마우스 올림(연한 붓질)·누름(진한 붓질) | 160×92 | 9-slice 테두리 40 |
| `Assets/UI/Title_Paper.png` | 프로필·최근 그림을 붙인 흰 종이 | 64×64 | 9-slice 테두리 14 |
| `Assets/UI/Title_Tape.png` | 종이를 붙인 마스킹테이프 (종이마다 자식 `Tape`) | 110×34 | 반투명 |
| (Phase 109, 2026-12-02) 공용 창·단추 그림 | `Popup_Panel`·`BagPanel`·`Hud_*`·`Slot_*`·`Gallery_*`·`Paint_Panel`·`Paint_CanvasFrame`·`Input_Background` 등은 종이 (창은 누런 미색, 화면에 늘 떠 있는 판은 더 어두운 오래된 종이), `Button_*`·`Paint_Button_*`는 회색 붓질 띠, `Button_Close`는 숯색 X, `Slider_*`·`Scrollbar_*`는 붓 띠, `Title_Canvas`·`Loading_Bg`는 베이지 도화지(같은 그림). `Profile_Empty`(빈 프로필 그림), `Skill_PaintBomb`(물감 폭탄 아이콘), `Title_Paper`도 이 메뉴가 다시 그린다. 크기·9-slice 테두리 값은 예전 그대로 | | 메뉴 `LastBullet > Phase 109 창과 단추를 종이 풍으로`를 다시 누르면 이 그림들을 다시 그려 덮어쓴다 (직접 그린 그림을 넣은 뒤에는 누르지 않기) |
| `Assets/UI/Slider_Background.png` | 슬라이더 바탕 | 128×32 | **9-slice**, 모서리 12px |
| `Assets/UI/Slider_Fill.png` | 슬라이더 채움 | 128×32 | **9-slice**, 모서리 12px |
| `Assets/UI/Slider_Handle.png` | 슬라이더 손잡이 | 64×64 | |
| `Assets/UI/Gallery_Selected.png` | 그림 보기에서 고른 그림 표시 (테두리) | 128×128 | **9-slice**, 모서리 24px. 가운데는 투명 |
| `Assets/UI/TitleFrame.png` | 타이틀 양쪽 액자 (빈 액자일 때 안쪽이 보인다) | 128×128 | **9-slice**, 모서리 32px. 화면에서는 정사각형 360×360, 그림은 안쪽 30px 안에 걸린다 |
| `Assets/UI/Gallery_Frame.png` | 그림 보기의 그림 한 칸 액자 | 128×128 | **9-slice**, 모서리 24px. 그림은 안쪽 26px 안에 들어간다 |
| `Assets/UI/BagPanel.png` | 전투 가방 표시 배경 (전투 중 오른쪽 위) | 128×128 | **9-slice**, 모서리 24px |
| `Assets/UI/Icon_PaperScrap.png` | 종이조각 아이콘 | 64×64 | |
| `Assets/UI/Icon_Paper.png` | 그림용 종이 아이콘 (미술관 창고 표시) | 64×64 | |
| `Assets/UI/Icon_Paint_Red.png` 외 8개 | 물감 아이콘 = 물감 튜브 (Red, Orange, Yellow, Green, Blue, Purple, Pink, White, Black). 2026-11-26 병 모양에서 갈색 테두리의 튜브로 새로 그림(종이 판 UI와 어울리게). 세 종류(튜브·덩어리·방울) 모두 `docs/claude/make_paint_icons.ps1`로 다시 만들 수 있다 | 128×128 | 색마다 한 장. 인벤토리·그림판에서도 같이 쓴다 |

글자는 모두 TextMeshPro 글꼴 `font1 SDF` 하나다. 글꼴을 바꾸려면 새 글꼴 에셋(`LastBullet/글꼴 에셋 만들기`)을 만들어 TMP Settings의 기본 글꼴과 각 글자의 Font Asset에 끼우면 된다.

UI는 모두 각 씬의 **`Canvas`** 오브젝트 아래에 있다. 위치나 크기는 Hierarchy에서 `Canvas` 안의 UI를 고르고 Scene 창(2D 보기)에서 끌어서 바꿀 수 있다.

## 오브젝트 겉모습 바꾸기 (머티리얼)

오브젝트마다 전용 머티리얼이 `Assets/Materials/`에 있다.

- **그림(텍스처)만 입히기:** 머티리얼을 클릭 → Inspector의 **Base Map** 왼쪽 네모 칸에 그림 파일을 끌어다 놓는다. Base Map 옆 색은 흰색으로 바꿔야 그림 색이 그대로 나온다.
- **모델로 바꾸기 (Phase 11):** 아래 "겉모습 오브젝트" 자리에 직접 만든 모델을 넣는다. 기능 스크립트는 위쪽 오브젝트에 있어서 영향이 없다.

| 머티리얼 | 쓰는 곳 | 겉모습 오브젝트 (모델 교체 자리) |
|---|---|---|
| `Materials/Player.mat` | 주인공 | `Player/Body`, `Player/Front` |
| `Materials/Gun.mat` | 총 | `Player/Gun` (바꾸면 `Player/Muzzle`을 총구 끝으로 옮긴다) |
| `Materials/Enemy_Charger.mat` | 돌진형 적 (회색 조각상) | 프리팹 `Prefabs/Enemy_Charger`의 `Body`, `Head` (Hitbox 콜라이더 크기도 맞춘다) |
| `Assets/3Dmake/BULIT.fbx` (탄환 모델, 재질은 모델 안에 들어 있음) | 지금은 게임에 쓰지 않는 보관용 탄환 모델 (예전 "바닥에 떨어진 탄환"). 나중에 탄피나 탄약 아이콘에 쓸 수 있다 | - |
| `Materials/Tracer.mat` | 탄도선 | `Player/BulletTracer` |
| `Materials/ImpactMarker.mat` | 맞은 자리에 0.4초 보이는 점 | 프리팹 `Prefabs/ImpactMarker`의 `Model` (총 `AutoGun`의 `Impact Marker Prefab`) |
| `Materials/Ground.mat` | 바닥 | `Ground` |
| `Assets/3Dmake/Untitled.fbx` (포털 모델, 재질 Portal_walnut·brass·brassDark·dark·carpet은 모델 안에 들어 있음) + `Materials/PortalMirror.mat` | 미술관 전투 장소 이동 장치 (거울 포털 문). 거울 면은 3ds Max용 셰이더라 URP에서 투명해서 `PortalMirror.mat`로 바꿨고, 이 머티리얼은 블랙홀 셰이더(`Assets/Shaders/BlackHole.shader`, 2026-11-26)를 쓴다: 가운데는 까만 구멍, 둘레 빛이 소용돌이치며 빨려 들어간다. 빛 색 `Glow Color`·`Hot Color`, 구멍 크기 `Core Size`, 빨려 드는 빠르기 `Pull Speed`, 감김 `Twist`, 밝기 `Brightness`는 머티리얼에서 고친다. (예전 거울 반사는 `PlanarMirror`·`PlanarMirror.shader`로 남아 있지만 씬에서는 쓰지 않는다) 모델을 바꿀 때는 `StageMap/Portal`만 바꾸고, 충돌(BoxCollider)은 `StageMap`에 있다 | `1_Museum` 씬의 `StageMap/Portal` |
| `Assets/3Dmake/paper.fbx` (종이 복원 작업대 모델, 재질 Restoration_* 10종은 모델 안에 들어 있음) | 미술관 종이 합성대 (서랍 달린 작업대 + 종이 압착기, 종이조각 5개 → 그림용 종이 1장). 서랍 쪽이 플레이어 시작 자리를 향한다. 모델을 바꿀 때는 `PaperCraftTable/Press`만 바꾸고, 충돌(BoxCollider)은 `PaperCraftTable`에 있다 | `1_Museum` 씬의 `PaperCraftTable/Press` |
| `Assets/3Dmake/canvas.fbx` (이젤 모델, 재질 Gallery_cream·edge·walnut·brass·dark는 모델 안에 들어 있음) | 미술관 그림 그리는 곳. 그림 쪽(캔버스)이 플레이어 시작 자리를 향한다. 모델을 바꿀 때는 `PaintWorkbench/Easel`만 바꾸고, 충돌(BoxCollider, 1.08×1.61×0.63m)은 `PaintWorkbench`에 있다 | `1_Museum` 씬의 `PaintWorkbench/Easel` |
| `Materials/PaintBurst.mat` | 처치 때 터지는 물감 방울(작은 공 입자, 색은 떨어뜨린 물감 색으로 코드가 입힌다) | 프리팹 `Prefabs/PaintBurst`의 ParticleSystem (공 모양은 Renderer의 Mesh) |
| `Materials/PaintSplat.mat` | 처치한 자리 바닥에 남는 물감 자국(납작한 원, 약간 젖은 느낌, 색은 코드가 입힌다) | 프리팹 `Prefabs/PaintBurst`의 `Puddle` |
| `Assets/PolyOne/Free Gun/Prefabs/SM_Ak47.prefab` (AK47 모델: 몸통 `AK47_Body`, 탄창 `Ak47_Magazine`, 총알 `AK47_Bullet`) + `Materials/Ak47.mat` (에셋 팩의 색 그림 `T_PropsFreeGun_BaseColor.png`가 든 재질을 복사) | **총 모양 = AK47** (2026-11-04 사용자 요청). 3인칭: `R.Hand/ThirdPersonGun/Ak47`, 1인칭: `Main Camera/FirstPersonGun/Model/Ak47Holder/Ak47`. 총구가 +Z가 되게 Y 90도 돌려 붙였고 3인칭 1.6배·1인칭 1.15배. 재장전 모션은 `Ak47`의 `MagazineReloadMotion`(탄창이 아래로 빠졌다 새 탄창이 올라옴). 다른 총으로 바꿀 때는 `Ak47`만 바꾸고 `GripInModel`(손으로 쥘 점)을 Phase 61 메뉴에서 맞춘다 | 숲·성 마을·사막·미술관 |
| `Assets/Models/FirstPerson/FirstPersonArm_Skin.asset`, `FirstPersonArm_Outer.asset` + `Materials/FirstPersonArm_Skin.mat`, `_Outer.mat` | **1인칭 오른손·팔** (캐릭터의 오른쪽 어깨~손 부분을 총 쥔 자세로 떼어 낸 메시. 피부·소매 머티리얼은 캐릭터 것을 복사). 총과 함께 1인칭에서만 보인다. 손 모양을 직접 만든 모델로 바꿀 때: `Main Camera/FirstPersonGun/Model/Arm`의 `Skin`·`Outer` 메시와 머티리얼을 바꾼다 (손 가운데가 총 손잡이에 오도록, 팔은 화면 아래로 빠지게). 캐릭터 모델이 바뀌면 Phase 51 메뉴를 다시 실행한다 | 숲·성 마을·사막·미술관 `Main Camera/FirstPersonGun/Model/Arm` |
| `Materials/Enemy_Splitter.mat`, `Enemy_SplitterMini.mat` | 분열 적(큰 쪽)과 그 작은 분열체의 몸 (돌진형 재질을 복사한 흰색 바탕. 몸 색은 코드가 칠함) | 프리팹 `Prefabs/Enemy_Splitter`(1.2배), `Prefabs/Enemy_SplitterMini`(0.55배, 머리 충돌 더 작게)의 `Model` |
| `Materials/Enemy_Thrower.mat` | 원거리형 적 몸 (소형 조각, 갈색 돌) | 프리팹 `Prefabs/Enemy_Thrower`의 `Body`, `Head`. 돌이 나가는 자리는 `ThrowPoint` |
| `Materials/EnemyProjectile.mat` | 원거리형이 던지는 돌 | 프리팹 `Prefabs/EnemyProjectile`의 `Model` |
| `Textures/Museum/Museum_Floor_Planks.png` (512×512) | 오래된 미술관 **바닥 그림** (어두운 나무 판, 이어 붙여도 자연스럽게 반복). 임시 그림이라 직접 그린 것으로 덮어쓰면 된다 | `Materials/MuseumFloor_Old.mat` (2m마다 반복) → `1_Museum/MuseumHall/Shell/Floor` |
| `Textures/Museum/Museum_Wall_Panels.png` (512×512) | 오래된 미술관 **벽 그림** (어두운 판벽, 4m마다 반복) | `Materials/MuseumWall_Old_Long.mat`(긴 벽), `MuseumWall_Old_Short.mat`(짧은 벽) → `MuseumHall/Shell/Wall_*` |
| `Materials/MuseumCeiling.mat` | 미술관 천장 (어두운 나무색) | `MuseumHall/Shell/Ceiling` |
| `Materials/MuseumCarpet.mat` | 입구에서 액자 쪽으로 깔린 붉은 카펫 | `MuseumHall/Decor/Carpet` |
| `Materials/MuseumLampShade.mat`, `MuseumLampCord.mat` | 천장에 매달린 등의 갓(따뜻한 불빛, 발광)과 줄 | `MuseumHall/Lights/LampShade`, `LampCord` |
| 에셋 `Assets/Creation_Forge Projects/Old Furniture/**` (옷장·유리 탁자·옛날 의자 2종) | 미술관 가구 — 에셋 제공 그대로 (URP). 3ds Max 모델로 바꿀 때는 `MuseumHall/Decor` 아래 이름별(`Wardrobe_*`, `GlassTable`, `OldChair`, `StrawChair`)로 교체. 장롱 문은 `Wardrobe_*/Left`·`Right`(힌지) 아래 문이 붙은 구조여야 E로 열린다(`WardrobeDoors`, 메뉴 Phase 77). 모델을 바꾸면 이 구조와 메뉴를 다시 맞춘다 | `1_Museum/MuseumHall/Decor` |
| `Materials/CastleFloor.mat` | 성 마을 바닥(밝은 풀색 평면, 멀리 깔린 것도 같이 씀) | `3_CastleVillage/Environment/Ground/Floor`, `Backdrop/FloorFar` |
| `Materials/CastleRoad.mat` | 성 마을의 흙길과 마을 광장 바닥 | `Environment/Ground/Road`, `Plaza` |
| `Materials/CastleCourtyard.mat` | 성 안 돌바닥 | `Environment/Ground/Courtyard` |
| 에셋 `Assets/3D Cartoon Village/Materials/*.mat` (31개) | 성벽·탑·집·소품의 색별 머티리얼 (에셋 제공, URP로 변환). 모델을 3ds Max로 바꿀 때는 `Environment/Castle`, `Village`, `Field` 묶음별로 교체 | `3_CastleVillage/Environment` 아래 에셋 프리팹들 |
| `Materials/DesertFloor.mat` | 사막 바닥(모래색 평면, 멀리 깔린 것도 같이 씀) | `4_Desert/Environment/Ground/Floor`, `Backdrop/FloorFar` |
| 에셋 `Assets/Tiny Teacup Studio/Low Poly Desert Environment/Materials/Mat_01.mat` | 사막의 절벽·바위·선인장·고목 전부가 같이 쓰는 색 팔레트 머티리얼 (에셋 제공, URP로 변환). 색을 바꾸려면 `Palette.png`를 고친다 | `4_Desert/Environment` 아래 에셋 프리팹들 (`Cliffs`, `Rocks`, `Plants`, `SmallDecor` 묶음별로 교체) |
| 에셋 `Assets/AllSkyFree/*/*.mat` (하늘 머티리얼 3개) | 맵의 하늘. 숲 `Cartoon Base BlueSky/Day_BlueSky_Nothing`, 성 마을 `Epic_BlueSunset/Epic_BlueSunset`, 사막 `Epic_GloriousPink/Epic_GloriousPink` (에셋 제공 6면 큐브맵). 직접 그린 하늘로 바꾸려면 씬의 Lighting 설정(Window > Rendering > Lighting)에서 Skybox Material만 바꾼다. 맵을 다시 만든 뒤에는 메뉴 `LastBullet/Phase 15 맵마다 하늘 바꾸기`를 다시 실행 | `2_Forest`, `3_CastleVillage`, `4_Desert`의 RenderSettings.skybox |
| 에셋 `Assets/AllSkyFree/*/*.mat` 중 밤하늘 3개 | 밤의 하늘. 숲 `Cartoon Base NightSky`, 성 마을 `Night MoonBurst`, 사막 `Cold Night`. 직접 그린 하늘로 바꾸려면 씬의 `DayNight` 오브젝트의 Night Sky 칸에 머티리얼을 끼운다 | `2_Forest`, `3_CastleVillage`, `4_Desert`의 `DayNight` |
| `Materials/ForestFloor.mat` | 숲 바닥(풀색 평면, 풀 타일 아래·멀리 깔림) | `2_Forest/Environment/Ground/Floor`, `Backdrop/FloorFar` |
| 에셋 `Assets/RPGPP_LT/Materials/rpgpp_lt_mat_a.mat` | 숲의 나무·바위·건물·풀 타일 전부가 같이 쓰는 색 팔레트 머티리얼 (에셋 제공, URP로 변환). 색을 바꾸려면 `Textures/rpgpp_lt_tex_a.tga` 팔레트를 고친다 | `2_Forest/Environment` 아래 에셋 프리팹들 (나무·바위·건물 모델 교체는 `Environment` 묶음별로) |
| `Materials/PictureFrame.mat` | 미술관 액자 테두리 (금색) | `PictureFrame_01/Frame` (모델로 바꿀 때 `Picture` 면 위치·크기만 맞춘다) |
| `Materials/FramePicture.mat` | 액자의 그림 면 (정사각형, Unlit). 걸린 그림이 코드로 이 면에 들어간다 | `PictureFrame_01/Picture` |

## 앞으로 생길 UI (만들 때 이 표에 추가)

| UI | 나오는 Phase | 그림 칸 |
|---|---|---|
| 그림판 버튼 (펜 굵기, 색, 지우개, 완성, 취소) | 6~7 | 버튼 보통/마우스 올림/누름, 아이콘 |
| 확인창, 작품 목록 | 7~8 | 패널, 버튼 |
| 일시정지 | 9 | 패널, 버튼 |

버튼과 패널은 **9-slice**로 만든다: 모서리 장식이 늘어나지 않고 가운데만 늘어난다. 그릴 때 모서리를 네 귀퉁이에 몰아서 그리면 된다.

## 3ds Max 모델 넣기 (주인공 등)

1. 3ds Max에서 **FBX**로 내보낸다. 키는 실제 크기 기준 약 **2m**, 피벗(기준점)은 **발바닥**에 둔다.
2. `Assets/Models/`에 넣는다.
3. 넣었다고 알려 주면 Claude가 크기·축 설정을 맞추고 `Player/Body` 자리에 넣는다.

## 3ds Max 적 모델과 헤드 판정

보이는 모델과 맞는 판정을 따로 둔다. 판정은 보이지 않는 단순한 도형(콜라이더)이다.

```
Enemy_Charger            ← 기능 (EnemyHealth, EnemyAI, EnemyDrop, NavMeshAgent), Enemy 태그
 ├ Model                 ← 3ds Max FBX. 보이기만 함 (콜라이더 없음)
 ├ Body                  ← 상자/캡슐 콜라이더 + Hitbox(Body), 겉모습 끔
 └ Head                  ← 구(Sphere) 콜라이더 + Hitbox(Head), 겉모습 끔
```

3ds Max에서:
1. 머리를 몸과 다른 오브젝트로 나누고 이름을 `Head`, `Body`로 한다.
2. 머리를 몸보다 약간 크게 만든다 (기획서 2.11).
3. 실제 크기, 기준점(피벗)은 발바닥.
4. 애니메이션이 있으면 머리 뼈 이름도 `Head`로 한다. 머리 판정을 그 뼈 아래에 붙여 함께 움직이게 한다.
5. FBX로 `Assets/Models/`에 넣고 알려 주면, Claude가 크기·축을 맞추고 판정 크기를 모델에 맞춘다.

복잡한 모델 모양(MeshCollider)으로 판정하지 않는다: 느리고 판정이 들쭉날쭉하다.

새 UI나 오브젝트가 생길 때마다 이 표에 추가한다.

























## 글자와 그림 (2026-10-31 사용자 요청: 글자는 유니티 글꼴, 그림은 직접)
- 화면의 한글 글자(버튼, 창 제목, 안내, 결과, 도움말 등)는 **그림이 아니라 TextMeshPro 글자**다. 글꼴은 `Assets/UI/Fonts/font1 SDF` 하나. 글자 내용·크기·색은 Inspector에서 고친다.
- 흰 글씨 + 어두운 테두리 글자는 글꼴 머티리얼 `Assets/UI/Fonts/font1 SDF Outline.mat`을 같이 쓴다. 테두리 색·굵기를 이 머티리얼 하나에서 한 번에 바꾼다. 그림판 쪽 글씨는 어두운 남색, 도움말은 노란 제목 + 흰 글씨.
- 그림(PNG)으로 남은 것은 판·버튼 틀·아이콘·로고·배경이다. 버튼 틀은 `Button_*.png`, 창 배경은 `Popup_Panel.png` 같은 9-slice 그림이라 직접 그린 그림으로 바꿔 끼우면 되고, 글자는 그 위에 따로 얹힌다.
- 맵 입장 안내 "사막 · 밤"은 `MapIntroBanner`가 맵 이름 + 낮/밤으로 만들고, "얻는 물감 ● …"은 맵의 물감 표(`StageColors`)에서 색 점까지 글자로 만든다.
- 도움말 내용은 `Canvas/HelpPopup`의 `Content/Controls`, `Content/Rules` 글자에서 고친다.
- 예전 메뉴 스크립트(`TitleSetup`, `Phase*Setup` 등)는 글자 그림을 만들던 코드라, 이미 바뀐 화면에서 다시 실행하면 글자 그림이 빠진 채로 만들어진다. 다시 실행하지 말고 글자는 씬에서 직접 고친다.
| `Assets/UI/Hud_Name.png` (재사용) | **탄약 표시** (`Canvas/AmmoDisplay`, 왼쪽 아래 프로필 옆. 판 없이 총 아이콘 + 큰 숫자 + 작은 ∞). 글자 `AmmoText`(탄창에 남은 탄, 4분의 1 이하면 빨강)와 `StatusText`("재장전 62%")는 TextMeshPro | 미술관·숲·성 마을·사막 `Canvas/AmmoDisplay` |
| `Assets/Models/FirstPerson/FirstPersonArm_Skin_R.asset`, `FirstPersonArm_Skin_L.asset` + `Materials/FirstPersonArm_Skin.mat` | **1인칭 양팔·양손** (캐릭터가 소총을 두 손으로 든 자세에서 오른팔·왼팔의 팔꿈치 아래~손을 총 기준 좌표로 떼어 낸 메시 + 끊긴 자리에 이어 붙인 같은 굵기의 팔 모양 통). `Main Camera/FirstPersonGun/Model/Ak47Holder/RightArm·LeftArm`. 왼팔은 `ArmReloadSlide`가 재장전 때 시간표(`RifleReloadTimeline`)대로 움직인다. 직접 만든 손 모델로 바꿀 때는 `RightArm`·`LeftArm`의 메시와 머티리얼을 바꾼다 (캐릭터·자세가 바뀌면 Phase 62 메뉴를 다시 실행) | 숲·성 마을·사막·미술관 |
| `Assets/UI/HitMarker.png` | **힛마커**: 적을 맞히면 조준점에서 번쩍이는 ×. 흰색 그림이고 색은 코드가 입힌다(일반 흰색·크리티컬 노랑·처치 빨강). `Canvas/HitMarker` | 64×64 | 4개 씬 |
| `Assets/UI/EnemyBar_Back.png`, `EnemyBar_Fill.png` | **적 체력바** 판과 채움(채움은 `Image.Type.Filled`). 맞힌 적 머리 위에 3.5초 보임. `Canvas/EnemyHealthBars`가 필요할 때 만들어 쓴다 | 64×8 | 4개 씬 |
| `Assets/UI/Weapon_Icon.png` | 탄약 표시 옆 **총 아이콘**(소총 옆모습, 흰색). `Canvas/AmmoDisplay/WeaponIcon` | 128×48 | 4개 씬 |
| 데미지 숫자 | 글자만 쓴다(TextMeshPro, 글꼴 font1). `Canvas/DamageNumbers`에서 크기·색·시간 조정 | - | 4개 씬 |
| `Assets/Effects/MuzzleFlash.png` + `Materials/MuzzleFlash.mat` | **총구 불꽃**: 별 모양 흰색 그림(128×128). 밝게 겹쳐 보이는 머티리얼. 3인칭·1인칭 총 아래 `MuzzleFlash` 파티클 | 128×128 | 4개 씬 `ThirdPersonGun`·`Ak47Holder`/MuzzleFlash |
| `Materials/ShellCasing.mat` | **탄피**: 황동색 작은 막대 파티클 `ShellCasing` (총 오른쪽 위 배출구에서 튀어 중력으로 떨어짐). 모양을 바꾸려면 파티클의 Renderer > Mesh를 바꾼다 | - | 4개 씬 |
| `Assets/Audio/Combat/Hit_Body.wav`, `Hit_Crit.wav`, `Hit_Kill.wav` | **맞은 소리**: 몸 "틱" / 머리(크리티컬) "딩" / 처치 "퍽". 코드로 만든 임시 소리라서 같은 이름으로 덮어쓰면 바뀐다. `Player/HitSound`(2D)로 재생 | 0.07~0.32초 | 4개 씬 |
| `Assets/Effects/DeathPop.png` + `Materials/DeathPop.mat` + `Prefabs/DeathPop.prefab` | **적 처치 때 몸이 터지는 연출**: 물감 방울 28개(Blobs)와 둥근 번쩍임(Flash). 색은 그 적의 물감 색으로 코드가 바꾼다. 적 프리팹의 `EnemyDeathEffect` > Pop Prefab에 연결 | 64×64 | 적 프리팹 4개 |
| `Assets/Effects/LightShaft.png` + `Materials/LightShaft.mat` + `Assets/Models/LightShaftCone.asset` | **미술관 빛 줄기**: 천장 등(갓 높이)에서 바닥으로 퍼지는 원뿔 8개 (`Atmosphere/LightShafts`). 그림은 위가 밝고 아래로 사라지는 흰색 그라데이션, 색·세기는 머티리얼에서 | 32×128 | 1_Museum |
| `Assets/Effects/Dust.png` + `Materials/Dust.mat` | **미술관 먼지**: 전시장 안을 천천히 떠다니는 작은 알갱이 (`Atmosphere/DustMotes` 파티클) | 32×32 | 1_Museum |
| `Assets/UI/PaintBlob.png` | **색 번짐 전환**의 물감 얼룩 (`Canvas/PaintTransition` 아래 40개). 흰색 그림이고 색은 코드가 그 맵의 물감 3색으로 입힌다 | 256×256 | 미술관·숲·성 마을·사막 |
| `Materials/WallClock_Face.mat`, `WallClock_Rim.mat`, `WallClock_Hands.mat` | **미술관 벽시계**(`WallClock`, 북쪽 벽 가운데 액자 위): 상아색 판 · 황동 테두리 · 검은 바늘/눈금. 컴퓨터 시각대로 바늘이 움직인다. 모양을 바꿀 때는 `WallClock` 아래 부품을 바꾼다 | - | 1_Museum |

| `Assets/UI/Story_01.png` ~ `Story_06.png` | **미술관 이야기 안내판의 쪽 그림** (`Canvas/StoryPopup`). 지금은 제가 쓴 임시 이야기(기획서 시작 독백 바탕) 6쪽을 글자로 그려 넣은 그림이다. 같은 이름으로 덮어쓰면 바뀌고, 쪽을 늘리려면 `StoryPopup`의 Pages 목록에 그림을 더 넣는다 (쪽 번호 "n / 전체"는 저절로 맞춰진다). 창은 `Popup_Panel.png`, 버튼은 `Button_Normal.png`, 닫기는 `Button_Close.png` | 1300×560 (투명 배경) | 1_Museum `Canvas/StoryPopup/Panel/PageImage` |
| `Assets/Materials/Mailbox_Body.mat`, `Mailbox_Wood.mat`, `Mailbox_Flag.mat`, `Mailbox_Letter.mat`, `Mailbox_Slot.mat` | **엄마의 편지함**(`Mailbox`, 3D 우체통: 기둥·받침·몸통·둥근 뚜껑·앞 덮개·투입구·깃발·삐죽 나온 편지, 겉모습은 자식 `Model` 아래라 통째로 바꿔 끼운다). 머티리얼 색/Base Map을 바꿔 쓴다. (예전 안내판 그림 `StorySign_Board.png`·`StorySign_Wood.mat`는 더 안 쓴다) | 높이 약 1.7m | 1_Museum |  `r`n| `Assets/Textures/StorySign_Board.png` + `Materials/StorySign_Board.mat`, `StorySign_Wood.mat` (안 씀) | **미술관 입구 이야기 안내판**(`StorySign`, 3D 오브젝트: 기둥 2개·테두리·앞판 큐브)의 앞판 얼굴 그림 ("이야기 / [E] 이야기 보기"). 같은 이름으로 덮어쓰거나 머티리얼 Base Map에 그림을 끌어 놓는다 | 1024×640 | 1_Museum |
| `Assets/Effects/Leaf.png`, `Glow.png`, `Streak.png`, `Dust.png` + `Materials/AtmoMote.mat`, `AtmoGlow.mat`, `AtmoLeaf.mat`, `AtmoSandStreak.mat`, `AtmoSandPuff.mat` | **전투 맵 분위기 입자** (`Atmosphere`/`MapAtmosphere`가 플레이어를 따라다님). 숲: 낮 꽃가루(Dust)·낙엽(Leaf) / 밤 반딧불이(Glow). 성 마을: 낮 먼지(Dust)·꽃잎(Leaf) / 밤 불씨(Glow)·약한 먼지. 사막: 낮 모래바람 줄(Streak)·먼지 안개(Dust) / 밤 차가운 모래바람·옅은 안개. 그림은 흰색 모양이고 색·크기·개수는 `Atmosphere` 아래 입자 시스템에서 고친다. Leaf=잎 모양, Glow=환한 알갱이, Streak=가로로 긴 줄 | 64×64 등 | 숲·성 마을·사막 `Atmosphere` |
| `Assets/UI/Popup_Panel.png`, `Assets/UI/Paint_Panel.png` | **모든 팝업 창 배경** (2026-11-05 사용자 요청으로 둘 다 종이 그림으로 바꿈. 원본은 `Assets/UIpanal.PNG`): 전투 장소 선택, 종이 합성, 그림판, 갤러리, 옵션, 프로필, 도움말, 이야기, 일시정지, 이번 판 결과, 맵 소개 글. 9-slice 네 변 24px, 압축 끔. **창 위의 글자는 어두운 갈색**(0.2, 0.13, 0.07)으로 맞춰 두었으니, 어두운 그림으로 되돌리면 글자 색도 다시 밝게 바꿔야 한다. 버튼·입력칸 안 글자는 버튼이 어두워서 밝은 그대로. 같은 이름으로 더 큰 그림(예: 가로 1200 이상)을 덮어쓰면 가장자리가 더 선명하다 | 128×128 (더 크게 권장) | 모든 씬의 `…Popup/Panel` |
| `Assets/UI/Hud_Panel.png`, `BagPanel.png`, `FrameProgress_Panel.png`, `Hud_Panel_L.png`, `Hud_Name.png` | **항상 보이는 화면 패널도 종이로** (2026-11-05 사용자 요청). `Hud_Panel`(미술관 상태창)·`BagPanel`(재료 표시·가방·가득 참 알림)·`FrameProgress_Panel`(액자 진행도)은 `Popup_Panel`과 같은 종이 그림(9-slice 24px)이고, `Hud_Panel_L`(전투 맵 ㄱ자 상태창, 크기 고정 440×218)은 ㄱ자 모양 그대로 종이 질감을 입힌 그림이다. 닉네임 칸 `Hud_Name`은 어두운 판 그대로이고 밝은 종이 위에서 또렷하도록 반투명을 줄였다(알파 170→약 245). 패널 위 글자는 어두운 갈색, 어두운 판 위 글자는 밝은 그대로. 같은 이름으로 덮어쓰면 바뀐다 | 128×128, 440×218 | 모든 씬 `Canvas`의 상태창·가방 등 |
| `Assets/UI/Button_Normal.png`, `Button_Highlighted.png`, `Button_Pressed.png`, `Button_Disabled.png` | **모든 일반 버튼** (2026-11-05 사용자가 B안 "짙은 가죽"을 고름): 짙은 밤색 가죽 + 크림색 얇은 테두리, 손으로 오린 듯 살짝 울퉁불퉁한 가장자리. 보통 / 마우스 올림(밝아짐) / 누름(어둡고 눌림) / 잠김(색 빠짐). 9-slice 24px, 글자는 크림색(흰색 그대로 둠) | 96×96 | 모든 씬 `Button_*`을 쓰는 버튼 |
| `Assets/UI/Paint_Button_Cancel_*.png`(보통·올림·누름), `Paint_Button_Done_*.png`(보통·올림·누름·잠김) | **그림판·확인창 버튼**: 취소·내 그림·계속 그리기는 같은 짙은 가죽, **완성·그만두기는 붉은 갈색(테라코타)**으로 눈에 띄게. 글자는 크림색 | 96×96 | 1_Museum 그림판, 0_Title 프로필 그리기 |
| `Assets/UI/Button_Close.png` | **닫기 버튼**: 둥근 짙은 가죽 + 크림색 X. 색 전환(ColorTint)으로 올림·누름을 표현 | 64×64 | 모든 팝업 창의 `CloseButton` |
| `Assets/Models/GrandpaDesk/GrandpaDesk.fbx` + `Materials/GrandpaDesk_*.mat`(Wood·WoodDark·Brass·Leather·Paper·Ribbon·BookGreen·BookBlue·Ink·Feather·Candle·Flame 12개) | **할아버지 일기장 책상** (`GrandpaDesk`, 미술관 서쪽 벽). 3ds Max 스크립트 `Tools/3dsMax/GrandpaDesk.ms`가 만든 로우폴리 모델이다. 모양은 스크립트 숫자를 고쳐 다시 실행하거나 3ds Max에서 직접 고쳐 같은 이름으로 내보낸다. 색은 머티리얼에서 바꾼다(FBX 안 색은 이 머티리얼로 바꿔 끼워져 있다). 일기장 종이 면은 `DiaryPage_L`, `DiaryPage_R` | 종이 합성대와 비슷한 크기: 윗판 2.1×1.04m, 윗면 높이 1.2m, 전체 높이 약 1.4m (2026-11-05 사용자 요청으로 다시 만듦. 색은 합성대와 같은 호두나무 163,135,108 · 황동 198,174,126) | 1_Museum `GrandpaDesk` (추가 배율은 Phase 76 메뉴의 `DeskScale`, 기본 1) |
| `Assets/UI/Diary_01.png` ~ `Diary_04.png` | **할아버지 일기장 쪽 그림** (`Canvas/DiaryPopup`, 이야기 창과 같은 모양). 제가 쓴 임시 일기 4쪽(이서윤체). 같은 이름으로 덮어쓰면 바뀌고, 쪽을 늘리려면 `Diary_05.png`…를 넣고 Phase 76 메뉴를 다시 누르거나 `DiaryPopup`의 Pages에 넣는다 | 1300×560 (투명 배경) | 1_Museum `Canvas/DiaryPopup/Panel/PageImage` |
| `Assets/UI/Loading_Bg.png`, `Loading_Frame.png`, `Loading_BarBg.png`, `Loading_BarFill.png` | **전투 장소 로딩 화면** (`Canvas/LoadingScreen`): 어두운 종이 배경(전체 화면), 내 그림 액자(9-slice 20, 살짝 기울임), 불러오는 막대 바닥(9-slice 12)과 채움(`Image.Type.Filled`). 맵 이름·물감 아이콘(`Icon_Paint_*`, 오른쪽 위 구석에 작게)·글자는 코드가 채운다. 아재개그는 `LoadingScreen`의 Jokes 목록 | 512×288, 128×128, 128×128, 128×36, 256×36 | `1_Museum/Canvas/LoadingScreen` |
| `Assets/UI/Reload_Fill.png` (+ `EnemyBar_Back.png` 재사용) | **재장전 진행 막대** (`Canvas/AmmoDisplay/ReloadBar`): 총 숫자 바로 아래 가는 알약 막대. 바탕은 적 체력바와 같은 `EnemyBar_Back`, 채움은 호박색 `Reload_Fill` (`Image.Type.Filled` 가로). 재장전 중에만 보인다 | 64×8, 64×8 | 숲·성 마을·사막 `Canvas/AmmoDisplay/ReloadBar` |
| `Assets/UI/Skill_PaintBomb.png`, `Skill_Cooldown.png` | **E 스킬(물감 폭탄) 쿨다운 표시** (`Canvas/SkillE`): 둥근 아이콘(크림 판 + 색색 물감)과 쿨다운 막(흰색 원 — 색·투명도는 코드가 입힌다, `Image.Type.Filled` 시계 방향). 사용자가 같은 이름으로 덮어써서 바꾼다 | 96×96, 96×96 | 숲·성 마을·사막 `Canvas/SkillE` |
| `Assets/UI/Guide_Arrow.png`, `Guide_Ring.png` (머티리얼 `Assets/Materials/FloorGuide_Arrow.mat`, `FloorGuide_Ring.mat`) | **첫 입장 길 안내** (`TutorialGuide`): 부모님 편지를 닫으면 바닥에 호박색 겹화살표(`Guide_Arrow`, 위쪽이 가는 방향, 흰색 그림에 색을 코드가 입힘)가 일기장 책상 쪽으로 흐르고, 책상 앞에 숨 쉬는 고리(`Guide_Ring`)가 뜬다. 일기장을 열면 사라진다. 화면 위 안내 글 `Canvas/GuideHint`는 진행도 표시와 같은 종이 판(`FrameProgress_Panel.png`). 사용자가 같은 이름으로 덮어써서 바꾼다 | 128×128, 256×256 | 1_Museum `TutorialGuide`, `Canvas/GuideHint` |
| `Assets/UI/Slot_Back.png`, `Slot_Selected.png` | **무기 슬롯 칸** (`Canvas/WeaponSlots/Slot_1·2/Back`): 탄약 숫자 위의 작은 칸 두 개(1 소총, 2 바주카). 보통 칸(`Slot_Back`)과 들고 있는 칸(`Slot_Selected`, 더 밝은 종이 + 호박색 테두리)을 코드가 바꿔 끼운다. 9-slice(모서리 20px, `Image.Type.Sliced`). 칸 안 그림은 `Weapon_Icon.png`·`Weapon_Bazooka.png`, 키 번호 판은 `Skill_Cooldown.png`(흰 원)에 색을 입힌 것. 사용자가 같은 이름으로 덮어써서 바꾼다 | 96×64, 96×64 | 숲·성 마을·사막 `Canvas/WeaponSlots` |
| `Assets/UI/Weapon_Bazooka.png` | **바주카 HUD 그림** (`Canvas/AmmoDisplay/WeaponIcon`이 바주카를 들면 소총 그림 `Weapon_Icon.png` 대신 이 그림으로 바뀐다. 코드가 소총 그림과 같은 색으로 그렸고, 같은 이름으로 덮어써서 바꾼다) | 128×48 | 숲·성 마을·사막 `Canvas/AmmoDisplay/WeaponIcon` |
| `Assets/Materials/Bazooka.mat` (모델 `Assets/Low Poly Weapons VOL.1/Prefabs/RPG7.prefab`) | **바주카포 모델·머티리얼** (1인칭 `FirstPersonGun/Model/BazookaHolder/Rpg`, 3인칭 `R.Hand/ThirdPersonBazooka/Rpg`, 날아가는 로켓 몸체). 모델은 에셋 팩의 RPG7이고 다른 모델로 바꾸려면 `Rpg` 자식을 교체한다 | RPG7 약 1.1m | 숲·성 마을·사막 |
| `Assets/UI/AppIcon.png` (+ `docs/stove/ReChroma.ico`, `docs/stove/1x1_500x500.png`) | **게임 아이콘** (청록 단색 둥근 사각형 + 크림색 물감 팔레트). PlayerSettings 기본 아이콘으로 쓴다. 다시 그리려면 `docs/claude/make_icon.ps1` (2026-11-27) | 256×256 | |
