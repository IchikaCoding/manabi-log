function deleteTagBtn() {
  const tagRowsEl = document.getElementById("tag-rows");
  tagRowsEl.addEventListener("click", (e) => {
    // マイナスボタンが押されたことを確認、もし押されてないならreturn
    const tagDeleteBtnEl = e.target.closest(".tag-delete-button");
    if (!tagDeleteBtnEl) return;
    console.log("マイナスボタン押したのか？！");
    const parentEl = e.target.closest(".tag-row");
    parentEl.remove();
    console.log("parentEl", parentEl);
    // タグ名前つける処理をここに入れる
  });
}
deleteTagBtn();

// TODO: これスパゲッティになっているらしい
function addTagBtn() {
  const tagAddBtnEl = document.querySelector(".tag-add-button");
  tagAddBtnEl.addEventListener("click", (e) => {
    const tagRowsEl = document.getElementById("tag-rows");

    const divEl = document.createElement("div");
    const inputEl = document.createElement("input");
    const deleteBtnEl = document.createElement("button");
    inputEl.classList.add("form-control");
    deleteBtnEl.classList.add("tag-delete-button", "btn");
    deleteBtnEl.type = "button";
    deleteBtnEl.textContent = "ー";
    deleteBtnEl.ariaLabel = "タグを外す";
    // divElのクラスにtag-rowを追加
    divEl.classList.add("tag-row");
    divEl.append(inputEl);
    divEl.append(deleteBtnEl);
    // 追加する場所がtag-rowクラスの下になってしまった
    tagRowsEl.append(divEl);
    // 全部の要素が揃ったら名前つける
    renameTag(tagRowsEl);
  });
}

addTagBtn();

// TODO: Saveボタンのイベントを追加（タグのname属性も追加しちゃおう）

// id="tag-rows"の要素を取ってくる
const tagRowsEl = document.getElementById("tag-rows");
const formEl = tagRowsEl.closest("form");

formEl.addEventListener("submit", (e) => {
  // その要素のなかにclass="tag-row"のなかのクラスのform-controlがいくつあるのか＝タグの数判明
  renameTag(tagRowsEl);
});

// ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝

// 名前をつける処理をメソッドにする
// 戻り値なし、引数はtagRowsEl
function renameTag(tagRowsEl) {
  const formControlEls = tagRowsEl.querySelectorAll(".form-control");
  formControlEls.forEach((element, index) => {
    element.setAttribute("name", `Tags[${index}].Name`);
    console.log("出来た？", `Tags[${index}].Name`);
  });
}
