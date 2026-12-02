using TMPro;
using UnityEngine;

namespace LastBullet.UI
{
    // 크레딧 팝업 (2026-11-27): 만든 사람과 쓴 에셋의 출처를 보여 준다. 마우스 휠로 내리고, 닫기·ESC로 닫는다.
    // 글은 아래 Text 상수를 고친다 (에셋을 넣거나 뺐을 때 Assets/Credits.txt와 같이 맞춘다).
    // 붙일 곳: Canvas/CreditsPopup (평소에는 꺼져 있다. 옵션 창의 [크레딧] 단추가 연다)
    public class CreditsPopup : PopupBase
    {
        [SerializeField] TMP_Text body;

        const string Text =
            "<size=44><b>ReChroma</b></size>\n" +
            "만든 사람  hsam\n\n" +
            "<b>3D 모델·환경</b>\n" +
            "Old LowPoly premium Furniture - Creation Forge\n" +
            "Furniture Mega Pack - dlgames\n" +
            "3D Cartoon Village - COMlad812\n" +
            "RPG Poly Pack - Lite - Gigel3d\n" +
            "Low-Poly Desert Environment Pack - Coil Studio\n" +
            "Environment models by Tiny Teacup Studio\n" +
            "Free Pack - Stick Man, Free Pack - Gun - PolyOne Studio\n" +
            "Low Poly Weapons VOL.1 - Simon Mercuzot\n" +
            "Character Model 2.0 - Unity Asset Store\n" +
            "AllSky Free - rpgwhitelock\n\n" +
            "<b>소리와 음악</b>\n" +
            "Free Weapon Sound Effects - SoundLab_1\n" +
            "Free UI Click Sound Pack - SwishSwoosh\n" +
            "HALFTONE SFX Pack LITE - VOiD1 Gaming\n" +
            "Footsteps Sounds - Volume 02 - The Sound Guild\n" +
            "RPG Essentials Sound Effects - Leohpaz\n" +
            "FREE Adventure RPG Fantasy Game Music Pack - Cheryl Mcc Music\n" +
            "Sci-Fi Music Pack 1 - pdkmusic\n\n" +
            "<b>글꼴</b>\n" +
            "이서윤체 - 흥국생명보험 (TOGETHERGROUP 배포)\n\n" +
            "Unity Asset Store 에셋은 Standard Unity Asset Store EULA에 따라 사용했습니다.\n" +
            "Made with Unity";

        protected override void OnFirstOpen()
        {
            if (body != null)
                body.text = Text;
        }
    }
}
