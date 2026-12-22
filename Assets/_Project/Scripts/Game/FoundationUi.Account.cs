using System;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        internal void ShowAccount(Action enter)
        {
            ShowBackdrop();
            AddWelcomeShade();
            Label(safeArea, "English", 65, Paper, Center, new Vector2(-236, 43), new Vector2(380, 91), TextAnchor.MiddleLeft, true);
            Label(safeArea, "Adventure World", 37, Amber, Center, new Vector2(-234,-14), new Vector2(380, 64), TextAnchor.MiddleLeft, true);
            var card = Rect("Account", safeArea);
            Place(card, Center, new Vector2(211,0), new Vector2(444,486));
            Panel(card, Paper, true);
            var group = card.gameObject.AddComponent<CanvasGroup>();
            Text Line(string value, float y, int size) => Label(card, value, size, Ink, Center, new Vector2(0,y),
                new Vector2(390,48), TextAnchor.MiddleCenter, size > 22).GetComponent<Text>();
            var title = Line("Đăng nhập",196,32);
            InputField Field(string hint, int y, bool secret)
            {
                var box = Rect(hint, card);
                Place(box, Center, new Vector2(0,y), new Vector2(370,50));
                var plate = Panel(box,Mist,true);
                var input = box.gameObject.AddComponent<InputField>();
                input.targetGraphic = plate;
                input.textComponent = Label(box,"",19,Ink,Center,Vector2.zero,new Vector2(338,38),TextAnchor.MiddleLeft).GetComponent<Text>();
                input.placeholder = Label(box,hint,18,Teal,Center,Vector2.zero,new Vector2(338,38),TextAnchor.MiddleLeft).GetComponent<Text>();
                input.characterLimit = secret ? 128 : 32;
                input.lineType = InputField.LineType.SingleLine;
                if (secret) input.contentType = InputField.ContentType.Password;
                return input;
            }
            var name = Field("Tên tài khoản",134,false);
            var password = Field("Mật khẩu · ít nhất 6 ký tự",72,true);
            var confirm = Field("Nhập lại mật khẩu",10,true);
            confirm.gameObject.SetActive(false);
            var hint = Line("Dùng tài khoản web để đồng bộ tiến độ.",10,16);
            var status = Line("",-41,16);
            var submit = MakeButton("Đăng nhập", Center,new Vector2(0,-94),new Vector2(370,50),Jade,Paper,null,card);
            var mode = MakeButton("Tạo tài khoản",Center,new Vector2(0,-151),new Vector2(370,44),Mist,Teal,null,card);
            var guest = MakeButton("Chơi trên máy",Center,new Vector2(0,-204),new Vector2(370,42),Ink,Paper,
                () => { CloudPlayer.Guest = true; enter(); },card);
            bool register = false;
            mode.onClick.AddListener(() =>
            {
                register = !register;
                confirm.gameObject.SetActive(register);
                hint.gameObject.SetActive(!register);
                password.text = confirm.text = status.text = "";
                submit.GetComponentInChildren<Text>().text = title.text = register ? "Tạo tài khoản" : "Đăng nhập";
                mode.GetComponentInChildren<Text>().text = register ? "Đã có tài khoản" : "Tạo tài khoản";
                name.ActivateInputField();
            });
            submit.onClick.AddListener(async () =>
            {
                if (!group.interactable) return;
                if (name.text.Trim().Length < 3) { status.text = "Tên tài khoản cần ít nhất 3 ký tự."; return; }
                if (password.text.Length < 6) { status.text = "Mật khẩu cần ít nhất 6 ký tự."; return; }
                if (register && confirm.text != password.text) { status.text = "Mật khẩu nhập lại chưa khớp."; return; }
                group.interactable = false;
                status.text = "Đang kết nối…";
                var player = new CloudPlayer();
                try
                {
                    var error = await player.Connect(name.text.Trim(), password.text, register ? confirm.text : null);
                    if (!this) return;
                    if (error != null) { status.text = error; group.interactable = true; return; }
                    password.text = confirm.text = "";
                    if (!player.Conflict)
                    {
                        player.Enter(player.Local?.dirty == true);
                        enter();
                        return;
                    }
                    foreach (Transform child in card) child.gameObject.SetActive(false);
                    Line("Chọn tiến độ",145,30);
                    Line("Hai máy có thay đổi khác nhau.\nBản được chọn sẽ thay thế bản còn lại.", 70,17);
                    MakeButton("Giữ bản trên Cloudflare",Center,new Vector2(0,-10),new Vector2(370,52),Jade,Paper,
                        () => { player.Enter(false); enter(); },card);
                    MakeButton("Giữ bản trên máy này",Center,new Vector2(0,-80),new Vector2(370,52),Amber,Ink,
                        () => { player.Enter(true); enter(); },card);
                    MakeButton("Quay lại",Center,new Vector2(0,-150),new Vector2(370,48),Mist,Ink,
                        async () => { group.interactable = false; await player.Close(); enter(); },card);
                    group.interactable = true;
                }
                catch (Exception e)
                {
                    Debug.LogWarning("Account connection: " + e.GetType().Name);
                    if (this) { status.text = "Chưa kết nối được. Hãy thử lại."; group.interactable = true; }
                }
            });
            name.ActivateInputField();
            Debug.Log("Account screen ready");
        }
    }
}
