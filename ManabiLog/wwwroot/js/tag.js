// closest(".tag-row") でボタンを囲む行を探すところを探す

// document.addEventListener("click", (e) => {
//   const row = e.target.closest(".tag-row");
//   if (!row) return;
//   if (e.target.closest(input)) {
//     row.remove();
//   }
// });

// マイナスボタンの要素を取得したい
// どのタグのマイナスボタンを押したかを知りたい
// input要素にid属性あり、その値から要素指定
// コンソール出力

// const tagInputEl = document.getElementById("Tags_0__Name");
// const tagDeleteBtnEl = document.querySelector(".tag-delete-button");
// すべてのボタン要素にイベント追加
// tagDeleteBtnEl.addEventListener("click", (e) => {
//   console.log(
//     "this=%o parent=%o",
//     e.currentTarget,
//     e.currentTarget.parentElement,
//   );
// });

// ①ボタン１つずつにIDをつけて、そのIDを取得
// ②親要素の中にあるhidden属性のinputタグからタグの番号を取得

// ③押されたボタンの親要素（tag-rowクラス）を消す

// まずクリックされたボタン（tagDeleteBtnEl）の親要素（tag-rowクラス）を見つける
// その行を削除する
// TODO: この処理が合っているのか確認
// どうしてか動かない。。。
// function deleteTagBtn() {
//   console.log("動きましたか？");
//   const tagRowsEl = document.getElementById("tag-rows");
//   const tagDeleteBtnEls = tagRowsEl.querySelectorAll(".tag-delete-button");
//   console.log("削除ボタンの見つかった数", tagDeleteBtnEls.length);
//   tagDeleteBtnEls.forEach((tagDeleteBtnEl) => {
//     tagDeleteBtnEl.addEventListener("click", (e) => {
//       // どうしてe.targetなの？
//       console.log("マイナスボタン押したのか？！");
//       const parentEl = e.target.closest(".tag-row");
//       parentEl.remove();
//       console.log("parentEl", parentEl);
//     });
//   });
// }
// deleteTagBtn();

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
